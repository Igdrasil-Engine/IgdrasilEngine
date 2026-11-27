using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.Runtime.GPU;
using ComputeProgram = IgdrasilEngine.Engine.Runtime.GPU.Program;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture, Category("OpenCL")]
public class OpenClProgramCacheTests
{
    private const string Source = "__kernel void write_value(__global float* output, float value) { output[get_global_id(0)] = value; }";

    [Test]
    public void BinaryRoundTripProducesExecutableForTheBuiltDevice()
    {
        using var context = ContextOrSkip();
        using var device = new ComputeDevice(context);
        using var original = new ComputeProgram(device, Source);
        var binary = original.GetBinary();
        Assert.That(binary, Is.Not.Empty);
        using var loaded = ComputeProgram.FromBinary(device, binary);
        using var kernel = loaded.CreateKernel("write_value");
        AssertKernelValue(context, device, kernel, 7.25f);
    }

    [Test]
    public void ConcurrentRequestsCompileOnceAndKernelsHaveIndependentArguments()
    {
        using var context = ContextOrSkip();
        using var device = new ComputeDevice(context);
        using var cache = new ProgramCache(device, directory: "");
        var leases = new ProgramLease[8];
        try
        {
            Parallel.For(0, leases.Length, i => leases[i] = cache.Acquire(Source));
            Assert.That(cache.SourceBuildCount, Is.EqualTo(1));
            Assert.That(cache.MemoryHitCount, Is.EqualTo(7));
            Assert.That(leases.Select(l => l.CacheKey).Distinct().Count(), Is.EqualTo(1));
            using var first = leases[0].CreateKernel("write_value");
            using var second = leases[1].CreateKernel("write_value");
            using var queue = new CommandQueue(device);
            using var a = MemoryObject<float>.CreateReadWrite(context, 1);
            using var b = MemoryObject<float>.CreateReadWrite(context, 1);
            first.SetArgs(a, 3.0f);
            second.SetArgs(b, 9.0f);
            first.Run1D(queue, 1, 1);
            second.Run1D(queue, 1, 1);
            var values = new float[1];
            a.Read(queue, 0, values);
            Assert.That(values[0], Is.EqualTo(3));
            b.Read(queue, 0, values);
            Assert.That(values[0], Is.EqualTo(9));
        }
        finally { foreach (var lease in leases) lease?.Dispose(); }
    }

    [Test]
    public void LeasesSurviveEvictionAndCacheDisposal()
    {
        using var context = ContextOrSkip();
        using var device = new ComputeDevice(context);
        using var cache = new ProgramCache(device, "", capacity: 1);
        using var first = cache.Acquire(Source);
        using var second = cache.Acquire(Source + "\n// second recipe");
        Assert.That(cache.CachedProgramCount, Is.EqualTo(1));
        cache.Dispose();
        using var kernel = first.CreateKernel("write_value");
        AssertKernelValue(context, device, kernel, 11);
        Assert.Throws<ObjectDisposedException>((Action)(() => cache.Acquire(Source)));
        second.Dispose();
        Assert.Throws<ObjectDisposedException>((Action)(() => second.CreateKernel("write_value")));
    }

