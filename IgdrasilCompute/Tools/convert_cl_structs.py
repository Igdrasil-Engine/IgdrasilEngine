"""
OpenCL Structure to C# Converter

Утилита для конвертации структур OpenCL в эквивалентные структуры C#.
Поддерживает:
- Именованные структуры (struct Name { ... };)
- Typedef структуры (typedef struct { ... } Name;)
- Кастомные маппинги типов
- Расширение векторных типов на примитивные компоненты
- Генерацию единого файла или отдельных файлов
- Конфигурацию через YAML/JSON

Примеры использования:
    python convert_cl_structs.py input.cl output_folder MyNamespace
    python convert_cl_structs.py --config config.yml --single-file --file-name ClTypes.cs
"""

import re
import os
import sys
import argparse
import humps


# Регулярное выражение для поиска именованных структур: struct Name { ... };
STRUCT_NAMED_PATTERN = re.compile(r"struct\s+(\w+)\s*\{([^}]*)\}\s*;", re.DOTALL | re.MULTILINE)

# Регулярное выражение для поиска typedef структур: typedef struct { ... } Name;
STRUCT_TYPEDEF_PATTERN = re.compile(r"typedef\s+struct\s*\{([^}]*)\}\s*(\w+)\s*;", re.DOTALL | re.MULTILINE)


# Маппинги типов OpenCL на C# типы по умолчанию
DEFAULT_MAPPINGS = {
    # Примитивные типы
    "char": "byte",
    "unsigned char": "byte",
    "short": "short",
    "unsigned short": "ushort",
    "int": "int",
    "unsigned int": "uint",
    "long": "long",
    "unsigned long": "ulong",
    "float": "float",
    "double": "double",
    
    # Векторные типы (float/double вариации)
    "float2": {"cs": "FVector2", "import": "IgdrasilEngine.Engine.Math.Vectors"},
    "float3": {"cs": "FVector3", "import": "IgdrasilEngine.Engine.Math.Vectors"},
    "float4": {"cs": "FVector4", "import": "IgdrasilEngine.Engine.Math.Vectors"},
    "double2": {"cs": "DVector2", "import": "IgdrasilEngine.Engine.Math.Vectors"},
    "double3": {"cs": "DVector4", "import": "IgdrasilEngine.Engine.Math.Vectors"},
    "double4": {"cs": "DVector4", "import": "IgdrasilEngine.Engine.Math.Vectors"},
    
    # Целочисленные векторные типы
    "int2": {"cs": "IVector2", "import": "IgdrasilEngine.Engine.Math.Vectors"},
    "int3": {"cs": "IVector4", "import": "IgdrasilEngine.Engine.Math.Vectors"},
    "int4": {"cs": "IVector4", "import": "IgdrasilEngine.Engine.Math.Vectors"},
    "long2": {"cs": "LVector2", "import": "IgdrasilEngine.Engine.Math.Vectors"},
    "long3": {"cs": "LVector4", "import": "IgdrasilEngine.Engine.Math.Vectors"},
    "long4": {"cs": "LVector4", "import": "IgdrasilEngine.Engine.Math.Vectors"},
    
    # Матричные типы
    "float16": {"cs": "FMatrix4x4", "import": "IgdrasilEngine.Engine.Math.Matrices"},
    "double16": {"cs": "DMatrix4x4", "import": "IgdrasilEngine.Engine.Math.Matrices"},
}



def load_config(path: str) -> dict:
    """
    Загружает конфигурацию из YAML или JSON файла.
    
    Args:
        path: Путь к файлу конфигурации (YAML или JSON)
        
    Returns:
        Словарь с параметрами конфигурации или пустой словарь если файл не найден
        
    Raises:
        Исключение при ошибке парсинга файла
    """
    if not path:
        return {}
    try:
        import yaml
        with open(path, "r", encoding="utf-8") as f:
            return yaml.safe_load(f) or {}
    except ModuleNotFoundError:
        # Если PyYAML не установлен, пытаемся использовать JSON
        import json
        with open(path, "r", encoding="utf-8") as f:
            return json.load(f)



