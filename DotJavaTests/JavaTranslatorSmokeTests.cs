using System.Runtime.CompilerServices;
using System.IO.Compression;
using System.Diagnostics;
using System.Reflection;
using DotJava;

namespace DotJavaTests;

public class JavaTranslatorSmokeTests
{
    private static readonly string JavaCodeRoot = Path.Combine(TestContext.CurrentContext.TestDirectory, "JavaCode");

    [Test]
    public void Parse_AllClassFiles_InJavaCode()
    {
        var classFiles = Directory.GetFiles(JavaCodeRoot, "*.class", SearchOption.AllDirectories);

        Assert.That(classFiles, Is.Not.Empty, "Expected bundled Java test classes to be copied next to the test output.");

        foreach (var classFilePath in classFiles)
        {
            Assert.DoesNotThrow(() =>
            {
                var bytes = File.ReadAllBytes(classFilePath);
                _ = JavaClassFile.Parse(bytes);
            }, $"Failed to parse '{classFilePath}'.");
        }
    }

    [Test]
    public void Parse_ConditionValues_ReadsBootstrapMethods()
    {
        var classFile = LoadClassFile(
            "ru",
            "alexander1248",
            "inventory_reimagined",
            "conditions",
            "ConditionValues.class");

        Assert.That(classFile.BootstrapMethods.Count, Is.GreaterThan(0));
        Assert.That(FindMethod(classFile, "add", "(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;"), Is.Not.Null);
    }

    [Test]
    public void Translate_ConditionException_StringConstructor_InvokesBaseConstructor()
    {
        var classFile = LoadClassFile(
            "ru",
            "alexander1248",
            "inventory_reimagined",
            "conditions",
            "ConditionException.class");

        var method = FindMethod(classFile, "<init>", "(Ljava/lang/String;)V");
        var translator = new JavaTranslator();
        var resolver = new ReflectionJavaRuntimeResolver();
        resolver.RegisterType(
            "ru/alexander1248/inventory_reimagined/conditions/ConditionException",
            typeof(ConditionExceptionHost));

        var dynamicMethod = translator.TranslateMethod(classFile, method, resolver);
        var ctor = (Action<ConditionExceptionHost, string>)dynamicMethod.CreateDelegate(typeof(Action<ConditionExceptionHost, string>));

        var instance = (ConditionExceptionHost)RuntimeHelpers.GetUninitializedObject(typeof(ConditionExceptionHost));
        ctor(instance, "boom");

        Assert.That(instance.Message, Is.EqualTo("boom"));
    }

    [Test]
    public void Translate_ConditionExpression_EvaluateBoolean_UsesInterfaceAndStaticCalls()
    {
        var classFile = LoadClassFile(
            "ru",
            "alexander1248",
            "inventory_reimagined",
            "conditions",
            "ConditionExpression.class");

        var method = FindMethod(classFile, "evaluateBoolean", "(Ljava/util/Map;)Z");
        var translator = new JavaTranslator();
        var resolver = new ReflectionJavaRuntimeResolver();

        resolver.RegisterType(
            "ru/alexander1248/inventory_reimagined/conditions/ConditionExpression",
            typeof(IConditionExpressionHost));
        resolver.RegisterType(
            "ru/alexander1248/inventory_reimagined/conditions/ConditionValues",
            typeof(ConditionValuesHost));
        resolver.RegisterType(
            "java/util/Map",
            typeof(IDictionary<string, object?>));

        var dynamicMethod = translator.TranslateMethod(classFile, method, resolver);
        var evaluateBoolean =
            (Func<IConditionExpressionHost, IDictionary<string, object?>, bool>)dynamicMethod.CreateDelegate(
                typeof(Func<IConditionExpressionHost, IDictionary<string, object?>, bool>));

        var truthyExpression = new DelegateConditionExpression(_ => 1d);
        var falsyExpression = new DelegateConditionExpression(_ => null);
        var values = new Dictionary<string, object?>();

        Assert.That(evaluateBoolean(truthyExpression, values), Is.True);
        Assert.That(evaluateBoolean(falsyExpression, values), Is.False);
    }

