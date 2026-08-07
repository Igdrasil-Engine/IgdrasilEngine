using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Threading;

namespace DotJava;

public class JavaTranslator
{
    private static readonly MethodInfo TypeGetTypeFromHandleMethod =
        typeof(Type).GetMethod(nameof(Type.GetTypeFromHandle), [typeof(RuntimeTypeHandle)])!;

    private static readonly MethodInfo AllocateUninitializedObjectMethod =
        typeof(JavaRuntimeHelpers).GetMethod(nameof(JavaRuntimeHelpers.AllocateUninitializedObject), [typeof(Type)])!;

    private static readonly MethodInfo LongCompareMethod =
        typeof(JavaRuntimeHelpers).GetMethod(nameof(JavaRuntimeHelpers.LongCompare), [typeof(long), typeof(long)])!;

    private static readonly MethodInfo FloatCompareLessMethod =
        typeof(JavaRuntimeHelpers).GetMethod(nameof(JavaRuntimeHelpers.FloatCompareLess), [typeof(float), typeof(float)])!;

    private static readonly MethodInfo FloatCompareGreaterMethod =
        typeof(JavaRuntimeHelpers).GetMethod(nameof(JavaRuntimeHelpers.FloatCompareGreater), [typeof(float), typeof(float)])!;

    private static readonly MethodInfo DoubleCompareLessMethod =
        typeof(JavaRuntimeHelpers).GetMethod(nameof(JavaRuntimeHelpers.DoubleCompareLess), [typeof(double), typeof(double)])!;

    private static readonly MethodInfo DoubleCompareGreaterMethod =
        typeof(JavaRuntimeHelpers).GetMethod(nameof(JavaRuntimeHelpers.DoubleCompareGreater), [typeof(double), typeof(double)])!;

    private static readonly MethodInfo MonitorEnterMethod =
        typeof(Monitor).GetMethod(nameof(Monitor.Enter), [typeof(object)])!;

    private static readonly MethodInfo MonitorExitMethod =
        typeof(Monitor).GetMethod(nameof(Monitor.Exit), [typeof(object)])!;

    private static readonly MethodInfo CreateJaggedArrayMethod =
        typeof(JavaRuntimeHelpers).GetMethod(nameof(JavaRuntimeHelpers.CreateJaggedArray), [typeof(Type), typeof(int[])])!;

    private static readonly MethodInfo InvokeDynamicConcatMethod =
        typeof(JavaRuntimeHelpers).GetMethod(nameof(JavaRuntimeHelpers.InvokeDynamicStringConcat), [typeof(object[]), typeof(string), typeof(object[])])!;

    private static readonly MethodInfo CreateInvokeDynamicFunctionMethod =
        typeof(JavaInvokeDynamicRuntime).GetMethod(nameof(JavaInvokeDynamicRuntime.CreateAdapter), [typeof(object[]), typeof(string), typeof(int), typeof(int)])!;

    public DynamicMethod TranslateMethod(
        JavaClassFile classFile,
        JavaMethodDefinition method,
        IJavaRuntimeResolver resolver)
    {
        ArgumentNullException.ThrowIfNull(classFile);
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(resolver);

        if (method.Code is null)
        {
            throw new NotSupportedException($"Method '{method.Name}' does not contain a Code attribute.");
        }

        var ownerType = resolver.ResolveClassType(classFile, classFile.ThisClassIndex);
        var methodSignature = JavaDescriptorParser.ParseMethodDescriptor(method.Descriptor);
        var clrReturnType = resolver.ResolveDescriptorType(methodSignature.ReturnType);
        var clrParameterTypes = methodSignature.ParameterTypes
            .Select(resolver.ResolveDescriptorType)
            .ToArray();

        var dynamicMethod = new DynamicMethod(
            name: $"{ownerType.Name}_{method.Name}",
            returnType: clrReturnType,
            parameterTypes: BuildClrParameterList(method, ownerType, clrParameterTypes),
            m: typeof(JavaTranslator).Module,
            skipVisibility: true);

        var il = dynamicMethod.GetILGenerator();
        var labels = BuildLabelMap(il, method.Code.Code);
        var localSlots = BuildInitialLocalSlots(method, ownerType, methodSignature, resolver);
        var localBuilders = DeclareLocals(il, localSlots);
        InitializeArgumentLocals(il, localSlots, localBuilders);
        var context = new EmitContext(il, labels, new JavaBytecodeReader(method.Code.Code), classFile, resolver, localSlots, localBuilders);

        while (!context.Reader.EndOfStream)
        {
            var instructionOffset = context.Reader.Offset;
            if (labels.TryGetValue(instructionOffset, out var label))
            {
                il.MarkLabel(label);
            }

            var opCode = (JavaOpCode)context.Reader.ReadU1();
            EmitInstruction(context, opCode, instructionOffset);
        }

        if (!EndsWithRet(method.Code.Code))
        {
            il.Emit(OpCodes.Ret);
        }

        return dynamicMethod;
    }

    private static LocalBuilder?[] DeclareLocals(ILGenerator il, IReadOnlyList<JvmValueInfo?> localSlots)
    {
        var builders = new LocalBuilder?[localSlots.Count];

        for (var i = 0; i < localSlots.Count; i++)
        {
            if (localSlots[i] is not { } slot || builders[i] is not null)
            {
                continue;
            }

            var builder = il.DeclareLocal(slot.Type);
            builders[i] = builder;

            if (slot.IsCategory2 && i + 1 < builders.Length && localSlots[i + 1] == slot)
            {
                builders[i + 1] = builder;
            }
        }

        return builders;
    }

    private static void InitializeArgumentLocals(
        ILGenerator il,
        IReadOnlyList<JvmValueInfo?> localSlots,
        IReadOnlyList<LocalBuilder?> localBuilders)
    {
        var argIndex = 0;

        for (var slotIndex = 0; slotIndex < localSlots.Count; slotIndex++)
        {
            if (localSlots[slotIndex] is null)
            {
                continue;
            }

            if (slotIndex > 0 && localBuilders[slotIndex] == localBuilders[slotIndex - 1])
            {
                continue;
            }

            il.Emit(OpCodes.Ldarg, argIndex++);
            il.Emit(OpCodes.Stloc, localBuilders[slotIndex]!);
        }
    }

    private static JvmValueInfo?[] BuildInitialLocalSlots(
        JavaMethodDefinition method,
        Type ownerType,
        JavaMethodDescriptor signature,
        IJavaRuntimeResolver resolver)
    {
        var maxLocals = method.Code?.MaxLocals ?? 0;
        var slots = new JvmValueInfo?[maxLocals];
        var slot = 0;

        if ((method.AccessFlags & JavaAccessFlags.Static) == 0)
        {
            slots[slot++] = JvmValueInfo.ForType(ownerType);
        }

        foreach (var parameter in signature.ParameterTypes)
        {
            var clrType = resolver.ResolveDescriptorType(parameter);
            var info = JvmValueInfo.ForType(clrType);
            slots[slot] = info;
            slot += info.IsCategory2 ? 2 : 1;
        }

        return slots;
    }

    private static Type[] BuildClrParameterList(JavaMethodDefinition method, Type ownerType, IReadOnlyList<Type> parameterTypes)
    {
        var isStatic = (method.AccessFlags & JavaAccessFlags.Static) != 0;
        if (isStatic)
        {
            return parameterTypes.ToArray();
        }

        var result = new Type[parameterTypes.Count + 1];
        result[0] = ownerType;
        for (var i = 0; i < parameterTypes.Count; i++)
        {
            result[i + 1] = parameterTypes[i];
        }

        return result;
    }

    private static bool EndsWithRet(ReadOnlyMemory<byte> code)
    {
        if (code.IsEmpty)
        {
            return false;
        }

        var last = (JavaOpCode)code.Span[^1];
        return last is JavaOpCode.IReturn
            or JavaOpCode.LReturn
            or JavaOpCode.FReturn
            or JavaOpCode.DReturn
            or JavaOpCode.AReturn
            or JavaOpCode.Return
            or JavaOpCode.AThrow;
    }

    private static Dictionary<int, Label> BuildLabelMap(ILGenerator il, ReadOnlyMemory<byte> code)
    {
        var labels = new Dictionary<int, Label>();
        var reader = new JavaBytecodeReader(code);

        while (!reader.EndOfStream)
        {
            var instructionOffset = reader.Offset;
            var opCode = (JavaOpCode)reader.ReadU1();
            CollectLabels(il, labels, reader, opCode, instructionOffset);
        }

        return labels;
    }