def parse_args() -> argparse.Namespace:
    """
    Парсит аргументы командной строки.
    
    Поддерживает два режима:
    1. Легаси режим: convert_cl_structs.py <input> <output> <namespace>
    2. Режим конфигурации: convert_cl_structs.py --config config.yml [опции]
    
    Returns:
        Namespace с распарсенными аргументами
    """
    p = argparse.ArgumentParser(description="Convert OpenCL structs to C# structs.")
    
    # Позиционные аргументы (легаси режим)
    p.add_argument("input", nargs="?", help="Input .cl file (legacy mode)")
    p.add_argument("output", nargs="?", help="Output folder for generated .cs files (legacy mode)")
    p.add_argument("namespace", nargs="?", help="C# namespace (legacy mode)")
    
    # Именованные аргументы
    p.add_argument("--config", dest="config", help="Path to YAML/JSON config file")
    p.add_argument("--pack", dest="pack", type=int, help="StructLayout Pack value")
    p.add_argument("--unsafe-vectors", dest="unsafe_vectors", action="store_true", 
                   help="Expand vector fields to primitive components")
    p.add_argument("--single-file", dest="single_file", action="store_true", 
                   help="Generate a single combined file")
    p.add_argument("--file-name", dest="file_name", 
                   help="File name for single-file output (default: ClTypes.cs)")
    return p.parse_args()



def clean_line(s: str) -> str:
    """
    Удаляет комментарии из строки C кода.
    
    Удаляет:
    - Однострочные комментарии (// ...)
    - Многострочные комментарии (/* ... */)
    
    Args:
        s: Исходная строка
        
    Returns:
        Очищенная строка с удаленными комментариями и пробельными символами
    """
    # Удаляем однострочные комментарии
    s = re.sub(r"//.*", "", s)
    # Удаляем многострочные комментарии
    s = re.sub(r"/\*.*?\*/", "", s, flags=re.DOTALL)
    return s.strip()



def parse_structs(content: str) -> list:
    """
    Парсит все структуры из содержимого OpenCL файла.
    
    Поддерживает:
    - Именованные структуры: struct Name { fields };
    - Typedef структуры: typedef struct { fields } Name;
    
    Args:
        content: Содержимое OpenCL файла
        
    Returns:
        Список кортежей (имя_структуры, тело_структуры)
    """
    structs = []
    
    # Ищем именованные структуры
    for name, body in STRUCT_NAMED_PATTERN.findall(content):
        structs.append((name, body))
    
    # Ищем typedef структуры
    for body, name in STRUCT_TYPEDEF_PATTERN.findall(content):
        structs.append((name, body))
    
    return structs

def parse_enums(content: str) -> list:
    """
    Парсит все перечисления из содержимого OpenCL файла.
    
    Поддерживает:
    - Именованные перечисления: enum Name { values };
    - Typedef перечисления: typedef enum { values } Name;
    
    Args:
        content: Содержимое OpenCL файла
        
    Returns:
        Список кортежей (имя_перечисления, тело_перечисления)
    """
    enums = []
    
    # Ищем именованные перечисления
    for name, body in re.findall(r"enum\s+(\w+)\s*\{([^}]*)\}\s*;", content, re.DOTALL | re.MULTILINE):
        enums.append((name, body))
    
    # Ищем typedef перечисления
    for body, name in re.findall(r"typedef\s+enum\s*\{([^}]*)\}\s*(\w+)\s*;", content, re.DOTALL | re.MULTILINE):
        enums.append((name, body))
    
    return enums


def parse_field(line: str) -> tuple:
    """
    Парсит объявление поля из строки C кода.
    
    Поддерживает:
    - Простые типы: int x;
    - Массивы: float arr[10];
    - Комбинированные типы: unsigned int value;
    
    Args:
        line: Строка объявления поля (без завершающей точки с запятой)
        
    Returns:
        Кортеж (тип, имя, размер_массива_или_None) или None если парсинг не удался
    """
    line = clean_line(line)
    if not line:
        return None
    
    # Разбиваем строку на части (тип может быть многословным)
    parts = line.split()
    if len(parts) < 2:
        return None
    
    # Последняя часть - имя переменной, все остальное - тип
    var_type = " ".join(parts[:-1])
    var_name = parts[-1]
    array_size = None
    
    # Проверяем, является ли это массивом: name[SIZE]
    m = re.match(r"(\w+)\[(\d+)\]", var_name)
    if m:
        var_name = m.group(1)
        array_size = int(m.group(2))
    
    return var_type, var_name, array_size