    [Test]
    public void Open_JarArchive_ReadsClassesAndResources()
    {
        var jarPath = CreateJarFromJavaCode();

        using var stream = File.OpenRead(jarPath);
        var jarArchive = JavaJarArchive.Open(stream, jarPath);

        Assert.That(jarArchive.Classes.Count, Is.GreaterThan(0));
        Assert.That(jarArchive.Resources.ContainsKey("META-INF/MANIFEST.MF"), Is.True);
        Assert.That(jarArchive.Classes.ContainsKey("ru/alexander1248/inventory_reimagined/conditions/ConditionException"), Is.True);
    }

    [Test]
    public void BuildAssembly_FromJar_ProducesClrTypes()
    {
        var jarPath = CreateJarFromJavaCode();
        var jarArchive = JavaJarArchive.Open(jarPath);
        var builder = new JavaJarAssemblyBuilder();

        var result = builder.BuildAssembly(jarArchive, "DotJavaJarSmoke");

        Assert.That(result.Types.ContainsKey("ru/alexander1248/inventory_reimagined/conditions/ConditionException"), Is.True);
        Assert.That(result.Types.ContainsKey("ru/alexander1248/inventory_reimagined/conditions/ConditionExpression"), Is.True);
        Assert.That(result.Types["ru/alexander1248/inventory_reimagined/conditions/ConditionExpression"].IsInterface, Is.True);
        Assert.That(result.Assembly.GetType("ru.alexander1248.inventory_reimagined.conditions.ConditionException"), Is.Not.Null);
    }

    [Test]
    public void BuildAssembly_FromSimpleJar_InvokesTranslatedMethodBodies()
    {
        var jarPath = CreateSimpleFixtureJar();
        var jarArchive = JavaJarArchive.Open(jarPath);
        var builder = new JavaJarAssemblyBuilder();

        var result = builder.BuildAssembly(jarArchive, $"DotJavaSimpleJar{Guid.NewGuid():N}");
        var type = result.Assembly.GetType("smoke.SimpleMath");

        Assert.That(type, Is.Not.Null);
        Assert.That(result.CompiledMethods, Has.Some.Contains("smoke/SimpleMath::add(II)I"));
        Assert.That(result.FailedMethods, Is.Empty);

        var addMethod = type!.GetMethod("add", [typeof(int), typeof(int)]);
        var maxMethod = type.GetMethod("max", [typeof(int), typeof(int)]);
        var instance = Activator.CreateInstance(type);

        Assert.That(addMethod!.Invoke(null, [2, 5]), Is.EqualTo(7));
        Assert.That(maxMethod!.Invoke(instance, [9, 4]), Is.EqualTo(9));
        Assert.That(maxMethod.Invoke(instance, [3, 11]), Is.EqualTo(11));
    }

    [Test]
    public void BuildAssembly_FromJar_InvokesConstructorsAndStaticInitializer()
    {
        var jarPath = CreateStatefulFixtureJar();
        var jarArchive = JavaJarArchive.Open(jarPath);
        var builder = new JavaJarAssemblyBuilder();

        var result = builder.BuildAssembly(jarArchive, $"DotJavaStatefulJar{Guid.NewGuid():N}");
        var type = result.Assembly.GetType("smoke.StatefulBox");

        Assert.That(type, Is.Not.Null);
        Assert.That(result.CompiledMethods, Has.Some.Contains("smoke/StatefulBox::<init>(I)V"));
        Assert.That(result.CompiledMethods, Has.Some.Contains("smoke/StatefulBox::<clinit>()V"));
        Assert.That(result.FailedMethods, Is.Empty);

        var getSeedMethod = type!.GetMethod("getSeed", BindingFlags.Public | BindingFlags.Static);
        Assert.That(getSeedMethod!.Invoke(null, []), Is.EqualTo(77));

        var instance = Activator.CreateInstance(type, [42]);
        var getValueMethod = type.GetMethod("getValue", BindingFlags.Public | BindingFlags.Instance);
        Assert.That(getValueMethod!.Invoke(instance, []), Is.EqualTo(42));
    }