    private static void CollectLabels(
        ILGenerator il,
        Dictionary<int, Label> labels,
        JavaBytecodeReader reader,
        JavaOpCode opCode,
        int instructionOffset)
    {
        switch (opCode)
        {
            case JavaOpCode.IfEq:
            case JavaOpCode.IfNe:
            case JavaOpCode.IfLt:
            case JavaOpCode.IfGe:
            case JavaOpCode.IfGt:
            case JavaOpCode.IfLe:
            case JavaOpCode.IfICmpEq:
            case JavaOpCode.IfICmpNe:
            case JavaOpCode.IfICmpLt:
            case JavaOpCode.IfICmpGe:
            case JavaOpCode.IfICmpGt:
            case JavaOpCode.IfICmpLe:
            case JavaOpCode.IfACmpEq:
            case JavaOpCode.IfACmpNe:
            case JavaOpCode.Goto:
            case JavaOpCode.Jsr:
            case JavaOpCode.IfNull:
            case JavaOpCode.IfNonNull:
                RegisterLabel(il, labels, instructionOffset + reader.ReadS2());
                break;

            case JavaOpCode.GotoW:
            case JavaOpCode.JsrW:
                RegisterLabel(il, labels, instructionOffset + reader.ReadS4());
                break;

            case JavaOpCode.TableSwitch:
            {
                reader.AlignTo4BytesFromMethodStart();
                RegisterLabel(il, labels, instructionOffset + reader.ReadS4());
                var low = reader.ReadS4();
                var high = reader.ReadS4();
                var count = checked(high - low + 1);
                for (var i = 0; i < count; i++)
                {
                    RegisterLabel(il, labels, instructionOffset + reader.ReadS4());
                }

                break;
            }

            case JavaOpCode.LookUpSwitch:
            {
                reader.AlignTo4BytesFromMethodStart();
                RegisterLabel(il, labels, instructionOffset + reader.ReadS4());
                var pairCount = reader.ReadS4();
                for (var i = 0; i < pairCount; i++)
                {
                    _ = reader.ReadS4();
                    RegisterLabel(il, labels, instructionOffset + reader.ReadS4());
                }

                break;
            }

            case JavaOpCode.Wide:
            {
                var internalOpCode = (JavaOpCode)reader.ReadU1();
                switch (internalOpCode)
                {
                    case JavaOpCode.IInc:
                        reader.Skip(4);
                        break;
                    case JavaOpCode.ILoad:
                    case JavaOpCode.LLoad:
                    case JavaOpCode.FLoad:
                    case JavaOpCode.DLoad:
                    case JavaOpCode.ALoad:
                    case JavaOpCode.IStore:
                    case JavaOpCode.LStore:
                    case JavaOpCode.FStore:
                    case JavaOpCode.DStore:
                    case JavaOpCode.AStore:
                    case JavaOpCode.Ret:
                        reader.Skip(2);
                        break;
                    default:
                        throw new NotSupportedException($"Unsupported wide opcode: {internalOpCode}");
                }

                break;
            }

            default:
                reader.Skip(GetOperandSize(opCode));
                break;
        }
    }

    private static void RegisterLabel(ILGenerator il, IDictionary<int, Label> labels, int targetOffset)
    {
        if (!labels.ContainsKey(targetOffset))
        {
            labels[targetOffset] = il.DefineLabel();
        }
    }

    private static int GetOperandSize(JavaOpCode opCode) =>
        opCode switch
        {
            JavaOpCode.BIPush => 1,
            JavaOpCode.SIPush => 2,
            JavaOpCode.LDC => 1,
            JavaOpCode.LDCW => 2,
            JavaOpCode.LDC2W => 2,
            JavaOpCode.ILoad or JavaOpCode.LLoad or JavaOpCode.FLoad or JavaOpCode.DLoad or JavaOpCode.ALoad => 1,
            JavaOpCode.IStore or JavaOpCode.LStore or JavaOpCode.FStore or JavaOpCode.DStore or JavaOpCode.AStore => 1,
            JavaOpCode.IInc => 2,
            JavaOpCode.GetStatic or JavaOpCode.PutStatic or JavaOpCode.GetField or JavaOpCode.PutField => 2,
            JavaOpCode.InvokeVirtual or JavaOpCode.InvokeSpecial or JavaOpCode.InvokeStatic => 2,
            JavaOpCode.InvokeInterface => 4,
            JavaOpCode.InvokeDynamic => 4,
            JavaOpCode.New or JavaOpCode.ANewArray or JavaOpCode.CheckCast or JavaOpCode.InstanceOf => 2,
            JavaOpCode.NewArray => 1,
            JavaOpCode.MultiANewArray => 3,
            _ => 0
        };