def map_type(var_type: str, mappings: dict, imports: set, unsafe_vectors: bool) -> tuple:
    """
    Конвертирует OpenCL тип в C# тип согласно маппингам.
    
    Функция:
    1. Проверяет наличие типа в маппингах
    2. Если маппинг содержит импорт, добавляет его в набор импортов
    3. Поддерживает расширение векторных типов на компоненты если запрошено
    
    Args:
        var_type: Тип OpenCL (например, "float2", "unsigned int")
        mappings: Словарь маппингов типов
        imports: Набор импортов для добавления новых
        unsafe_vectors: Если True, расширяет векторные типы на компоненты
        
    Returns:
        Кортеж (C#_тип, количество_компонент_для_вектора_или_None)
    """
    t = mappings.get(var_type, var_type)
    
    # Если маппинг - это словарь с импортом
    if isinstance(t, dict):
        imports.add(t.get("import", ""))
        return t.get("cs", var_type), None
    
    # Расширение векторных типов на примитивные компоненты если запрошено
    # Например: float2 -> float x; float y;
    if unsafe_vectors and re.match(r"^(float|double|int|long)[234]$", var_type):
        base = re.match(r"^(float|double|int|long)([234])$", var_type).groups()
        return base[0], int(base[1])
    
    return t, None


special_tags = ["const ", "struct ", "union ", "enum ", "typedef ", "typedef enum ", "typedef struct ", "typedef union "]
def generate_struct_cs(
    struct_name: str,
    struct_body: str,
    namespace: str,
    pack: int | None,
    mappings: dict,
    unsafe_vectors: bool,
    case: str,
    single: bool,
    struct_size: int | None
) -> tuple:
    """
    Генерирует C# код структуры из OpenCL структуры.
    
    Процесс:
    1. Парсит все поля структуры
    2. Конвертирует типы согласно маппингам
    3. Обрабатывает специальные случаи (массивы, векторные типы)
    4. Генерирует final C# код со всеми необходимыми атрибутами
    
    Args:
        struct_name: Имя структуры
        struct_body: Содержимое структуры (поля)
        namespace: C# namespace
        pack: StructLayout Pack значение (опционально)
        mappings: Словарь маппингов типов
        unsafe_vectors: Если True, расширяет векторы на компоненты
        
    Returns:
        Кортеж (C#_код, набор_импортов)
    """
    imports = {"System.Runtime.InteropServices"}
    fields_cs = []
    
    # Парсим каждое поле структуры
    for raw in struct_body.split(";"):
        raw = raw.strip()
        if not raw:
            continue
        
        parsed = parse_field(raw)
        if not parsed:
            continue
        
        var_type, var_name, array_size = parsed
        for tag in special_tags:
            if var_type.startswith(tag):
                var_type = var_type[len(tag):]
                break
                
        if case == "pascal":
            var_name = humps.pascalize(var_name)
        elif case == "camel":
            var_name = humps.camelize(var_name)
        elif case == "snake":
            var_name = humps.decamelize(var_name)
        elif case == "kebab":
            var_name = humps.kebabize(var_name)
            
                
        cs_type, vector_components = map_type(var_type, mappings, imports, unsafe_vectors)

        # Обработка расширенных векторных типов (float2 -> float x, float y)
        if vector_components:
            names = ["x", "y", "z", "w"][:vector_components]
            for idx, comp in enumerate(names):
                fields_cs.append(f"    public {cs_type} {var_name}_{comp};")
            continue

        # Обработка массивов с MarshalAs атрибутом
        if array_size:
            # fields_cs.append(
            #     f"    [MarshalAs(UnmanagedType.ByValArray, SizeConst = {array_size})]"
            # )
            fields_cs.append(f"    public unsafe fixed {cs_type} {var_name}[{array_size}];")
            continue

        # Обычное поле
        fields_cs.append(f"    public {cs_type} {var_name};")

    # Формируем итоговый C# код
    pack_attr = f", Pack = {pack}" if pack else ""
    size_attr = f", Size = {struct_size}" if struct_size else ""
    using_block = "\n".join([f"using {imp};" for imp in sorted(i for i in imports if i)])
    starter = f"{using_block}\n\nnamespace {namespace};\n"
    header = f"[StructLayout(LayoutKind.Sequential{pack_attr}{size_attr})]\npublic struct {struct_name}\n{{"
    body = "\n".join(fields_cs)
    footer = "\n}"
    
    return f"{starter if not single else ""}{header}\n{body}{footer}\n", imports

