using System.Buffers.Binary;
using System.Text;

namespace DotJava;

[Flags]
public enum JavaAccessFlags : ushort
{
    Public = 0x0001,
    Private = 0x0002,
    Protected = 0x0004,
    Static = 0x0008,
    Final = 0x0010,
    Synchronized = 0x0020,
    Bridge = 0x0040,
    VarArgs = 0x0080,
    Native = 0x0100,
    Interface = 0x0200,
    Abstract = 0x0400,
    Strict = 0x0800,
    Synthetic = 0x1000,
}

public sealed class JavaClassFile
{
    public ushort MinorVersion { get; init; }
    public ushort MajorVersion { get; init; }
    public JavaConstantPool ConstantPool { get; init; } = null!;
    public JavaAccessFlags AccessFlags { get; init; }
    public ushort ThisClassIndex { get; init; }
    public ushort SuperClassIndex { get; init; }
    public IReadOnlyList<ushort> InterfaceIndices { get; init; } = [];
    public IReadOnlyList<JavaFieldDefinition> Fields { get; init; } = [];
    public IReadOnlyList<JavaMethodDefinition> Methods { get; init; } = [];
    public IReadOnlyList<JavaBootstrapMethod> BootstrapMethods { get; init; } = [];
    public string ThisClassName => ConstantPool.GetClassName(ThisClassIndex);
    public string? SuperClassName => SuperClassIndex == 0 ? null : ConstantPool.GetClassName(SuperClassIndex);

    public static JavaClassFile Parse(ReadOnlyMemory<byte> bytes)
    {
        var reader = new JavaClassReader(bytes);
        if (reader.ReadU4() != 0xCAFEBABE)
        {
            throw new InvalidDataException("Input is not a valid Java class file.");
        }

        var minor = reader.ReadU2();
        var major = reader.ReadU2();
        var pool = JavaConstantPool.Parse(reader);
        var accessFlags = (JavaAccessFlags)reader.ReadU2();
        var thisClass = reader.ReadU2();
        var superClass = reader.ReadU2();
        var interfaceIndices = ReadInterfaceIndices(reader);

        var fields = ReadFields(reader, pool);
        var methods = ReadMethods(reader, pool);
        var bootstrapMethods = ReadClassAttributes(reader, pool);

        return new JavaClassFile
        {
            MinorVersion = minor,
            MajorVersion = major,
            ConstantPool = pool,
            AccessFlags = accessFlags,
            ThisClassIndex = thisClass,
            SuperClassIndex = superClass,
            InterfaceIndices = interfaceIndices,
            Fields = fields,
            Methods = methods,
            BootstrapMethods = bootstrapMethods,
        };
    }

    private static IReadOnlyList<ushort> ReadInterfaceIndices(JavaClassReader reader)
    {
        var interfaceCount = reader.ReadU2();
        var interfaces = new ushort[interfaceCount];

        for (var i = 0; i < interfaceCount; i++)
        {
            interfaces[i] = reader.ReadU2();
        }

        return interfaces;
    }

    private static List<JavaFieldDefinition> ReadFields(JavaClassReader reader, JavaConstantPool pool)
    {
        var memberCount = reader.ReadU2();
        var fields = new List<JavaFieldDefinition>(memberCount);

        for (var i = 0; i < memberCount; i++)
        {
            var accessFlags = (JavaAccessFlags)reader.ReadU2();
            var nameIndex = reader.ReadU2();
            var descriptorIndex = reader.ReadU2();
            SkipAttributes(reader);

            fields.Add(new JavaFieldDefinition(
                accessFlags,
                pool.GetUtf8(nameIndex),
                pool.GetUtf8(descriptorIndex)));
        }

        return fields;
    }

    private static List<JavaMethodDefinition> ReadMethods(JavaClassReader reader, JavaConstantPool pool)
    {
        var methodCount = reader.ReadU2();
        var methods = new List<JavaMethodDefinition>(methodCount);

        for (var i = 0; i < methodCount; i++)
        {
            var accessFlags = (JavaAccessFlags)reader.ReadU2();
            var nameIndex = reader.ReadU2();
            var descriptorIndex = reader.ReadU2();
            var attributeCount = reader.ReadU2();

            JavaCodeAttribute? code = null;

            for (var a = 0; a < attributeCount; a++)
            {
                var attributeNameIndex = reader.ReadU2();
                var attributeLength = reader.ReadU4();
                var attributeName = pool.GetUtf8(attributeNameIndex);
                if (attributeName == "Code")
                {
                    code = ReadCodeAttribute(reader, pool);
                }
                else
                {
                    reader.Skip(checked((int)attributeLength));
                }
            }

            methods.Add(new JavaMethodDefinition(
                accessFlags,
                pool.GetUtf8(nameIndex),
                pool.GetUtf8(descriptorIndex),
                code));
        }

        return methods;
    }