    private static void EmitInstruction(EmitContext context, JavaOpCode opCode, int instructionOffset)
    {
        var il = context.Il;
        var reader = context.Reader;

        switch (opCode)
        {
            case JavaOpCode.Nop:
                break;
            case JavaOpCode.AConstNull:
                il.Emit(OpCodes.Ldnull);
                context.Push(typeof(object));
                break;
            case JavaOpCode.IConstM1:
                il.Emit(OpCodes.Ldc_I4_M1);
                context.Push(typeof(int));
                break;
            case JavaOpCode.IConst0:
                il.Emit(OpCodes.Ldc_I4_0);
                context.Push(typeof(int));
                break;
            case JavaOpCode.IConst1:
                il.Emit(OpCodes.Ldc_I4_1);
                context.Push(typeof(int));
                break;
            case JavaOpCode.IConst2:
                il.Emit(OpCodes.Ldc_I4_2);
                context.Push(typeof(int));
                break;
            case JavaOpCode.IConst3:
                il.Emit(OpCodes.Ldc_I4_3);
                context.Push(typeof(int));
                break;
            case JavaOpCode.IConst4:
                il.Emit(OpCodes.Ldc_I4_4);
                context.Push(typeof(int));
                break;
            case JavaOpCode.IConst5:
                il.Emit(OpCodes.Ldc_I4_5);
                context.Push(typeof(int));
                break;
            case JavaOpCode.LConst0:
                il.Emit(OpCodes.Ldc_I8, 0L);
                context.Push(typeof(long));
                break;
            case JavaOpCode.LConst1:
                il.Emit(OpCodes.Ldc_I8, 1L);
                context.Push(typeof(long));
                break;
            case JavaOpCode.FConst0:
                il.Emit(OpCodes.Ldc_R4, 0f);
                context.Push(typeof(float));
                break;
            case JavaOpCode.FConst1:
                il.Emit(OpCodes.Ldc_R4, 1f);
                context.Push(typeof(float));
                break;
            case JavaOpCode.FConst2:
                il.Emit(OpCodes.Ldc_R4, 2f);
                context.Push(typeof(float));
                break;
            case JavaOpCode.DConst0:
                il.Emit(OpCodes.Ldc_R8, 0d);
                context.Push(typeof(double));
                break;
            case JavaOpCode.DConst1:
                il.Emit(OpCodes.Ldc_R8, 1d);
                context.Push(typeof(double));
                break;
            case JavaOpCode.BIPush:
                il.Emit(OpCodes.Ldc_I4, (int)reader.ReadS1());
                context.Push(typeof(int));
                break;
            case JavaOpCode.SIPush:
                il.Emit(OpCodes.Ldc_I4, (int)reader.ReadS2());
                context.Push(typeof(int));
                break;
            case JavaOpCode.LDC:
                EmitLdcConstant(context, reader.ReadU1());
                break;
            case JavaOpCode.LDCW:
                EmitLdcConstant(context, reader.ReadU2());
                break;
            case JavaOpCode.LDC2W:
                EmitLdcConstant(context, reader.ReadU2());
                break;
            case JavaOpCode.ILoad:
            case JavaOpCode.LLoad:
            case JavaOpCode.FLoad:
            case JavaOpCode.DLoad:
            case JavaOpCode.ALoad:
            {
                context.EmitLoadLocal(reader.ReadU1());
                break;
            }
            case JavaOpCode.ILoad0:
            case JavaOpCode.LLoad0:
            case JavaOpCode.FLoad0:
            case JavaOpCode.DLoad0:
            case JavaOpCode.ALoad0:
                context.EmitLoadLocal(0);
                break;
            case JavaOpCode.ILoad1:
            case JavaOpCode.LLoad1:
            case JavaOpCode.FLoad1:
            case JavaOpCode.DLoad1:
            case JavaOpCode.ALoad1:
                context.EmitLoadLocal(1);
                break;
            case JavaOpCode.ILoad2:
            case JavaOpCode.LLoad2:
            case JavaOpCode.FLoad2:
            case JavaOpCode.DLoad2:
            case JavaOpCode.ALoad2:
                context.EmitLoadLocal(2);
                break;
            case JavaOpCode.ILoad3:
            case JavaOpCode.LLoad3:
            case JavaOpCode.FLoad3:
            case JavaOpCode.DLoad3:
            case JavaOpCode.ALoad3:
                context.EmitLoadLocal(3);
                break;
            case JavaOpCode.IALoad:
                il.Emit(OpCodes.Ldelem_I4);
                context.Pop();
                context.Pop();
                context.Push(typeof(int));
                break;
            case JavaOpCode.LALoad:
                il.Emit(OpCodes.Ldelem_I8);
                context.Pop();
                context.Pop();
                context.Push(typeof(long));
                break;
            case JavaOpCode.FALoad:
                il.Emit(OpCodes.Ldelem_R4);
                context.Pop();
                context.Pop();
                context.Push(typeof(float));
                break;
            case JavaOpCode.DALoad:
                il.Emit(OpCodes.Ldelem_R8);
                context.Pop();
                context.Pop();
                context.Push(typeof(double));
                break;
            case JavaOpCode.AALoad:
                il.Emit(OpCodes.Ldelem_Ref);
                context.Pop();
                var arrayRef = context.Pop();
                context.Push(arrayRef.Type.IsArray ? arrayRef.Type.GetElementType() ?? typeof(object) : typeof(object));
                break;
            case JavaOpCode.BALoad:
                il.Emit(OpCodes.Ldelem_I1);
                context.Pop();
                context.Pop();
                context.Push(typeof(sbyte));
                break;
            case JavaOpCode.CALoad:
                il.Emit(OpCodes.Ldelem_U2);
                context.Pop();
                context.Pop();
                context.Push(typeof(char));
                break;
            case JavaOpCode.SALoad:
                il.Emit(OpCodes.Ldelem_I2);
                context.Pop();
                context.Pop();
                context.Push(typeof(short));
                break;
            case JavaOpCode.IStore:
            case JavaOpCode.LStore:
            case JavaOpCode.FStore:
            case JavaOpCode.DStore:
            case JavaOpCode.AStore:
            {
                context.EmitStoreLocal(reader.ReadU1());
                break;
            }
            case JavaOpCode.IStore0:
            case JavaOpCode.LStore0:
            case JavaOpCode.FStore0:
            case JavaOpCode.DStore0:
            case JavaOpCode.AStore0:
                context.EmitStoreLocal(0);
                break;
            case JavaOpCode.IStore1:
            case JavaOpCode.LStore1:
            case JavaOpCode.FStore1:
            case JavaOpCode.DStore1:
            case JavaOpCode.AStore1:
                context.EmitStoreLocal(1);
                break;
            case JavaOpCode.IStore2:
            case JavaOpCode.LStore2:
            case JavaOpCode.FStore2:
            case JavaOpCode.DStore2:
            case JavaOpCode.AStore2:
                context.EmitStoreLocal(2);
                break;
            case JavaOpCode.IStore3:
            case JavaOpCode.LStore3:
            case JavaOpCode.FStore3:
            case JavaOpCode.DStore3:
            case JavaOpCode.AStore3:
                context.EmitStoreLocal(3);
                break;
            case JavaOpCode.IAStore:
                il.Emit(OpCodes.Stelem_I4);
                context.Pop();
                context.Pop();
                context.Pop();
                break;
            case JavaOpCode.LAStore:
                il.Emit(OpCodes.Stelem_I8);
                context.Pop();
                context.Pop();
                context.Pop();
                break;
            case JavaOpCode.FAStore:
                il.Emit(OpCodes.Stelem_R4);
                context.Pop();
                context.Pop();
                context.Pop();
                break;
            case JavaOpCode.DAStore:
                il.Emit(OpCodes.Stelem_R8);
                context.Pop();
                context.Pop();
                context.Pop();
                break;
            case JavaOpCode.AAStore:
                il.Emit(OpCodes.Stelem_Ref);
                context.Pop();
                context.Pop();
                context.Pop();
                break;
            case JavaOpCode.BAStore:
                il.Emit(OpCodes.Stelem_I1);
                context.Pop();
                context.Pop();
                context.Pop();
                break;
            case JavaOpCode.CAStore:
                il.Emit(OpCodes.Stelem_I2);
                context.Pop();
                context.Pop();
                context.Pop();
                break;
            case JavaOpCode.SAStore:
                il.Emit(OpCodes.Stelem_I2);
                context.Pop();
                context.Pop();
                context.Pop();
                break;
            case JavaOpCode.Pop:
                if (context.TryPopPendingNew())
                {
                    break;
                }

                il.Emit(OpCodes.Pop);
                context.Pop();
                break;
            case JavaOpCode.Pop2:
                EmitPop2(context);
                break;
            case JavaOpCode.Dup:
                if (context.HasPendingNew)
                {
                    context.MarkPendingNewDuplicated();
                    break;
                }

                il.Emit(OpCodes.Dup);
                context.Push(context.Peek().Type);
                break;
            case JavaOpCode.DupX1:
                EmitDupX1(context);
                break;
            case JavaOpCode.DupX2:
                EmitDupX2(context);
                break;
            case JavaOpCode.Dup2:
                EmitDup2(context);
                break;
            case JavaOpCode.Dup2X1:
                EmitDup2X1(context);
                break;
            case JavaOpCode.Dup2X2:
                EmitDup2X2(context);
                break;
            case JavaOpCode.Swap:
                EmitSwap(context);
                break;
            case JavaOpCode.IAdd:
            case JavaOpCode.LAdd:
            case JavaOpCode.FAdd:
            case JavaOpCode.DAdd:
                il.Emit(OpCodes.Add);
                context.BinaryNumeric(opCode);
                break;
            case JavaOpCode.ISub:
            case JavaOpCode.LSub:
            case JavaOpCode.FSub:
            case JavaOpCode.DSub:
                il.Emit(OpCodes.Sub);
                context.BinaryNumeric(opCode);
                break;
            case JavaOpCode.IMul:
            case JavaOpCode.LMul:
            case JavaOpCode.FMul:
            case JavaOpCode.DMul:
                il.Emit(OpCodes.Mul);
                context.BinaryNumeric(opCode);
                break;
            case JavaOpCode.IDiv:
            case JavaOpCode.LDiv:
            case JavaOpCode.FDiv:
            case JavaOpCode.DDiv:
                il.Emit(OpCodes.Div);
                context.BinaryNumeric(opCode);
                break;
            case JavaOpCode.IRem:
            case JavaOpCode.LRem:
            case JavaOpCode.FRem:
            case JavaOpCode.DRem:
                il.Emit(OpCodes.Rem);
                context.BinaryNumeric(opCode);
                break;
            case JavaOpCode.INeg:
            case JavaOpCode.LNeg:
            case JavaOpCode.FNeg:
            case JavaOpCode.DNeg:
                il.Emit(OpCodes.Neg);
                break;
            case JavaOpCode.IShl:
            case JavaOpCode.LShl:
                il.Emit(OpCodes.Shl);
                break;
            case JavaOpCode.IShr:
            case JavaOpCode.LShr:
                il.Emit(OpCodes.Shr);
                break;
            case JavaOpCode.IUShr:
            case JavaOpCode.LUShr:
                il.Emit(OpCodes.Shr_Un);
                break;
            case JavaOpCode.IAnd:
            case JavaOpCode.LAnd:
                il.Emit(OpCodes.And);
                context.BinaryNumeric(opCode);
                break;
            case JavaOpCode.IOr:
            case JavaOpCode.LOr:
                il.Emit(OpCodes.Or);
                context.BinaryNumeric(opCode);
                break;
            case JavaOpCode.IXor:
            case JavaOpCode.LXor:
                il.Emit(OpCodes.Xor);
                context.BinaryNumeric(opCode);
                break;
            case JavaOpCode.IInc:
            {
                var index = reader.ReadU1();
                var constant = (int)reader.ReadS1();
                context.EmitIncrementLocal(index, constant);
                break;
            }
            case JavaOpCode.L2I:
            case JavaOpCode.F2I:
            case JavaOpCode.D2I:
                il.Emit(OpCodes.Conv_I4);
                context.ReplaceTop(typeof(int));
                break;
            case JavaOpCode.I2L:
            case JavaOpCode.F2L:
            case JavaOpCode.D2L:
                il.Emit(OpCodes.Conv_I8);
                context.ReplaceTop(typeof(long));
                break;
            case JavaOpCode.I2F:
            case JavaOpCode.L2F:
            case JavaOpCode.D2F:
                il.Emit(OpCodes.Conv_R4);
                context.ReplaceTop(typeof(float));
                break;
            case JavaOpCode.I2D:
            case JavaOpCode.L2D:
            case JavaOpCode.F2D:
                il.Emit(OpCodes.Conv_R8);
                context.ReplaceTop(typeof(double));
                break;
            case JavaOpCode.I2B:
                il.Emit(OpCodes.Conv_I1);
                context.ReplaceTop(typeof(sbyte));
                break;
            case JavaOpCode.I2C:
                il.Emit(OpCodes.Conv_U2);
                context.ReplaceTop(typeof(char));
                break;
            case JavaOpCode.I2S:
                il.Emit(OpCodes.Conv_I2);
                context.ReplaceTop(typeof(short));
                break;
            case JavaOpCode.LCmp:
                il.Emit(OpCodes.Call, LongCompareMethod);
                context.Pop();
                context.Pop();
                context.Push(typeof(int));
                break;
            case JavaOpCode.FCmpL:
                il.Emit(OpCodes.Call, FloatCompareLessMethod);
                context.Pop();
                context.Pop();
                context.Push(typeof(int));
                break;
            case JavaOpCode.FCmpG:
                il.Emit(OpCodes.Call, FloatCompareGreaterMethod);
                context.Pop();
                context.Pop();
                context.Push(typeof(int));
                break;
            case JavaOpCode.DCmpL:
                il.Emit(OpCodes.Call, DoubleCompareLessMethod);
                context.Pop();
                context.Pop();
                context.Push(typeof(int));
                break;
            case JavaOpCode.DCmpG:
                il.Emit(OpCodes.Call, DoubleCompareGreaterMethod);
                context.Pop();
                context.Pop();
                context.Push(typeof(int));
                break;
            case JavaOpCode.IfEq:
                context.Pop();
                il.Emit(OpCodes.Brfalse, context.GetLabel(instructionOffset + reader.ReadS2()));
                break;
            case JavaOpCode.IfNe:
                context.Pop();
                il.Emit(OpCodes.Brtrue, context.GetLabel(instructionOffset + reader.ReadS2()));
                break;
            case JavaOpCode.IfLt:
                context.Pop();
                il.Emit(OpCodes.Ldc_I4_0);
                il.Emit(OpCodes.Blt, context.GetLabel(instructionOffset + reader.ReadS2()));
                break;
            case JavaOpCode.IfGe:
                context.Pop();
                il.Emit(OpCodes.Ldc_I4_0);
                il.Emit(OpCodes.Bge, context.GetLabel(instructionOffset + reader.ReadS2()));
                break;
            case JavaOpCode.IfGt:
                context.Pop();
                il.Emit(OpCodes.Ldc_I4_0);
                il.Emit(OpCodes.Bgt, context.GetLabel(instructionOffset + reader.ReadS2()));
                break;
            case JavaOpCode.IfLe:
                context.Pop();
                il.Emit(OpCodes.Ldc_I4_0);
                il.Emit(OpCodes.Ble, context.GetLabel(instructionOffset + reader.ReadS2()));
                break;
            case JavaOpCode.IfICmpEq:
                context.Pop();
                context.Pop();
                il.Emit(OpCodes.Beq, context.GetLabel(instructionOffset + reader.ReadS2()));
                break;
            case JavaOpCode.IfICmpNe:
                context.Pop();
                context.Pop();
                il.Emit(OpCodes.Bne_Un, context.GetLabel(instructionOffset + reader.ReadS2()));
                break;
            case JavaOpCode.IfICmpLt:
                context.Pop();
                context.Pop();
                il.Emit(OpCodes.Blt, context.GetLabel(instructionOffset + reader.ReadS2()));
                break;
            case JavaOpCode.IfICmpGe:
                context.Pop();
                context.Pop();
                il.Emit(OpCodes.Bge, context.GetLabel(instructionOffset + reader.ReadS2()));
                break;
            case JavaOpCode.IfICmpGt:
                context.Pop();
                context.Pop();
                il.Emit(OpCodes.Bgt, context.GetLabel(instructionOffset + reader.ReadS2()));
                break;
            case JavaOpCode.IfICmpLe:
                context.Pop();
                context.Pop();
                il.Emit(OpCodes.Ble, context.GetLabel(instructionOffset + reader.ReadS2()));
                break;
            case JavaOpCode.IfACmpEq:
                context.Pop();
                context.Pop();
                il.Emit(OpCodes.Beq, context.GetLabel(instructionOffset + reader.ReadS2()));
                break;
            case JavaOpCode.IfACmpNe:
                context.Pop();
                context.Pop();
                il.Emit(OpCodes.Bne_Un, context.GetLabel(instructionOffset + reader.ReadS2()));
                break;
            case JavaOpCode.Goto:
                il.Emit(OpCodes.Br, context.GetLabel(instructionOffset + reader.ReadS2()));
                break;
            case JavaOpCode.Jsr:
            case JavaOpCode.Ret:
                throw new NotImplementedException();
            case JavaOpCode.TableSwitch:
                EmitTableSwitch(context, instructionOffset);
                break;
            case JavaOpCode.LookUpSwitch:
                EmitLookupSwitch(context, instructionOffset);
                break;
            case JavaOpCode.IReturn:
            case JavaOpCode.LReturn:
            case JavaOpCode.FReturn:
            case JavaOpCode.DReturn:
            case JavaOpCode.AReturn:
            case JavaOpCode.Return:
                il.Emit(OpCodes.Ret);
                break;
            case JavaOpCode.GetStatic:
            {
                var field = context.ResolveField(reader.ReadU2());
                il.Emit(OpCodes.Ldsfld, field);
                context.Push(field.FieldType);
                break;
            }
            case JavaOpCode.PutStatic:
                il.Emit(OpCodes.Stsfld, context.ResolveField(reader.ReadU2()));
                context.Pop();
                break;
            case JavaOpCode.GetField:
            {
                var field = context.ResolveField(reader.ReadU2());
                il.Emit(OpCodes.Ldfld, field);
                context.Pop();
                context.Push(field.FieldType);
                break;
            }
            case JavaOpCode.PutField:
                il.Emit(OpCodes.Stfld, context.ResolveField(reader.ReadU2()));
                context.Pop();
                context.Pop();
                break;
            case JavaOpCode.InvokeVirtual:
            {
                var methodInfo = (MethodInfo)context.ResolveMethod(reader.ReadU2(), opCode);
                il.Emit(OpCodes.Callvirt, methodInfo);
                context.ApplyMethodCall(methodInfo, isStatic: false);
                break;
            }
            case JavaOpCode.InvokeInterface:
            {
                var methodIndex = reader.ReadU2();
                reader.Skip(2);
                var methodInfo = (MethodInfo)context.ResolveMethod(methodIndex, opCode);
                il.Emit(OpCodes.Callvirt, methodInfo);
                context.ApplyMethodCall(methodInfo, isStatic: false);
                break;
            }
            case JavaOpCode.InvokeSpecial:
            case JavaOpCode.InvokeStatic:
            {
                var methodIndex = reader.ReadU2();
                var methodBase = context.ResolveMethod(methodIndex, opCode);
                if (methodBase is ConstructorInfo)
                {
                    EmitConstructorInvocation(context, (ConstructorInfo)methodBase);
                    break;
                }

                il.Emit(OpCodes.Call, (MethodInfo)methodBase);
                context.ApplyMethodCall((MethodInfo)methodBase, isStatic: opCode == JavaOpCode.InvokeStatic);
                break;
            }
            case JavaOpCode.InvokeDynamic:
                EmitInvokeDynamic(context);
                break;
            case JavaOpCode.New:
            {
                var type = context.ResolveClassTypeFromClassConstant(reader.ReadU2());
                context.BeginPendingNew(type);
                break;
            }
            case JavaOpCode.NewArray:
            {
                var elementType = context.ResolvePrimitiveArrayType(reader.ReadU1());
                il.Emit(OpCodes.Newarr, elementType);
                context.Pop();
                context.Push(elementType.MakeArrayType());
                break;
            }
            case JavaOpCode.ANewArray:
            {
                var elementType = context.ResolveClassTypeFromClassConstant(reader.ReadU2());
                il.Emit(OpCodes.Newarr, elementType);
                context.Pop();
                context.Push(elementType.MakeArrayType());
                break;
            }
            case JavaOpCode.ArrayLength:
                il.Emit(OpCodes.Ldlen);
                il.Emit(OpCodes.Conv_I4);
                context.Pop();
                context.Push(typeof(int));
                break;
            case JavaOpCode.AThrow:
                il.Emit(OpCodes.Throw);
                context.Pop();
                break;
            case JavaOpCode.CheckCast:
                context.ReplaceTop(context.ResolveClassTypeFromClassConstant(reader.ReadU2()));
                il.Emit(OpCodes.Castclass, context.Peek().Type);
                break;
            case JavaOpCode.InstanceOf:
                il.Emit(OpCodes.Isinst, context.ResolveClassTypeFromClassConstant(reader.ReadU2()));
                il.Emit(OpCodes.Ldnull);
                il.Emit(OpCodes.Cgt_Un);
                context.Pop();
                context.Push(typeof(int));
                break;
            case JavaOpCode.MonitorEnter:
                il.Emit(OpCodes.Call, MonitorEnterMethod);
                context.Pop();
                break;
            case JavaOpCode.MonitorExit:
                il.Emit(OpCodes.Call, MonitorExitMethod);
                context.Pop();
                break;
            case JavaOpCode.Wide:
                EmitWideInstruction(context);
                break;
            case JavaOpCode.MultiANewArray:
                EmitMultiANewArray(context);
                break;
            case JavaOpCode.IfNull:
                context.Pop();
                il.Emit(OpCodes.Brfalse, context.GetLabel(instructionOffset + reader.ReadS2()));
                break;
            case JavaOpCode.IfNonNull:
                context.Pop();
                il.Emit(OpCodes.Brtrue, context.GetLabel(instructionOffset + reader.ReadS2()));
                break;
            case JavaOpCode.GotoW:
                il.Emit(OpCodes.Br, context.GetLabel(instructionOffset + reader.ReadS4()));
                break;
            case JavaOpCode.JsrW:
                throw new NotImplementedException();
            case JavaOpCode.BreakPoint:
                il.Emit(OpCodes.Break);
                break;
            case JavaOpCode.ImpDep1:
            case JavaOpCode.ImpDep2:
            default:
                throw new NotSupportedException($"Unsupported JVM opcode: {opCode}");
        }
    }

