namespace DotJava;

public interface IJavaFunction
{
    object? apply(object? value);
}

public interface IJavaSupplier
{
    object? get();
}

public interface IJavaConsumer
{
    void accept(object? value);
}

public interface IJavaPredicate
{
    bool test(object? value);
}

public interface IJavaUnaryOperator
{
    object? apply(object? value);
}

public interface IJavaBiFunction
{
    object? apply(object? left, object? right);
}

public interface IJavaBiConsumer
{
    void accept(object? left, object? right);
}

public interface IJavaBiPredicate
{
    bool test(object? left, object? right);
}

public interface IJavaBinaryOperator
{
    object? apply(object? left, object? right);
}

public enum JavaLambdaAdapterKind
{
    Function = 0,
    Supplier = 1,
    Consumer = 2,
    Predicate = 3,
    UnaryOperator = 4,
    BiFunction = 5,
    BiConsumer = 6,
    BiPredicate = 7,
    BinaryOperator = 8,
}

public enum JavaLambdaBindingKind
{
    Static = 0,
    BoundInstance = 1,
    UnboundInstance = 2,
}

public static class JavaInvokeDynamicRuntime
{
    public static object CreateAdapter(object?[] capturedArgs, string methodKey, int adapterKind, int bindingKind) =>
        (JavaLambdaAdapterKind)adapterKind switch
        {
            JavaLambdaAdapterKind.Function => new JavaFunctionAdapter(methodKey, capturedArgs, (JavaLambdaBindingKind)bindingKind),
            JavaLambdaAdapterKind.Supplier => new JavaSupplierAdapter(methodKey, capturedArgs, (JavaLambdaBindingKind)bindingKind),
            JavaLambdaAdapterKind.Consumer => new JavaConsumerAdapter(methodKey, capturedArgs, (JavaLambdaBindingKind)bindingKind),
            JavaLambdaAdapterKind.Predicate => new JavaPredicateAdapter(methodKey, capturedArgs, (JavaLambdaBindingKind)bindingKind),
            JavaLambdaAdapterKind.UnaryOperator => new JavaUnaryOperatorAdapter(methodKey, capturedArgs, (JavaLambdaBindingKind)bindingKind),
            JavaLambdaAdapterKind.BiFunction => new JavaBiFunctionAdapter(methodKey, capturedArgs, (JavaLambdaBindingKind)bindingKind),
            JavaLambdaAdapterKind.BiConsumer => new JavaBiConsumerAdapter(methodKey, capturedArgs, (JavaLambdaBindingKind)bindingKind),
            JavaLambdaAdapterKind.BiPredicate => new JavaBiPredicateAdapter(methodKey, capturedArgs, (JavaLambdaBindingKind)bindingKind),
            JavaLambdaAdapterKind.BinaryOperator => new JavaBinaryOperatorAdapter(methodKey, capturedArgs, (JavaLambdaBindingKind)bindingKind),
            _ => throw new NotSupportedException($"Unsupported Java lambda adapter kind '{adapterKind}'.")
        };

    private abstract class JavaLambdaAdapterBase(string methodKey, object?[] capturedArgs, JavaLambdaBindingKind bindingKind)
    {
        protected object? InvokeWith(params object?[] invocationArgs)
        {
            return bindingKind switch
            {
                JavaLambdaBindingKind.Static => JavaCompiledMethodDispatcher.Invoke(
                    methodKey,
                    target: null,
                    Concat(capturedArgs, invocationArgs)),
                JavaLambdaBindingKind.BoundInstance => JavaCompiledMethodDispatcher.Invoke(
                    methodKey,
                    GetBoundTarget(methodKey, capturedArgs),
                    Concat(capturedArgs.Length > 1 ? capturedArgs[1..] : [], invocationArgs)),
                JavaLambdaBindingKind.UnboundInstance => JavaCompiledMethodDispatcher.Invoke(
                    methodKey,
                    GetUnboundTarget(methodKey, invocationArgs),
                    invocationArgs.Length > 1 ? invocationArgs[1..] : []),
                _ => throw new NotSupportedException($"Unsupported Java lambda binding kind '{bindingKind}'.")
            };
        }