    [Test]
    public void DiskReloadCorruptionAndBuildOptionsAreHandled()
    {
        using var context = ContextOrSkip();
        using var device = new ComputeDevice(context);
        var directory = Path.Combine(Path.GetTempPath(), "IgdrasilProgramCacheTests", Guid.NewGuid().ToString("N"));
        try
        {
            string key;
            using (var cache = new ProgramCache(device, directory))
            using (var lease = cache.Acquire(Source))
            {
                key = lease.CacheKey;
                Assert.That(lease.Origin, Is.EqualTo(ProgramCacheOrigin.Source));
                using var differentOptions = cache.Acquire(Source, new ProgramBuildOptions().DefineSymbol("EXAMPLE", "1"));
                Assert.That(differentOptions.CacheKey, Is.Not.EqualTo(key));
            }
            using (var cache = new ProgramCache(device, directory))
            using (var lease = cache.Acquire(Source))
            {
                Assert.That(lease.Origin, Is.EqualTo(ProgramCacheOrigin.Binary));
                Assert.That(cache.SourceBuildCount, Is.Zero);
                using var kernel = lease.CreateKernel("write_value");
                AssertKernelValue(context, device, kernel, 5);
            }
            File.WriteAllBytes(Path.Combine(directory, key + ".igclbin"), [1, 2, 3]);
            using var repaired = new ProgramCache(device, directory);
            using var rebuilt = repaired.Acquire(Source);
            Assert.That(rebuilt.Origin, Is.EqualTo(ProgramCacheOrigin.Source));
            Assert.That(new FileInfo(Path.Combine(directory, key + ".igclbin")).Length, Is.GreaterThan(40));
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }

    [Test]
    public void UnwritableDiskDoesNotPreventCompilationAndFailedBuildsCanRetry()
    {
        using var context = ContextOrSkip();
        using var device = new ComputeDevice(context);
        var file = Path.GetTempFileName();
        try
        {
            using var cache = new ProgramCache(device, file);
            using var lease = cache.Acquire(Source);
            Assert.That(lease.Origin, Is.EqualTo(ProgramCacheOrigin.Source));
            Assert.Throws<ComputeException>((Action)(() => cache.Acquire("not valid opencl")));
            Assert.Throws<ComputeException>((Action)(() => cache.Acquire("not valid opencl")));
            Assert.That(cache.CachedProgramCount, Is.EqualTo(1));
        }
        finally { File.Delete(file); }
    }

    [Test]
    public void SharedCachesAreIsolatedByContext()
    {
        using var firstContext = ContextOrSkip();
        using var secondContext = ContextOrSkip();
        using var firstDevice = new ComputeDevice(firstContext);
        using var secondDevice = new ComputeDevice(secondContext);
        var first = ProgramCache.ForDevice(firstDevice);
        var second = ProgramCache.ForDevice(secondDevice);
        Assert.That(first, Is.Not.SameAs(second));
        using var a = first.Acquire(Source);
        using var b = second.Acquire(Source);
        firstContext.Dispose();
        Assert.Throws<ObjectDisposedException>((Action)(() => first.Acquire(Source)));
        using var kernel = b.CreateKernel("write_value");
        AssertKernelValue(secondContext, secondDevice, kernel, 13);
    }

    [Test]
    public void SharedCacheCanUseANewWrapperForTheSameNativeDevice()
    {
        using var context = ContextOrSkip();
        using var firstDevice = new ComputeDevice(context);
        var first = ProgramCache.ForDevice(firstDevice);
        using var initial = first.Acquire(Source);
        firstDevice.Dispose();
        using var nextDevice = new ComputeDevice(context);
        var next = ProgramCache.ForDevice(nextDevice);
        Assert.That(next, Is.SameAs(first));
        using var retained = next.Acquire(Source);
        Assert.That(retained.Origin, Is.EqualTo(ProgramCacheOrigin.Memory));
        using var kernel = retained.CreateKernel("write_value");
        AssertKernelValue(context, nextDevice, kernel, 17);
    }

    private static void AssertKernelValue(ComputeContext context, ComputeDevice device, Kernel kernel, float expected)
    {
        using var queue = new CommandQueue(device);
        using var output = MemoryObject<float>.CreateReadWrite(context, 3);
        kernel.SetArgs(output, expected);
        kernel.Run1D(queue, 3, 1);
        var result = new float[3];
        output.Read(queue, 0, result);
        Assert.That(result, Is.All.EqualTo(expected));
    }

    private static ComputeContext ContextOrSkip()
    {
        try { return new ComputeContext(); }
        catch (Exception ex) { Assert.Ignore($"OpenCL unavailable: {ex.Message}"); throw; }
    }
}