    private static void EmitTableSwitch(EmitContext context, int instructionOffset)
    {
        var il = context.Il;
        var reader = context.Reader;

        reader.AlignTo4BytesFromMethodStart();
        var defaultTarget = instructionOffset + reader.ReadS4();
        var low = reader.ReadS4();
        var high = reader.ReadS4();
        var jumpCount = checked(high - low + 1);
        var labels = new Label[jumpCount];
        for (var i = 0; i < jumpCount; i++)
        {
            labels[i] = context.GetLabel(instructionOffset + reader.ReadS4());
        }

        if (low != 0)
        {
            il.Emit(OpCodes.Ldc_I4, low);
            il.Emit(OpCodes.Sub);
        }

        il.Emit(OpCodes.Dup);
        il.Emit(OpCodes.Ldc_I4, jumpCount - 1);
        il.Emit(OpCodes.Bgt_Un, context.GetLabel(defaultTarget));
        il.Emit(OpCodes.Switch, labels);
        il.Emit(OpCodes.Br, context.GetLabel(defaultTarget));
    }

    private static void EmitLookupSwitch(EmitContext context, int instructionOffset)
    {
        var il = context.Il;
        var reader = context.Reader;
        reader.AlignTo4BytesFromMethodStart();
        var defaultTarget = instructionOffset + reader.ReadS4();
        var pairCount = reader.ReadS4();
        var keyLocal = il.DeclareLocal(typeof(int));
        il.Emit(OpCodes.Stloc, keyLocal);

        for (var i = 0; i < pairCount; i++)
        {
            var match = reader.ReadS4();
            var target = instructionOffset + reader.ReadS4();
            il.Emit(OpCodes.Ldloc, keyLocal);
            il.Emit(OpCodes.Ldc_I4, match);
            il.Emit(OpCodes.Beq, context.GetLabel(target));
        }

        il.Emit(OpCodes.Br, context.GetLabel(defaultTarget));
    }

