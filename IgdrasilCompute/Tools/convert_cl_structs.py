# Генерация кода из opencl structs в c# structs
import re
import os

# Паттерн для поиска структур OpenCL
struct_pattern = re.compile(r'struct\s+(\w+)\s*\{([^}]*)\};', re.DOTALL | re.MULTILINE)

# Взять из аргументов командной строки путь к файлу
import sys
if len(sys.argv) != 4:
    print("Usage: python convert_cl_structs.py <input_file> <output_folder> <namespace>")
    exit(1)
input_file_path = sys.argv[1] # Путь к входному файлу
output_path = sys.argv[2] # Путь к папке для сохранения выходных файлов структур
namespace = sys.argv[3] # Пространство имён для выходных файлов

# Создать папку для выходных файлов, если её нет
if not os.path.exists(output_path):
    os.makedirs(output_path)

# Прочитать содержимое входного файла
with open(input_file_path, 'r', encoding='utf-8') as f:
    content = f.read()

# Найти все структуры в содержимом
matches = struct_pattern.findall(content)
for struct_name, struct_body in matches:
    # Создать имя выходного файла
    output_file_path = os.path.join(output_path, f'{struct_name}.cs')
    
    # Начать формировать содержимое C# структуры
    imports = ["System.Runtime.InteropServices"]

    cs_struct = f'namespace {namespace};\n'
    cs_struct += '[StructLayout(LayoutKind.Sequential)]\n'
    cs_struct += f'public struct {struct_name}\n{{\n'
    
    # Разбить тело структуры на строки и обработать каждую строку
    for line in struct_body.split(';'):
        line = line.strip()
        if not line:
            continue
        
        # Разделить тип и имя переменной
        parts = line.split()
        if len(parts) < 2:
            continue
        
        var_type = ' '.join(parts[:-1])
        var_name = parts[-1]
        
        # Преобразовать типы OpenCL в C#
        type_mapping = {
            'char': 'byte',
            'unsigned int': 'uint',
            'unsigned char': 'byte',
            'unsigned short': 'ushort',
            'unsigned long': 'ulong',

            'float2': ('FVector2', 'IgdrasilEngine.Engine.Math.Vectors'),
            'float3': ('FVector3', 'IgdrasilEngine.Engine.Math.Vectors'),
            'float4': ('FVector4', 'IgdrasilEngine.Engine.Math.Vectors'),
            'double2': ('DVector2', 'IgdrasilEngine.Engine.Math.Vectors'),
            'double3': ('DVector3', 'IgdrasilEngine.Engine.Math.Vectors'),
            'double4': ('DVector4', 'IgdrasilEngine.Engine.Math.Vectors'),
            'int2': ('IVector2', 'IgdrasilEngine.Engine.Math.Vectors'),
            'int3': ('IVector3', 'IgdrasilEngine.Engine.Math.Vectors'),
            'int4': ('IVector4', 'IgdrasilEngine.Engine.Math.Vectors'),
            'long2': ('LVector2', 'IgdrasilEngine.Engine.Math.Vectors'),
            'long3': ('LVector3', 'IgdrasilEngine.Engine.Math.Vectors'),
            'long4': ('LVector4', 'IgdrasilEngine.Engine.Math.Vectors'),
            
            'float16': ('FMatrix4x4', 'IgdrasilEngine.Engine.Math.Matrices'),
            'double16': ('DMatrix4x4', 'IgdrasilEngine.Engine.Math.Matrices'),
            # Добавьте другие типы по необходимости
        }
        
        cs_type = type_mapping.get(var_type, var_type)  # По умолчанию оставляем тот же тип
        if isinstance(cs_type, tuple):
            imports.extend(cs_type[1:])
            cs_type = cs_type[0]

        
        # Добавить поле в структуру C#
        cs_struct += f'    public {cs_type} {var_name};\n'
    
    cs_struct += '}\n'
    
    cs_struct = '\n'.join(f'using {imp};' for imp in set(imports)) + '\n\n' + cs_struct
    
    # Записать содержимое в выходной файл
    with open(output_file_path, 'w', encoding='utf-8') as f:
        f.write(cs_struct)