    [Test]
    public void BuildAssembly_FromJar_InvokesSimpleLambdaMetafactoryFunction()
    {
        var jarPath = CreateLambdaFixtureJar();
        var jarArchive = JavaJarArchive.Open(jarPath);
        var builder = new JavaJarAssemblyBuilder();

        var result = builder.BuildAssembly(jarArchive, $"DotJavaLambdaJar{Guid.NewGuid():N}");
        var type = result.Assembly.GetType("smoke.LambdaBox");

        Assert.That(type, Is.Not.Null);
        Assert.That(result.CompiledMethods, Has.Some.Contains("smoke/LambdaBox::constant()Ljava/util/function/Function;"));
        Assert.That(result.CompiledMethods, Has.Some.Contains("smoke/LambdaBox::lambda$constant$0(Ljava/lang/String;)Ljava/lang/String;"));
        Assert.That(result.FailedMethods, Is.Empty);

        var constantMethod = type!.GetMethod("constant", BindingFlags.Public | BindingFlags.Static);
        var function = constantMethod!.Invoke(null, []);

        Assert.That(function, Is.InstanceOf<IJavaFunction>());
        Assert.That(((IJavaFunction)function!).apply("hello"), Is.EqualTo("ok"));
    }

    [Test]
    public void BuildAssembly_FromJar_InvokesBoundAndUnboundLambdaReferences()
    {
        var jarPath = CreateAdvancedLambdaFixtureJar();
        var jarArchive = JavaJarArchive.Open(jarPath);
        var builder = new JavaJarAssemblyBuilder();

        var result = builder.BuildAssembly(jarArchive, $"DotJavaAdvancedLambdaJar{Guid.NewGuid():N}");
        var type = result.Assembly.GetType("smoke.AdvancedLambdaBox");

        Assert.That(type, Is.Not.Null);
        Assert.That(result.FailedMethods, Is.Empty);

        var boundTrimMethod = type!.GetMethod("boundTrim", BindingFlags.Public | BindingFlags.Static);
        var emptyCheckMethod = type.GetMethod("emptyCheck", BindingFlags.Public | BindingFlags.Static);
        var suffixAppenderMethod = type.GetMethod("suffixAppender", BindingFlags.Public | BindingFlags.Static);
        var mutableTextType = type.Assembly.GetType("smoke.AdvancedLambdaBox$MutableText")
            ?? type.Assembly.GetType("smoke.AdvancedLambdaBox+MutableText");

        var supplier = boundTrimMethod!.Invoke(null, ["  hi  "]);
        var predicate = emptyCheckMethod!.Invoke(null, []);
        var consumer = suffixAppenderMethod!.Invoke(null, ["!"]);

        Assert.That(supplier, Is.InstanceOf<IJavaSupplier>());
        Assert.That(((IJavaSupplier)supplier!).get(), Is.EqualTo("hi"));

        Assert.That(predicate, Is.InstanceOf<IJavaPredicate>());
        Assert.That(mutableTextType, Is.Not.Null);
        var emptyMutableText = Activator.CreateInstance(mutableTextType!, [string.Empty]);
        var nonEmptyMutableText = Activator.CreateInstance(mutableTextType, ["abc"]);
        Assert.That(((IJavaPredicate)predicate!).test(emptyMutableText), Is.True);
        Assert.That(((IJavaPredicate)predicate).test(nonEmptyMutableText), Is.False);

        Assert.That(consumer, Is.InstanceOf<IJavaConsumer>());
        var mutableText = Activator.CreateInstance(mutableTextType!, ["go"]);
        ((IJavaConsumer)consumer!).accept(mutableText);
        var getValueMethod = mutableTextType!.GetMethod("getValue", BindingFlags.Public | BindingFlags.Instance);
        Assert.That(getValueMethod!.Invoke(mutableText, []), Is.EqualTo("go!"));
    }