        private static object? GetBoundTarget(string methodKey, object?[] capturedArgs)
        {
            if (capturedArgs.Length == 0)
            {
                throw new NotSupportedException(
                    $"Invokedynamic target '{methodKey}' requires a bound receiver, but no captured receiver was provided.");
            }

            return capturedArgs[0];
        }

        private static object? GetUnboundTarget(string methodKey, object?[] invocationArgs)
        {
            if (invocationArgs.Length == 0)
            {
                throw new NotSupportedException(
                    $"Invokedynamic target '{methodKey}' requires an invocation receiver argument, but none was provided.");
            }

            return invocationArgs[0];
        }

        private static object?[] Concat(object?[] left, object?[] right)
        {
            if (left.Length == 0)
            {
                return right;
            }

            if (right.Length == 0)
            {
                return left;
            }

            var result = new object?[left.Length + right.Length];
            Array.Copy(left, 0, result, 0, left.Length);
            Array.Copy(right, 0, result, left.Length, right.Length);
            return result;
        }
    }

    private sealed class JavaFunctionAdapter(string methodKey, object?[] capturedArgs, JavaLambdaBindingKind bindingKind)
        : JavaLambdaAdapterBase(methodKey, capturedArgs, bindingKind), IJavaFunction, IJavaUnaryOperator
    {
        public object? apply(object? value) => InvokeWith(value);
    }

    private sealed class JavaSupplierAdapter(string methodKey, object?[] capturedArgs, JavaLambdaBindingKind bindingKind)
        : JavaLambdaAdapterBase(methodKey, capturedArgs, bindingKind), IJavaSupplier
    {
        public object? get() => InvokeWith();
    }

    private sealed class JavaConsumerAdapter(string methodKey, object?[] capturedArgs, JavaLambdaBindingKind bindingKind)
        : JavaLambdaAdapterBase(methodKey, capturedArgs, bindingKind), IJavaConsumer
    {
        public void accept(object? value) => _ = InvokeWith(value);
    }

    private sealed class JavaPredicateAdapter(string methodKey, object?[] capturedArgs, JavaLambdaBindingKind bindingKind)
        : JavaLambdaAdapterBase(methodKey, capturedArgs, bindingKind), IJavaPredicate
    {
        public bool test(object? value) => (bool)(InvokeWith(value) ?? false);
    }

    private sealed class JavaUnaryOperatorAdapter(string methodKey, object?[] capturedArgs, JavaLambdaBindingKind bindingKind)
        : JavaLambdaAdapterBase(methodKey, capturedArgs, bindingKind), IJavaUnaryOperator
    {
        public object? apply(object? value) => InvokeWith(value);
    }

    private sealed class JavaBiFunctionAdapter(string methodKey, object?[] capturedArgs, JavaLambdaBindingKind bindingKind)
        : JavaLambdaAdapterBase(methodKey, capturedArgs, bindingKind), IJavaBiFunction, IJavaBinaryOperator
    {
        public object? apply(object? left, object? right) => InvokeWith(left, right);
    }

    private sealed class JavaBiConsumerAdapter(string methodKey, object?[] capturedArgs, JavaLambdaBindingKind bindingKind)
        : JavaLambdaAdapterBase(methodKey, capturedArgs, bindingKind), IJavaBiConsumer
    {
        public void accept(object? left, object? right) => _ = InvokeWith(left, right);
    }

    private sealed class JavaBiPredicateAdapter(string methodKey, object?[] capturedArgs, JavaLambdaBindingKind bindingKind)
        : JavaLambdaAdapterBase(methodKey, capturedArgs, bindingKind), IJavaBiPredicate
    {
        public bool test(object? left, object? right) => (bool)(InvokeWith(left, right) ?? false);
    }

    private sealed class JavaBinaryOperatorAdapter(string methodKey, object?[] capturedArgs, JavaLambdaBindingKind bindingKind)
        : JavaLambdaAdapterBase(methodKey, capturedArgs, bindingKind), IJavaBinaryOperator, IJavaBiFunction
    {
        public object? apply(object? left, object? right) => InvokeWith(left, right);
    }
}