    private static JavaCodeAttribute ReadCodeAttribute(JavaClassReader reader, JavaConstantPool pool)
    {
        var maxStack = reader.ReadU2();
        var maxLocals = reader.ReadU2();
        var codeLength = reader.ReadU4();
        var code = reader.ReadBytes(checked((int)codeLength));

        var exceptionTableLength = reader.ReadU2();
        for (var i = 0; i < exceptionTableLength; i++)
        {
            reader.Skip(8);
        }

        var nestedAttributeCount = reader.ReadU2();
        for (var i = 0; i < nestedAttributeCount; i++)
        {
            _ = reader.ReadU2();
            var nestedLength = reader.ReadU4();
            reader.Skip(checked((int)nestedLength));
        }

        return new JavaCodeAttribute(maxStack, maxLocals, code);
    }

    private static IReadOnlyList<JavaBootstrapMethod> ReadClassAttributes(JavaClassReader reader, JavaConstantPool pool)
    {
        var attributeCount = reader.ReadU2();
        var bootstrapMethods = new List<JavaBootstrapMethod>();

        for (var i = 0; i < attributeCount; i++)
        {
            var attributeNameIndex = reader.ReadU2();
            var attributeLength = reader.ReadU4();
            var attributeName = pool.GetUtf8(attributeNameIndex);
            if (attributeName == "BootstrapMethods")
            {
                bootstrapMethods.AddRange(ReadBootstrapMethods(reader));
            }
            else
            {
                reader.Skip(checked((int)attributeLength));
            }
        }

        return bootstrapMethods;
    }

    private static void SkipAttributes(JavaClassReader reader)
    {
        var attributeCount = reader.ReadU2();
        for (var i = 0; i < attributeCount; i++)
        {
            _ = reader.ReadU2();
            var attributeLength = reader.ReadU4();
            reader.Skip(checked((int)attributeLength));
        }
    }

    private static IEnumerable<JavaBootstrapMethod> ReadBootstrapMethods(JavaClassReader reader)
    {
        var methodCount = reader.ReadU2();
        for (var i = 0; i < methodCount; i++)
        {
            var methodRef = reader.ReadU2();
            var argCount = reader.ReadU2();
            var args = new ushort[argCount];
            for (var a = 0; a < argCount; a++)
            {
                args[a] = reader.ReadU2();
            }

            yield return new JavaBootstrapMethod(methodRef, args);
        }
    }
}

public sealed record JavaMethodDefinition(
    JavaAccessFlags AccessFlags,
    string Name,
    string Descriptor,
    JavaCodeAttribute? Code);

public sealed record JavaFieldDefinition(
    JavaAccessFlags AccessFlags,
    string Name,
    string Descriptor);

public sealed record JavaCodeAttribute(
    ushort MaxStack,
    ushort MaxLocals,
    ReadOnlyMemory<byte> Code);

public sealed record JavaBootstrapMethod(
    ushort BootstrapMethodRef,
    IReadOnlyList<ushort> BootstrapArguments);

public sealed class JavaConstantPool
{
    private readonly IJavaConstantPoolEntry?[] _entries;

    private JavaConstantPool(IJavaConstantPoolEntry?[] entries)
    {
        _entries = entries;
    }

    public static JavaConstantPool Parse(JavaClassReader reader)
    {
        var count = reader.ReadU2();
        var entries = new IJavaConstantPoolEntry?[count];

        for (var i = 1; i < count; i++)
        {
            var tag = reader.ReadU1();
            entries[i] = tag switch
            {
                1 => new JavaUtf8Info(reader.ReadUtf8()),
                3 => new JavaIntegerInfo(unchecked((int)reader.ReadU4())),
                4 => new JavaFloatInfo(BitConverter.Int32BitsToSingle(unchecked((int)reader.ReadU4()))),
                5 => new JavaLongInfo(unchecked((long)reader.ReadU8())),
                6 => new JavaDoubleInfo(BitConverter.Int64BitsToDouble(unchecked((long)reader.ReadU8()))),
                7 => new JavaClassInfo(reader.ReadU2()),
                8 => new JavaStringInfo(reader.ReadU2()),
                9 => new JavaFieldrefInfo(reader.ReadU2(), reader.ReadU2()),
                10 => new JavaMethodrefInfo(reader.ReadU2(), reader.ReadU2()),
                11 => new JavaInterfaceMethodrefInfo(reader.ReadU2(), reader.ReadU2()),
                12 => new JavaNameAndTypeInfo(reader.ReadU2(), reader.ReadU2()),
                15 => new JavaMethodHandleInfo(reader.ReadU1(), reader.ReadU2()),
                16 => new JavaMethodTypeInfo(reader.ReadU2()),
                18 => new JavaInvokeDynamicInfo(reader.ReadU2(), reader.ReadU2()),
                19 => new JavaModuleInfo(reader.ReadU2()),
                20 => new JavaPackageInfo(reader.ReadU2()),
                _ => throw new NotSupportedException($"Unsupported constant-pool tag: {tag}")
            };

            if (entries[i] is JavaLongInfo or JavaDoubleInfo)
            {
                i++;
            }
        }

        return new JavaConstantPool(entries);
    }

    public T Get<T>(ushort index) where T : class, IJavaConstantPoolEntry =>
        _entries[index] as T ?? throw new InvalidOperationException($"Constant pool entry {index} is not of type {typeof(T).Name}.");