    private static void EmitConstructorInvocation(EmitContext context, ConstructorInfo constructor)
    {
        if (!context.TryConsumePendingNew(out var pendingNew))
        {
            context.Il.Emit(OpCodes.Call, constructor);
            context.ApplyConstructorCall(constructor, isPendingNew: false);
            return;
        }

        if (pendingNew.Type != constructor.DeclaringType)
        {
            throw new NotSupportedException(
                $"Pending allocation type '{pendingNew.Type.FullName}' does not match constructor owner '{constructor.DeclaringType?.FullName}'.");
        }

        context.Il.Emit(OpCodes.Newobj, constructor);
        context.ApplyConstructorCall(constructor, isPendingNew: true);
        if (!pendingNew.KeepConstructedReference)
        {
            context.Il.Emit(OpCodes.Pop);
            context.Pop();
        }
    }

    private static void EmitPop2(EmitContext context)
    {
        var top = context.Pop();
        context.Il.Emit(OpCodes.Pop);
        if (!top.IsCategory2)
        {
            context.Pop();
            context.Il.Emit(OpCodes.Pop);
        }
    }

    private static void EmitSwap(EmitContext context)
    {
        var top = context.Pop();
        var second = context.Pop();
        if (top.IsCategory2 || second.IsCategory2)
        {
            throw new NotSupportedException("swap currently supports only category-1 values.");
        }

        var il = context.Il;
        var topLocal = il.DeclareLocal(top.Type);
        var secondLocal = il.DeclareLocal(second.Type);
        il.Emit(OpCodes.Stloc, topLocal);
        il.Emit(OpCodes.Stloc, secondLocal);
        il.Emit(OpCodes.Ldloc, topLocal);
        il.Emit(OpCodes.Ldloc, secondLocal);
        context.Push(top.Type);
        context.Push(second.Type);
    }

    private static void EmitDupX1(EmitContext context)
    {
        var top = context.Pop();
        var second = context.Pop();
        if (top.IsCategory2 || second.IsCategory2)
        {
            throw new NotSupportedException("dup_x1 currently supports only category-1 values.");
        }

        var il = context.Il;
        var topLocal = il.DeclareLocal(top.Type);
        var secondLocal = il.DeclareLocal(second.Type);
        il.Emit(OpCodes.Stloc, topLocal);
        il.Emit(OpCodes.Stloc, secondLocal);
        il.Emit(OpCodes.Ldloc, topLocal);
        il.Emit(OpCodes.Ldloc, secondLocal);
        il.Emit(OpCodes.Ldloc, topLocal);
        context.Push(top.Type);
        context.Push(second.Type);
        context.Push(top.Type);
    }

    private static void EmitDup2(EmitContext context)
    {
        var top = context.Pop();
        var il = context.Il;

        if (top.IsCategory2)
        {
            var temp = il.DeclareLocal(top.Type);
            il.Emit(OpCodes.Stloc, temp);
            il.Emit(OpCodes.Ldloc, temp);
            il.Emit(OpCodes.Ldloc, temp);
            context.Push(top.Type);
            context.Push(top.Type);
            return;
        }

        var second = context.Pop();
        if (second.IsCategory2)
        {
            throw new NotSupportedException("dup2 with mixed category-2/category-1 operands is not supported.");
        }

        var topLocal = il.DeclareLocal(top.Type);
        var secondLocal = il.DeclareLocal(second.Type);
        il.Emit(OpCodes.Stloc, topLocal);
        il.Emit(OpCodes.Stloc, secondLocal);
        il.Emit(OpCodes.Ldloc, secondLocal);
        il.Emit(OpCodes.Ldloc, topLocal);
        il.Emit(OpCodes.Ldloc, secondLocal);
        il.Emit(OpCodes.Ldloc, topLocal);
        context.Push(second.Type);
        context.Push(top.Type);
        context.Push(second.Type);
        context.Push(top.Type);
    }

    private static void EmitDupX2(EmitContext context)
    {
        var top = context.Pop();
        if (top.IsCategory2)
        {
            throw new NotSupportedException("dup_x2 requires a category-1 top value.");
        }

        var second = context.Pop();
        if (second.IsCategory2)
        {
            EmitReorderedValues(context, [top, second], [0, 1, 0]);
            return;
        }

        var third = context.Pop();
        if (third.IsCategory2)
        {
            throw new NotSupportedException("dup_x2 with category-2 third value is not a valid JVM form.");
        }

        EmitReorderedValues(context, [top, second, third], [0, 2, 1, 0]);
    }

    private static void EmitDup2X1(EmitContext context)
    {
        var top = context.Pop();
        if (top.IsCategory2)
        {
            var second = context.Pop();
            if (second.IsCategory2)
            {
                throw new NotSupportedException("dup2_x1 with category-2 second value is not a valid JVM form.");
            }

            EmitReorderedValues(context, [top, second], [0, 1, 0]);
            return;
        }

        var secondTop = context.Pop();
        if (secondTop.IsCategory2)
        {
            throw new NotSupportedException("dup2_x1 with mixed category-2/category-1 pair is not supported.");
        }

        var third = context.Pop();
        if (third.IsCategory2)
        {
            throw new NotSupportedException("dup2_x1 with category-2 third value is not a valid JVM form.");
        }

        EmitReorderedValues(context, [top, secondTop, third], [1, 0, 2, 1, 0]);
    }

    private static void EmitDup2X2(EmitContext context)
    {
        var top = context.Pop();
        if (top.IsCategory2)
        {
            var second = context.Pop();
            if (second.IsCategory2)
            {
                EmitReorderedValues(context, [top, second], [0, 1, 0]);
                return;
            }

            var thirdUnderTop = context.Pop();
            if (thirdUnderTop.IsCategory2)
            {
                throw new NotSupportedException("dup2_x2 with category-2 third value is not a valid JVM form.");
            }

            EmitReorderedValues(context, [top, second, thirdUnderTop], [0, 2, 1, 0]);
            return;
        }

        var secondTop = context.Pop();
        if (secondTop.IsCategory2)
        {
            throw new NotSupportedException("dup2_x2 with mixed category-2/category-1 pair is not supported.");
        }

        var third = context.Pop();
        if (third.IsCategory2)
        {
            EmitReorderedValues(context, [top, secondTop, third], [1, 0, 2, 1, 0]);
            return;
        }

        var fourth = context.Pop();
        if (fourth.IsCategory2)
        {
            throw new NotSupportedException("dup2_x2 with category-2 fourth value is not a valid JVM form.");
        }

        EmitReorderedValues(context, [top, secondTop, third, fourth], [1, 0, 3, 2, 1, 0]);
    }