def generate_enum_cs(enum_name: str, body: str, namespace: str, single: bool):
    starter = f"namespace {namespace};\n"
    header = f"public enum {enum_name}\n{{"
    footer = "\n}"

    return f"{starter if not single else ""}{header}\n{body}{footer}\n"


def ensure_dir(path: str):
    """
    Создает директорию если она не существует.
    
    Эквивалент `mkdir -p` в Unix.
    
    Args:
        path: Путь к директории
    """
    if not os.path.exists(path):
        os.makedirs(path)




def main():
    """
    Главная функция скрипта.
    
    Процесс:
    1. Парсит аргументы и конфигурацию
    2. Загружает OpenCL файл
    3. Парсит все структуры
    4. Генерирует C# код для каждой структуры
    5. Сохраняет результаты (в один файл или отдельные)
    
    Поддерживает:
    - Кастомные маппинги типов
    - StructLayout Pack значение
    - Расширение векторных типов
    - Комбинированный или раздельный вывод
    """
    args = parse_args()
    
    # Загружаем конфигурацию
    cfg = load_config(args.config) if args.config else {}

    # Разрешаем аргументы командной строки переопределять конфиг
    input_path = cfg.get("input") or args.input
    output_cfg = cfg.get("output", {})
    output_folder = output_cfg.get("folder") or args.output
    namespace = cfg.get("namespace") or args.namespace
    case = cfg.get("case", "pascal").lower()
    pack = cfg.get("pack") if cfg.get("pack") is not None else args.pack
    unsafe_vectors = bool(cfg.get("unsafe_vectors", False) or args.unsafe_vectors)
    single_file = bool(output_cfg.get("single_file", False) or args.single_file)
    file_name = args.file_name or output_cfg.get("file_name") or "ClTypes.cs"
    struct_sizes = cfg.get("struct_sizes", {})

    # Валидация обязательных параметров
    if not input_path or not output_folder or not namespace:
        print("Usage: python convert_cl_structs.py <input_file> <output_folder> <namespace>\n"
              "Or:    python convert_cl_structs.py --config config.yml [--single-file --file-name ClTypes.cs]")
        sys.exit(1)

    ensure_dir(output_folder)

    # Читаем OpenCL файл
    with open(input_path, "r", encoding="utf-8") as f:
        content = f.read()

    # Подготавливаем маппинги типов
    mappings = dict(DEFAULT_MAPPINGS)
    custom = cfg.get("mappings", {})
    for k, v in custom.items():
        mappings[k] = v

    # Парсим структуры
    structs = parse_structs(content)
    enums = parse_enums(content)
    
    # Генерируем код
    if single_file:
        # Режим единого файла
        combined = []
        all_imports = {"System.Runtime.InteropServices"}
        
        for name, body in structs:
            cs, imports = generate_struct_cs(
                name,
                body,
                namespace,
                pack,
                mappings,
                unsafe_vectors,
                case,
                True,
                struct_sizes.get(name)
            )
            combined.append(cs)
            all_imports.update(imports)
            
        for name, body in enums:
            cs = generate_enum_cs(name, body, namespace, True)
            combined.append(cs)
        
        # Собираем финальный файл со всеми импортами
        using_block = "\n".join([f"using {imp};" for imp in sorted(i for i in all_imports if i)])
        combined_cs = f"{using_block}\n\n" + "\n".join(combined)
        
        out_path = os.path.join(output_folder, file_name)
        with open(out_path, "w", encoding="utf-8") as f:
            f.write(combined_cs)
        print(f"Generated: {out_path}")
        return

    # Режим раздельных файлов
    for name, body in structs:
        cs, _ = generate_struct_cs(
            name,
            body,
            namespace,
            pack,
            mappings,
            unsafe_vectors,
            case,
            False,
            struct_sizes.get(name)
        )
        out_path = os.path.join(output_folder, f"{name}.cs")
        with open(out_path, "w", encoding="utf-8") as f:
            f.write(cs)
        print(f"Generated: {out_path}")
    for name, body in enums:
        cs = generate_enum_cs(name, body, namespace, False)
        out_path = os.path.join(output_folder, f"{name}.cs")
        with open(out_path, "w", encoding="utf-8") as f:
            f.write(cs)
        print(f"Generated: {out_path}")


if __name__ == "__main__":
    main()