    public IJavaConstantPoolEntry? GetEntry(ushort index) => _entries[index];

    public string GetUtf8(ushort index) => Get<JavaUtf8Info>(index).Value;

    public string GetClassName(ushort index)
    {
        var classInfo = Get<JavaClassInfo>(index);
        return GetUtf8(classInfo.NameIndex);
    }

    public JavaNameAndType GetNameAndType(ushort index)
    {
        var entry = Get<JavaNameAndTypeInfo>(index);
        return new JavaNameAndType(GetUtf8(entry.NameIndex), GetUtf8(entry.DescriptorIndex));
    }

    public JavaMemberReference GetMemberReference(ushort index)
    {
        var entry = _entries[index] switch
        {
            JavaFieldrefInfo field => new JavaMemberReference(GetClassName(field.ClassIndex), GetNameAndType(field.NameAndTypeIndex)),
            JavaMethodrefInfo method => new JavaMemberReference(GetClassName(method.ClassIndex), GetNameAndType(method.NameAndTypeIndex)),
            JavaInterfaceMethodrefInfo method => new JavaMemberReference(GetClassName(method.ClassIndex), GetNameAndType(method.NameAndTypeIndex)),
            _ => throw new InvalidOperationException($"Entry {index} is not a field or method reference.")
        };

        return entry;
    }

    public object? ResolveRawConstant(ushort index)
    {
        return _entries[index] switch
        {
            JavaIntegerInfo integer => integer.Value,
            JavaFloatInfo floating => floating.Value,
            JavaLongInfo longValue => longValue.Value,
            JavaDoubleInfo doubleValue => doubleValue.Value,
            JavaStringInfo stringInfo => GetUtf8(stringInfo.StringIndex),
            JavaClassInfo => GetClassName(index),
            _ => null
        };
    }
}

public readonly record struct JavaNameAndType(string Name, string Descriptor);

public readonly record struct JavaMemberReference(string OwnerInternalName, JavaNameAndType NameAndType);

public interface IJavaConstantPoolEntry;

public sealed record JavaUtf8Info(string Value) : IJavaConstantPoolEntry;
public sealed record JavaIntegerInfo(int Value) : IJavaConstantPoolEntry;
public sealed record JavaFloatInfo(float Value) : IJavaConstantPoolEntry;
public sealed record JavaLongInfo(long Value) : IJavaConstantPoolEntry;
public sealed record JavaDoubleInfo(double Value) : IJavaConstantPoolEntry;
public sealed record JavaClassInfo(ushort NameIndex) : IJavaConstantPoolEntry;
public sealed record JavaStringInfo(ushort StringIndex) : IJavaConstantPoolEntry;
public sealed record JavaFieldrefInfo(ushort ClassIndex, ushort NameAndTypeIndex) : IJavaConstantPoolEntry;
public sealed record JavaMethodrefInfo(ushort ClassIndex, ushort NameAndTypeIndex) : IJavaConstantPoolEntry;
public sealed record JavaInterfaceMethodrefInfo(ushort ClassIndex, ushort NameAndTypeIndex) : IJavaConstantPoolEntry;
public sealed record JavaNameAndTypeInfo(ushort NameIndex, ushort DescriptorIndex) : IJavaConstantPoolEntry;
public sealed record JavaMethodHandleInfo(byte ReferenceKind, ushort ReferenceIndex) : IJavaConstantPoolEntry;
public sealed record JavaMethodTypeInfo(ushort DescriptorIndex) : IJavaConstantPoolEntry;
public sealed record JavaInvokeDynamicInfo(ushort BootstrapMethodAttributeIndex, ushort NameAndTypeIndex) : IJavaConstantPoolEntry;
public sealed record JavaModuleInfo(ushort NameIndex) : IJavaConstantPoolEntry;
public sealed record JavaPackageInfo(ushort NameIndex) : IJavaConstantPoolEntry;

public sealed class JavaClassReader
{
    private readonly ReadOnlyMemory<byte> _buffer;

    public JavaClassReader(ReadOnlyMemory<byte> buffer)
    {
        _buffer = buffer;
    }

    public int Offset { get; private set; }

    public byte ReadU1() => _buffer.Span[Offset++];

    public ushort ReadU2()
    {
        var value = BinaryPrimitives.ReadUInt16BigEndian(_buffer.Span.Slice(Offset, 2));
        Offset += 2;
        return value;
    }

    public uint ReadU4()
    {
        var value = BinaryPrimitives.ReadUInt32BigEndian(_buffer.Span.Slice(Offset, 4));
        Offset += 4;
        return value;
    }

    public ulong ReadU8()
    {
        var value = BinaryPrimitives.ReadUInt64BigEndian(_buffer.Span.Slice(Offset, 8));
        Offset += 8;
        return value;
    }

    public ReadOnlyMemory<byte> ReadBytes(int count)
    {
        var value = _buffer.Slice(Offset, count);
        Offset += count;
        return value;
    }

    public string ReadUtf8()
    {
        var length = ReadU2();
        var bytes = ReadBytes(length);
        return Encoding.UTF8.GetString(bytes.Span);
    }

    public void Skip(int count) => Offset += count;
}