    private static void EmitReorderedValues(EmitContext context, IReadOnlyList<JvmValueInfo> topFirstValues, IReadOnlyList<int> reloadOrder)
    {
        var il = context.Il;
        var locals = new LocalBuilder[topFirstValues.Count];
        for (var i = 0; i < topFirstValues.Count; i++)
        {
            locals[i] = il.DeclareLocal(topFirstValues[i].Type);
            il.Emit(OpCodes.Stloc, locals[i]);
        }

        foreach (var index in reloadOrder)
        {
            il.Emit(OpCodes.Ldloc, locals[index]);
            context.Push(topFirstValues[index].Type);
        }
    }

    private static void EmitMultiANewArray(EmitContext context)
    {
        var il = context.Il;
        var reader = context.Reader;
        var arrayType = context.ResolveClassTypeFromClassConstant(reader.ReadU2());
        var dimensions = reader.ReadU1();
        var lengthsLocal = il.DeclareLocal(typeof(int[]));
        var dimensionLocals = new LocalBuilder[dimensions];

        for (var i = dimensions - 1; i >= 0; i--)
        {
            dimensionLocals[i] = il.DeclareLocal(typeof(int));
            il.Emit(OpCodes.Stloc, dimensionLocals[i]);
        }

        il.Emit(OpCodes.Ldc_I4, (int)dimensions);
        il.Emit(OpCodes.Newarr, typeof(int));
        il.Emit(OpCodes.Stloc, lengthsLocal);

        for (var i = 0; i < dimensions; i++)
        {
            il.Emit(OpCodes.Ldloc, lengthsLocal);
            il.Emit(OpCodes.Ldc_I4, i);
            il.Emit(OpCodes.Ldloc, dimensionLocals[i]);
            il.Emit(OpCodes.Stelem_I4);
        }

        var leafType = GetLeafElementType(arrayType);
        il.Emit(OpCodes.Ldtoken, leafType);
        il.Emit(OpCodes.Call, TypeGetTypeFromHandleMethod);
        il.Emit(OpCodes.Ldloc, lengthsLocal);
        il.Emit(OpCodes.Call, CreateJaggedArrayMethod);
        il.Emit(OpCodes.Castclass, arrayType);
    }

    private static void EmitInvokeDynamic(EmitContext context)
    {
        var reader = context.Reader;
        var invokeDynamicIndex = reader.ReadU2();
        reader.Skip(2);

        var invokeDynamicInfo = context.ClassFile.ConstantPool.Get<JavaInvokeDynamicInfo>(invokeDynamicIndex);
        var nameAndType = context.ClassFile.ConstantPool.GetNameAndType(invokeDynamicInfo.NameAndTypeIndex);
        var descriptor = JavaDescriptorParser.ParseMethodDescriptor(nameAndType.Descriptor);

        if (TryEmitStringConcatInvokeDynamic(context, invokeDynamicInfo, descriptor))
        {
            return;
        }

        if (TryEmitLambdaMetafactoryInvokeDynamic(context, invokeDynamicInfo, descriptor))
        {
            return;
        }

        var method = context.Resolver.ResolveInvokeDynamicMethod(context.ClassFile, invokeDynamicIndex);
        context.Il.Emit(OpCodes.Call, method);
        context.ApplyMethodCall(method, isStatic: true);
    }

    private static bool TryEmitStringConcatInvokeDynamic(
        EmitContext context,
        JavaInvokeDynamicInfo invokeDynamicInfo,
        JavaMethodDescriptor descriptor)
    {
        if (invokeDynamicInfo.BootstrapMethodAttributeIndex >= context.ClassFile.BootstrapMethods.Count)
        {
            return false;
        }

        var bootstrap = context.ClassFile.BootstrapMethods[invokeDynamicInfo.BootstrapMethodAttributeIndex];
        var handle = context.ClassFile.ConstantPool.Get<JavaMethodHandleInfo>(bootstrap.BootstrapMethodRef);
        var bootstrapMember = context.ClassFile.ConstantPool.GetMemberReference(handle.ReferenceIndex);

        if (bootstrapMember.OwnerInternalName != "java/lang/invoke/StringConcatFactory")
        {
            return false;
        }

        string recipe;
        object?[] constants;
        switch (bootstrapMember.NameAndType.Name)
        {
            case "makeConcat":
                recipe = new string('\u0001', descriptor.ParameterTypes.Count);
                constants = [];
                break;
            case "makeConcatWithConstants":
                recipe = bootstrap.BootstrapArguments.Count > 0
                    ? context.Resolver.ResolveConstant(context.ClassFile, bootstrap.BootstrapArguments[0]) as string ?? string.Empty
                    : string.Empty;
                constants = bootstrap.BootstrapArguments
                    .Skip(1)
                    .Select(index => context.Resolver.ResolveConstant(context.ClassFile, index))
                    .ToArray();
                break;
            default:
                return false;
        }

        EmitObjectArrayFromArguments(context, descriptor.ParameterTypes
            .Select(context.Resolver.ResolveDescriptorType)
            .ToArray());
        context.Il.Emit(OpCodes.Ldstr, recipe);
        EmitConstantObjectArray(context, constants);
        context.Il.Emit(OpCodes.Call, InvokeDynamicConcatMethod);
        context.Push(typeof(string));
        return true;
    }

    private static bool TryEmitLambdaMetafactoryInvokeDynamic(
        EmitContext context,
        JavaInvokeDynamicInfo invokeDynamicInfo,
        JavaMethodDescriptor descriptor)
    {
        if (invokeDynamicInfo.BootstrapMethodAttributeIndex >= context.ClassFile.BootstrapMethods.Count)
        {
            return false;
        }

        var bootstrap = context.ClassFile.BootstrapMethods[invokeDynamicInfo.BootstrapMethodAttributeIndex];
        var handle = context.ClassFile.ConstantPool.Get<JavaMethodHandleInfo>(bootstrap.BootstrapMethodRef);
        var bootstrapMember = context.ClassFile.ConstantPool.GetMemberReference(handle.ReferenceIndex);

        if (bootstrapMember.OwnerInternalName != "java/lang/invoke/LambdaMetafactory"
            || (bootstrapMember.NameAndType.Name != "metafactory"
                && bootstrapMember.NameAndType.Name != "altMetafactory"))
        {
            return false;
        }

        var returnType = context.Resolver.ResolveDescriptorType(descriptor.ReturnType);
        if (!TryGetLambdaAdapterKind(returnType, out var adapterKind))
        {
            return false;
        }

        if (bootstrap.BootstrapArguments.Count < 2)
        {
            return false;
        }

        var implementationHandle = context.ClassFile.ConstantPool.Get<JavaMethodHandleInfo>(bootstrap.BootstrapArguments[1]);
        if (!TryGetLambdaBindingKind(implementationHandle.ReferenceKind, descriptor.ParameterTypes.Count, out var bindingKind))
        {
            throw new NotSupportedException(
                $"Unsupported LambdaMetafactory implementation handle kind '{implementationHandle.ReferenceKind}'.");
        }

        var implementationMember = context.ClassFile.ConstantPool.GetMemberReference(implementationHandle.ReferenceIndex);
        var methodKey = $"{implementationMember.OwnerInternalName}::{implementationMember.NameAndType.Name}{implementationMember.NameAndType.Descriptor}";
        EmitObjectArrayFromArguments(
            context,
            descriptor.ParameterTypes.Select(context.Resolver.ResolveDescriptorType).ToArray());
        context.Il.Emit(OpCodes.Ldstr, methodKey);
        context.Il.Emit(OpCodes.Ldc_I4, (int)adapterKind);
        context.Il.Emit(OpCodes.Ldc_I4, (int)bindingKind);
        context.Il.Emit(OpCodes.Call, CreateInvokeDynamicFunctionMethod);
        context.Push(returnType);
        return true;
    }

    private static bool TryGetLambdaAdapterKind(Type returnType, out JavaLambdaAdapterKind adapterKind)
    {
        if (returnType == typeof(IJavaFunction))
        {
            adapterKind = JavaLambdaAdapterKind.Function;
            return true;
        }

        if (returnType == typeof(IJavaSupplier))
        {
            adapterKind = JavaLambdaAdapterKind.Supplier;
            return true;
        }

        if (returnType == typeof(IJavaConsumer))
        {
            adapterKind = JavaLambdaAdapterKind.Consumer;
            return true;
        }

        if (returnType == typeof(IJavaPredicate))
        {
            adapterKind = JavaLambdaAdapterKind.Predicate;
            return true;
        }

        if (returnType == typeof(IJavaUnaryOperator))
        {
            adapterKind = JavaLambdaAdapterKind.UnaryOperator;
            return true;
        }

        if (returnType == typeof(IJavaBiFunction))
        {
            adapterKind = JavaLambdaAdapterKind.BiFunction;
            return true;
        }

        if (returnType == typeof(IJavaBiConsumer))
        {
            adapterKind = JavaLambdaAdapterKind.BiConsumer;
            return true;
        }

        if (returnType == typeof(IJavaBiPredicate))
        {
            adapterKind = JavaLambdaAdapterKind.BiPredicate;
            return true;
        }

        if (returnType == typeof(IJavaBinaryOperator))
        {
            adapterKind = JavaLambdaAdapterKind.BinaryOperator;
            return true;
        }

        adapterKind = default;
        return false;
    }