    [Test]
    public void BuildAssembly_FromJar_InvokesBiFunctionAndFriends()
    {
        var jarPath = CreateBiLambdaFixtureJar();
        var jarArchive = JavaJarArchive.Open(jarPath);
        var builder = new JavaJarAssemblyBuilder();

        var result = builder.BuildAssembly(jarArchive, $"DotJavaBiLambdaJar{Guid.NewGuid():N}");
        var type = result.Assembly.GetType("smoke.BiLambdaBox");

        Assert.That(type, Is.Not.Null);
        Assert.That(result.FailedMethods, Is.Empty);

        var joinerMethod = type!.GetMethod("joiner", BindingFlags.Public | BindingFlags.Static);
        var appenderMethod = type.GetMethod("appender", BindingFlags.Public | BindingFlags.Static);
        var equalsValueMethod = type.GetMethod("equalsValue", BindingFlags.Public | BindingFlags.Static);
        var delimitedMethod = type.GetMethod("delimited", BindingFlags.Public | BindingFlags.Static);
        var mutableTextType = type.Assembly.GetType("smoke.BiLambdaBox$MutableText")
            ?? type.Assembly.GetType("smoke.BiLambdaBox+MutableText");

        var joiner = joinerMethod!.Invoke(null, []);
        var appender = appenderMethod!.Invoke(null, []);
        var equalsValue = equalsValueMethod!.Invoke(null, []);
        var delimited = delimitedMethod!.Invoke(null, [":"]);

        Assert.That(joiner, Is.InstanceOf<IJavaBiFunction>());
        Assert.That(mutableTextType, Is.Not.Null);
        var joinTarget = Activator.CreateInstance(mutableTextType!, ["ab"]);
        Assert.That(((IJavaBiFunction)joiner!).apply(joinTarget, "cd"), Is.EqualTo("abcd"));

        Assert.That(appender, Is.InstanceOf<IJavaBiConsumer>());
        var mutableText = Activator.CreateInstance(mutableTextType!, ["go"]);
        ((IJavaBiConsumer)appender!).accept(mutableText, "!");
        var getValueMethod = mutableTextType!.GetMethod("getValue", BindingFlags.Public | BindingFlags.Instance);
        Assert.That(getValueMethod!.Invoke(mutableText, []), Is.EqualTo("go!"));

        Assert.That(equalsValue, Is.InstanceOf<IJavaBiPredicate>());
        var equalsTarget = Activator.CreateInstance(mutableTextType, ["Hello"]);
        Assert.That(((IJavaBiPredicate)equalsValue!).test(equalsTarget, "Hello"), Is.True);
        Assert.That(((IJavaBiPredicate)equalsValue).test(equalsTarget, "world"), Is.False);

        Assert.That(delimited, Is.InstanceOf<IJavaBinaryOperator>());
        Assert.That(((IJavaBinaryOperator)delimited!).apply("left", "right"), Is.EqualTo("left:right"));
    }

    [Test]
    public void BuildAssembly_FromJar_InvokesUnaryOperatorAndAltMetafactoryCase()
    {
        var jarPath = CreateUnaryAltMetaFixtureJar();
        var jarArchive = JavaJarArchive.Open(jarPath);
        var builder = new JavaJarAssemblyBuilder();

        var result = builder.BuildAssembly(jarArchive, $"DotJavaUnaryAltJar{Guid.NewGuid():N}");
        var type = result.Assembly.GetType("smoke.UnaryAltBox");

        Assert.That(type, Is.Not.Null);
        Assert.That(result.FailedMethods, Is.Empty);

        var trimMethod = type!.GetMethod("trimOperator", BindingFlags.Public | BindingFlags.Static);
        var serializableMethod = type.GetMethod("serializableSuffix", BindingFlags.Public | BindingFlags.Static);

        var trimOperator = trimMethod!.Invoke(null, []);
        var serializableOperator = serializableMethod!.Invoke(null, []);

        Assert.That(trimOperator, Is.InstanceOf<IJavaUnaryOperator>());
        Assert.That(((IJavaUnaryOperator)trimOperator!).apply("  wow  "), Is.EqualTo("wow"));

        Assert.That(serializableOperator, Is.InstanceOf<IJavaUnaryOperator>());
        Assert.That(((IJavaUnaryOperator)serializableOperator!).apply("go"), Is.EqualTo("go!"));
        Assert.That(result.CompiledMethods, Has.Some.Contains("smoke/UnaryAltBox::serializableSuffix()Ljava/util/function/UnaryOperator;"));
    }

    private static JavaClassFile LoadClassFile(params string[] relativePathSegments)
    {
        var path = Path.Combine([JavaCodeRoot, .. relativePathSegments]);
        return JavaClassFile.Parse(File.ReadAllBytes(path));
    }

    private static JavaMethodDefinition FindMethod(JavaClassFile classFile, string name, string descriptor)
    {
        var method = classFile.Methods.FirstOrDefault(candidate =>
            candidate.Name == name && candidate.Descriptor == descriptor);

        Assert.That(method, Is.Not.Null, $"Method '{name}{descriptor}' was not found.");
        return method!;
    }