    private static bool TryGetLambdaBindingKind(byte referenceKind, int capturedParameterCount, out JavaLambdaBindingKind bindingKind)
    {
        switch (referenceKind)
        {
            case 6:
                bindingKind = JavaLambdaBindingKind.Static;
                return true;
            case 5:
                bindingKind = capturedParameterCount > 0
                    ? JavaLambdaBindingKind.BoundInstance
                    : JavaLambdaBindingKind.UnboundInstance;
                return true;
            default:
                bindingKind = default;
                return false;
        }
    }

    private static void EmitObjectArrayFromArguments(EmitContext context, IReadOnlyList<Type> parameterTypes)
    {
        var il = context.Il;
        var locals = new LocalBuilder[parameterTypes.Count];

        for (var i = parameterTypes.Count - 1; i >= 0; i--)
        {
            context.Pop();
            locals[i] = il.DeclareLocal(parameterTypes[i]);
            il.Emit(OpCodes.Stloc, locals[i]);
        }

        il.Emit(OpCodes.Ldc_I4, parameterTypes.Count);
        il.Emit(OpCodes.Newarr, typeof(object));

        for (var i = 0; i < parameterTypes.Count; i++)
        {
            il.Emit(OpCodes.Dup);
            il.Emit(OpCodes.Ldc_I4, i);
            il.Emit(OpCodes.Ldloc, locals[i]);
            if (parameterTypes[i].IsValueType)
            {
                il.Emit(OpCodes.Box, parameterTypes[i]);
            }

            il.Emit(OpCodes.Stelem_Ref);
        }
    }

    private static void EmitConstantObjectArray(EmitContext context, IReadOnlyList<object?> constants)
    {
        var il = context.Il;
        il.Emit(OpCodes.Ldc_I4, constants.Count);
        il.Emit(OpCodes.Newarr, typeof(object));

        for (var i = 0; i < constants.Count; i++)
        {
            il.Emit(OpCodes.Dup);
            il.Emit(OpCodes.Ldc_I4, i);
            EmitObjectConstant(il, constants[i]);
            il.Emit(OpCodes.Stelem_Ref);
        }
    }

    private static void EmitObjectConstant(ILGenerator il, object? value)
    {
        switch (value)
        {
            case null:
                il.Emit(OpCodes.Ldnull);
                break;
            case string stringValue:
                il.Emit(OpCodes.Ldstr, stringValue);
                break;
            case int intValue:
                il.Emit(OpCodes.Ldc_I4, intValue);
                il.Emit(OpCodes.Box, typeof(int));
                break;
            case long longValue:
                il.Emit(OpCodes.Ldc_I8, longValue);
                il.Emit(OpCodes.Box, typeof(long));
                break;
            case float floatValue:
                il.Emit(OpCodes.Ldc_R4, floatValue);
                il.Emit(OpCodes.Box, typeof(float));
                break;
            case double doubleValue:
                il.Emit(OpCodes.Ldc_R8, doubleValue);
                il.Emit(OpCodes.Box, typeof(double));
                break;
            case bool boolValue:
                il.Emit(boolValue ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0);
                il.Emit(OpCodes.Box, typeof(bool));
                break;
            case char charValue:
                il.Emit(OpCodes.Ldc_I4, (int)charValue);
                il.Emit(OpCodes.Box, typeof(char));
                break;
            case Type typeValue:
                il.Emit(OpCodes.Ldtoken, typeValue);
                il.Emit(OpCodes.Call, TypeGetTypeFromHandleMethod);
                break;
            default:
                throw new NotSupportedException($"Unsupported invokedynamic bootstrap constant type: {value.GetType().FullName}");
        }
    }

    private static Type GetLeafElementType(Type arrayType)
    {
        var current = arrayType;
        while (current.IsArray)
        {
            current = current.GetElementType()!;
        }

        return current;
    }

    private static void EmitLdcConstant(EmitContext context, ushort constantPoolIndex)
    {
        var constant = context.Resolver.ResolveConstant(context.ClassFile, constantPoolIndex);
        var il = context.Il;

        switch (constant)
        {
            case int intValue:
                il.Emit(OpCodes.Ldc_I4, intValue);
                context.Push(typeof(int));
                break;
            case float floatValue:
                il.Emit(OpCodes.Ldc_R4, floatValue);
                context.Push(typeof(float));
                break;
            case long longValue:
                il.Emit(OpCodes.Ldc_I8, longValue);
                context.Push(typeof(long));
                break;
            case double doubleValue:
                il.Emit(OpCodes.Ldc_R8, doubleValue);
                context.Push(typeof(double));
                break;
            case string stringValue:
                il.Emit(OpCodes.Ldstr, stringValue);
                context.Push(typeof(string));
                break;
            case Type typeValue:
                il.Emit(OpCodes.Ldtoken, typeValue);
                il.Emit(OpCodes.Call, TypeGetTypeFromHandleMethod);
                context.Push(typeof(Type));
                break;
            case null:
                il.Emit(OpCodes.Ldnull);
                context.Push(typeof(object));
                break;
            default:
                throw new NotSupportedException($"Unsupported LDC constant type: {constant.GetType().FullName}");
        }
    }

    private static void EmitWideInstruction(EmitContext context)
    {
        var il = context.Il;
        var reader = context.Reader;
        var internalOpCode = (JavaOpCode)reader.ReadU1();

        switch (internalOpCode)
        {
            case JavaOpCode.IInc:
            {
                var index = reader.ReadU2();
                var constant = (int)reader.ReadS2();
                context.EmitIncrementLocal(index, constant);
                break;
            }
            case JavaOpCode.ILoad:
            case JavaOpCode.LLoad:
            case JavaOpCode.FLoad:
            case JavaOpCode.DLoad:
            case JavaOpCode.ALoad:
                context.EmitLoadLocal(reader.ReadU2());
                break;
            case JavaOpCode.IStore:
            case JavaOpCode.LStore:
            case JavaOpCode.FStore:
            case JavaOpCode.DStore:
            case JavaOpCode.AStore:
                context.EmitStoreLocal(reader.ReadU2());
                break;
            case JavaOpCode.Ret:
                throw new NotImplementedException();
            default:
                throw new NotSupportedException($"Unsupported wide opcode: {internalOpCode}");
        }
    }

    private sealed class EmitContext
    {
        public EmitContext(
            ILGenerator il,
            Dictionary<int, Label> labels,
            JavaBytecodeReader reader,
            JavaClassFile classFile,
            IJavaRuntimeResolver resolver,
            JvmValueInfo?[] localSlots,
            LocalBuilder?[] localBuilders)
        {
            Il = il;
            Labels = labels;
            Reader = reader;
            ClassFile = classFile;
            Resolver = resolver;
            LocalSlots = localSlots;
            LocalBuilders = localBuilders;
        }

        private PendingNewState? _pendingNew;
        private readonly Stack<JvmValueInfo> _operandStack = new();

        public ILGenerator Il { get; }

        public Dictionary<int, Label> Labels { get; }

        public JavaBytecodeReader Reader { get; }

        public JavaClassFile ClassFile { get; }

        public IJavaRuntimeResolver Resolver { get; }

        public JvmValueInfo?[] LocalSlots { get; }

        public LocalBuilder?[] LocalBuilders { get; }

        public bool HasPendingNew => _pendingNew is not null;

        public void Push(Type type) => _operandStack.Push(JvmValueInfo.ForType(type));

        public JvmValueInfo Pop()
        {
            if (_operandStack.Count == 0)
            {
                throw new InvalidOperationException("Operand stack underflow.");
            }

            return _operandStack.Pop();
        }

        public JvmValueInfo Peek()
        {
            if (_operandStack.Count == 0)
            {
                throw new InvalidOperationException("Operand stack underflow.");
            }

            return _operandStack.Peek();
        }

        public void ReplaceTop(Type type)
        {
            Pop();
            Push(type);
        }

        public void LoadLocal(int index)
        {
            if (index < 0 || index >= LocalSlots.Length || LocalSlots[index] is null)
            {
                throw new InvalidOperationException($"Local slot {index} is not initialized.");
            }

            Push(LocalSlots[index]!.Value.Type);
        }

        public void PushLocal(int index) => LoadLocal(index);

        public void StoreLocal(int index)
        {
            var value = Pop();
            AssignLocal(index, value);
        }

        public void AssignLocal(int index, Type type) => AssignLocal(index, JvmValueInfo.ForType(type));

        public void AssignLocal(int index, JvmValueInfo value)
        {
            if (index < 0 || index >= LocalSlots.Length)
            {
                throw new InvalidOperationException($"Local slot {index} is out of range.");
            }

            LocalSlots[index] = value;
            if (value.IsCategory2 && index + 1 < LocalSlots.Length)
            {
                LocalSlots[index + 1] = value;
            }
        }