    private static string CreateJarFromJavaCode()
    {
        var jarPath = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"dotjava-smoke-{Guid.NewGuid():N}.jar");
        ZipFile.CreateFromDirectory(JavaCodeRoot, jarPath);
        return jarPath;
    }

    private static string CreateSimpleFixtureJar()
    {
        var fixtureRoot = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"dotjava-java-fixture-{Guid.NewGuid():N}");
        var sourceRoot = Path.Combine(fixtureRoot, "src");
        var classesRoot = Path.Combine(fixtureRoot, "classes");
        Directory.CreateDirectory(Path.Combine(sourceRoot, "smoke"));
        Directory.CreateDirectory(classesRoot);

        var sourcePath = Path.Combine(sourceRoot, "smoke", "SimpleMath.java");
        File.WriteAllText(
            sourcePath,
            """
            package smoke;

            public class SimpleMath {
                public static int add(int left, int right) {
                    return left + right;
                }

                public int max(int left, int right) {
                    return left >= right ? left : right;
                }
            }
            """);

        CompileJavaSource(classesRoot, sourcePath);

        var jarPath = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"dotjava-simple-{Guid.NewGuid():N}.jar");
        ZipFile.CreateFromDirectory(classesRoot, jarPath);
        return jarPath;
    }

    private static string CreateStatefulFixtureJar()
    {
        var fixtureRoot = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"dotjava-java-stateful-{Guid.NewGuid():N}");
        var sourceRoot = Path.Combine(fixtureRoot, "src");
        var classesRoot = Path.Combine(fixtureRoot, "classes");
        Directory.CreateDirectory(Path.Combine(sourceRoot, "smoke"));
        Directory.CreateDirectory(classesRoot);

        var sourcePath = Path.Combine(sourceRoot, "smoke", "StatefulBox.java");
        File.WriteAllText(
            sourcePath,
            """
            package smoke;

            public class StatefulBox {
                private static int seed;
                private final int value;

                static {
                    seed = 77;
                }

                public StatefulBox(int value) {
                    this.value = value;
                }

                public int getValue() {
                    return this.value;
                }

                public static int getSeed() {
                    return seed;
                }
            }
            """);

        CompileJavaSource(classesRoot, sourcePath);

        var jarPath = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"dotjava-stateful-{Guid.NewGuid():N}.jar");
        ZipFile.CreateFromDirectory(classesRoot, jarPath);
        return jarPath;
    }

    private static string CreateLambdaFixtureJar()
    {
        var fixtureRoot = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"dotjava-java-lambda-{Guid.NewGuid():N}");
        var sourceRoot = Path.Combine(fixtureRoot, "src");
        var classesRoot = Path.Combine(fixtureRoot, "classes");
        Directory.CreateDirectory(Path.Combine(sourceRoot, "smoke"));
        Directory.CreateDirectory(classesRoot);

        var sourcePath = Path.Combine(sourceRoot, "smoke", "LambdaBox.java");
        File.WriteAllText(
            sourcePath,
            """
            package smoke;

            import java.util.function.Function;

            public class LambdaBox {
                public static Function<String, String> constant() {
                    return value -> "ok";
                }
            }
            """);

        CompileJavaSource(classesRoot, sourcePath);

        var jarPath = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"dotjava-lambda-{Guid.NewGuid():N}.jar");
        ZipFile.CreateFromDirectory(classesRoot, jarPath);
        return jarPath;
    }

    private static string CreateAdvancedLambdaFixtureJar()
    {
        var fixtureRoot = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"dotjava-java-advanced-lambda-{Guid.NewGuid():N}");
        var sourceRoot = Path.Combine(fixtureRoot, "src");
        var classesRoot = Path.Combine(fixtureRoot, "classes");
        Directory.CreateDirectory(Path.Combine(sourceRoot, "smoke"));
        Directory.CreateDirectory(classesRoot);

        var sourcePath = Path.Combine(sourceRoot, "smoke", "AdvancedLambdaBox.java");
        File.WriteAllText(
            sourcePath,
            """
            package smoke;

            import java.util.function.Consumer;
            import java.util.function.Predicate;
            import java.util.function.Supplier;

            public class AdvancedLambdaBox {
                public static Supplier<String> boundTrim(String value) {
                    return value::trim;
                }

                public static Predicate<MutableText> emptyCheck() {
                    return MutableText::isEmpty;
                }

                public static Consumer<MutableText> suffixAppender(String suffix) {
                    return text -> text.append(suffix);
                }

                public static class MutableText {
                    private String value;

                    public MutableText(String value) {
                        this.value = value;
                    }

                    public void append(String suffix) {
                        this.value = this.value + suffix;
                    }

                    public String getValue() {
                        return this.value;
                    }

                    public boolean isEmpty() {
                        return this.value.length() == 0;
                    }
                }
            }
            """);

        CompileJavaSource(classesRoot, sourcePath);

        var jarPath = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"dotjava-advanced-lambda-{Guid.NewGuid():N}.jar");
        ZipFile.CreateFromDirectory(classesRoot, jarPath);
        return jarPath;
    }

    private static string CreateBiLambdaFixtureJar()
    {
        var fixtureRoot = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"dotjava-java-bi-lambda-{Guid.NewGuid():N}");
        var sourceRoot = Path.Combine(fixtureRoot, "src");
        var classesRoot = Path.Combine(fixtureRoot, "classes");
        Directory.CreateDirectory(Path.Combine(sourceRoot, "smoke"));
        Directory.CreateDirectory(classesRoot);

        var sourcePath = Path.Combine(sourceRoot, "smoke", "BiLambdaBox.java");
        File.WriteAllText(
            sourcePath,
            """
            package smoke;

            import java.util.function.BiConsumer;
            import java.util.function.BiFunction;
            import java.util.function.BiPredicate;
            import java.util.function.BinaryOperator;

            public class BiLambdaBox {
                public static BiFunction<MutableText, String, String> joiner() {
                    return MutableText::combine;
                }

                public static BiConsumer<MutableText, String> appender() {
                    return MutableText::append;
                }

                public static BiPredicate<MutableText, String> equalsValue() {
                    return MutableText::sameValue;
                }

                public static BinaryOperator<String> delimited(String delimiter) {
                    return (left, right) -> left + delimiter + right;
                }

                public static class MutableText {
                    private String value;

                    public MutableText(String value) {
                        this.value = value;
                    }

                    public void append(String suffix) {
                        this.value = this.value + suffix;
                    }

                    public String combine(String suffix) {
                        return this.value + suffix;
                    }

                    public boolean sameValue(String other) {
                        return this.value.equals(other);
                    }

                    public String getValue() {
                        return this.value;
                    }
                }
            }
            """);

        CompileJavaSource(classesRoot, sourcePath);

        var jarPath = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"dotjava-bi-lambda-{Guid.NewGuid():N}.jar");
        ZipFile.CreateFromDirectory(classesRoot, jarPath);
        return jarPath;
    }

    private static string CreateUnaryAltMetaFixtureJar()
    {
        var fixtureRoot = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"dotjava-java-unary-alt-{Guid.NewGuid():N}");
        var sourceRoot = Path.Combine(fixtureRoot, "src");
        var classesRoot = Path.Combine(fixtureRoot, "classes");
        Directory.CreateDirectory(Path.Combine(sourceRoot, "smoke"));
        Directory.CreateDirectory(classesRoot);

        var sourcePath = Path.Combine(sourceRoot, "smoke", "UnaryAltBox.java");
        File.WriteAllText(
            sourcePath,
            """
            package smoke;

            import java.io.Serializable;
            import java.util.function.UnaryOperator;

            public class UnaryAltBox {
                public static UnaryOperator<String> trimOperator() {
                    return String::trim;
                }

                public static UnaryOperator<String> serializableSuffix() {
                    return (UnaryOperator<String> & Serializable)(value -> value + "!");
                }
            }
            """);

        CompileJavaSource(classesRoot, sourcePath);

        var jarPath = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"dotjava-unary-alt-{Guid.NewGuid():N}.jar");
        ZipFile.CreateFromDirectory(classesRoot, jarPath);
        return jarPath;
    }

    private static void CompileJavaSource(string classesRoot, string sourcePath)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = ResolveJavacPath(),
            Arguments = $"-d \"{classesRoot}\" \"{sourcePath}\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        using var process = Process.Start(startInfo);
        Assert.That(process, Is.Not.Null, "Failed to start javac.");
        process!.WaitForExit();

        var standardError = process.StandardError.ReadToEnd();
        var standardOutput = process.StandardOutput.ReadToEnd();
        Assert.That(
            process.ExitCode,
            Is.EqualTo(0),
            $"javac failed with exit code {process.ExitCode}.{Environment.NewLine}{standardOutput}{Environment.NewLine}{standardError}");
    }

    private static string ResolveJavacPath()
    {
        var javaHome = Environment.GetEnvironmentVariable("JAVA_HOME");
        if (!string.IsNullOrWhiteSpace(javaHome))
        {
            var candidate = Path.Combine(javaHome, "bin", "javac.exe");
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        var defaultCandidate = @"C:\Program Files\Java\jdk-17.0.2\bin\javac.exe";
        if (File.Exists(defaultCandidate))
        {
            return defaultCandidate;
        }

        return "javac";
    }

    private sealed class ConditionExceptionHost : Exception
    {
    }

    private interface IConditionExpressionHost
    {
        object? evaluate(IDictionary<string, object?> values);
    }

    private sealed class DelegateConditionExpression(Func<IDictionary<string, object?>, object?> impl) : IConditionExpressionHost
    {
        public object? evaluate(IDictionary<string, object?> values) => impl(values);
    }

    private static class ConditionValuesHost
    {
        public static bool asBoolean(object? value) =>
            value switch
            {
                bool boolValue => boolValue,
                sbyte number => number != 0,
                byte number => number != 0,
                short number => number != 0,
                ushort number => number != 0,
                int number => number != 0,
                uint number => number != 0,
                long number => number != 0,
                ulong number => number != 0,
                float number => number != 0,
                double number => number != 0,
                decimal number => number != 0,
                string text => !string.IsNullOrEmpty(text),
                null => false,
                _ => true
            };
    }
}