        public void EmitLoadLocal(int index)
        {
            var local = GetExistingLocalBuilder(index);
            Il.Emit(OpCodes.Ldloc, local);
            LoadLocal(index);
        }

        public void EmitStoreLocal(int index)
        {
            var value = Peek();
            var local = EnsureLocalBuilder(index, value);
            Il.Emit(OpCodes.Stloc, local);
            StoreLocal(index);
        }

        public void EmitIncrementLocal(int index, int constant)
        {
            var local = EnsureLocalBuilder(index, JvmValueInfo.ForType(typeof(int)));
            Il.Emit(OpCodes.Ldloc, local);
            Il.Emit(OpCodes.Ldc_I4, constant);
            Il.Emit(OpCodes.Add);
            Il.Emit(OpCodes.Stloc, local);
            AssignLocal(index, typeof(int));
        }

        public void BinaryNumeric(JavaOpCode opCode)
        {
            Pop();
            Pop();
            Push(opCode switch
            {
                JavaOpCode.IAdd or JavaOpCode.ISub or JavaOpCode.IMul or JavaOpCode.IDiv or JavaOpCode.IRem
                    or JavaOpCode.IAnd or JavaOpCode.IOr or JavaOpCode.IXor => typeof(int),
                JavaOpCode.LAdd or JavaOpCode.LSub or JavaOpCode.LMul or JavaOpCode.LDiv or JavaOpCode.LRem
                    or JavaOpCode.LAnd or JavaOpCode.LOr or JavaOpCode.LXor => typeof(long),
                JavaOpCode.FAdd or JavaOpCode.FSub or JavaOpCode.FMul or JavaOpCode.FDiv or JavaOpCode.FRem => typeof(float),
                JavaOpCode.DAdd or JavaOpCode.DSub or JavaOpCode.DMul or JavaOpCode.DDiv or JavaOpCode.DRem => typeof(double),
                _ => typeof(int)
            });
        }

        public void ApplyMethodCall(MethodInfo method, bool isStatic)
        {
            var parameters = method.GetParameters();
            for (var i = parameters.Length - 1; i >= 0; i--)
            {
                Pop();
            }

            if (!isStatic)
            {
                Pop();
            }

            if (method.ReturnType != typeof(void))
            {
                Push(method.ReturnType);
            }
        }

        public void ApplyConstructorCall(ConstructorInfo constructor, bool isPendingNew)
        {
            var parameters = constructor.GetParameters();
            for (var i = parameters.Length - 1; i >= 0; i--)
            {
                Pop();
            }

            if (!isPendingNew)
            {
                Pop();
            }
            else
            {
                Push(constructor.DeclaringType ?? typeof(object));
            }
        }

        public void BeginPendingNew(Type type)
        {
            _pendingNew = new PendingNewState(type);
        }

        public void MarkPendingNewDuplicated()
        {
            if (_pendingNew is null)
            {
                throw new InvalidOperationException("There is no pending 'new' value to duplicate.");
            }

            _pendingNew = _pendingNew.Value with { KeepConstructedReference = true };
        }

        public bool TryPopPendingNew()
        {
            if (_pendingNew is null)
            {
                return false;
            }

            _pendingNew = null;
            return true;
        }

        public bool TryConsumePendingNew(out PendingNewState pendingNew)
        {
            if (_pendingNew is null)
            {
                pendingNew = default;
                return false;
            }

            pendingNew = _pendingNew.Value;
            _pendingNew = null;
            return true;
        }

        public Label GetLabel(int targetOffset)
        {
            if (!Labels.TryGetValue(targetOffset, out var label))
            {
                throw new InvalidOperationException($"Missing IL label for bytecode offset {targetOffset}.");
            }

            return label;
        }

        public FieldInfo ResolveField(ushort constantPoolIndex) =>
            Resolver.ResolveField(ClassFile, constantPoolIndex);

        public MethodBase ResolveMethod(ushort constantPoolIndex, JavaOpCode opCode) =>
            Resolver.ResolveMethod(ClassFile, constantPoolIndex, opCode);

        public Type ResolveClassTypeFromClassConstant(ushort constantPoolIndex) =>
            Resolver.ResolveClassType(ClassFile, constantPoolIndex);

        public Type ResolvePrimitiveArrayType(byte atype) =>
            Resolver.ResolvePrimitiveArrayType(atype);

        private LocalBuilder GetExistingLocalBuilder(int index)
        {
            if (index < 0 || index >= LocalBuilders.Length || LocalBuilders[index] is null)
            {
                throw new InvalidOperationException($"CLR local for slot {index} is not initialized.");
            }

            return LocalBuilders[index]!;
        }

        private LocalBuilder EnsureLocalBuilder(int index, JvmValueInfo value)
        {
            if (index < 0 || index >= LocalBuilders.Length)
            {
                throw new InvalidOperationException($"Local slot {index} is out of range.");
            }

            var existing = LocalBuilders[index];
            if (existing is not null)
            {
                if (existing.LocalType != value.Type)
                {
                    throw new NotSupportedException(
                        $"CLR local slot {index} is typed as '{existing.LocalType.FullName}', but attempted to store '{value.Type.FullName}'.");
                }

                return existing;
            }

            var builder = Il.DeclareLocal(value.Type);
            LocalBuilders[index] = builder;

            if (value.IsCategory2 && index + 1 < LocalBuilders.Length)
            {
                LocalBuilders[index + 1] = builder;
            }

            return builder;
        }
    }

    private readonly record struct PendingNewState(Type Type, bool KeepConstructedReference = false);

    private readonly record struct JvmValueInfo(Type Type, bool IsCategory2)
    {
        public static JvmValueInfo ForType(Type type) =>
            new(type, type == typeof(long) || type == typeof(double));
    }
}

public static class JavaRuntimeHelpers
{
    public static object AllocateUninitializedObject(Type type) =>
        RuntimeHelpers.GetUninitializedObject(type);

    public static int LongCompare(long left, long right) =>
        left < right ? -1 : left > right ? 1 : 0;

    public static int FloatCompareLess(float left, float right)
    {
        if (float.IsNaN(left) || float.IsNaN(right))
        {
            return -1;
        }

        return left < right ? -1 : left > right ? 1 : 0;
    }

    public static int FloatCompareGreater(float left, float right)
    {
        if (float.IsNaN(left) || float.IsNaN(right))
        {
            return 1;
        }

        return left < right ? -1 : left > right ? 1 : 0;
    }

    public static int DoubleCompareLess(double left, double right)
    {
        if (double.IsNaN(left) || double.IsNaN(right))
        {
            return -1;
        }

        return left < right ? -1 : left > right ? 1 : 0;
    }

    public static int DoubleCompareGreater(double left, double right)
    {
        if (double.IsNaN(left) || double.IsNaN(right))
        {
            return 1;
        }

        return left < right ? -1 : left > right ? 1 : 0;
    }

    public static object CreateJaggedArray(Type elementType, int[] lengths)
    {
        ArgumentNullException.ThrowIfNull(elementType);
        ArgumentNullException.ThrowIfNull(lengths);

        if (lengths.Length == 0)
        {
            throw new ArgumentException("At least one array dimension is required.", nameof(lengths));
        }

        return CreateJaggedArrayCore(elementType, lengths, 0);
    }

    private static object CreateJaggedArrayCore(Type elementType, int[] lengths, int depth)
    {
        var length = lengths[depth];
        var currentElementType = depth == lengths.Length - 1
            ? elementType
            : BuildJaggedArrayType(elementType, lengths.Length - depth - 1);

        var array = Array.CreateInstance(currentElementType, length);

        if (depth == lengths.Length - 1)
        {
            return array;
        }

        for (var i = 0; i < length; i++)
        {
            array.SetValue(CreateJaggedArrayCore(elementType, lengths, depth + 1), i);
        }

        return array;
    }

    private static Type BuildJaggedArrayType(Type elementType, int remainingDepth)
    {
        var current = elementType;
        for (var i = 0; i < remainingDepth; i++)
        {
            current = current.MakeArrayType();
        }

        return current;
    }

    public static string InvokeDynamicStringConcat(object?[] args, string recipe, object?[] constants)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(recipe);
        ArgumentNullException.ThrowIfNull(constants);

        if (recipe.Length == 0)
        {
            return string.Concat(args.Select(FormatConcatPart));
        }

        var builder = new System.Text.StringBuilder();
        var argIndex = 0;
        var constantIndex = 0;

        foreach (var ch in recipe)
        {
            switch (ch)
            {
                case '\u0001':
                    if (argIndex < args.Length)
                    {
                        builder.Append(FormatConcatPart(args[argIndex++]));
                    }
                    break;
                case '\u0002':
                    if (constantIndex < constants.Length)
                    {
                        builder.Append(FormatConcatPart(constants[constantIndex++]));
                    }
                    break;
                default:
                    builder.Append(ch);
                    break;
            }
        }

        return builder.ToString();
    }

    private static string FormatConcatPart(object? value) => value?.ToString() ?? "null";
}
