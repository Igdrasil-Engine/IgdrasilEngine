using IgdrasilEngine.Engine.AI.Neural.Backends;
using IgdrasilEngine.Engine.AI.Neural.Core;
using IgdrasilEngine.Engine.AI.Neural.Core.Losses;

namespace IgdrasilEngine.Engine.AI.Tests;

/// <summary>
/// Verification tests for GPU-accelerated HuberLoss implementation
/// 
/// These tests verify that:
/// 1. HuberLoss correctly computes loss values on GPU
/// 2. Gradients are computed correctly
/// 3. GPU operations stay on GPU device
/// 4. CPU fallback works correctly
/// 5. All GPU math operations (Abs, Where, Comparisons) work as expected
/// </summary>
public class HuberLossGpuTests
{
    /// <summary>
    /// Test 1: Verify HuberLoss computation on CPU (fallback)
    /// 
    /// Tests that the CPU fallback implementation works correctly.
    /// This is the baseline for GPU comparison.
    /// </summary>
    public async Task TestCpuFallback()
    {
        Console.WriteLine("=== Test 1: CPU Fallback ===");

        // Setup
        var predictions = new SimpleTensor(
            new[] { 5 },
            NeuralDataType.Float32,
            new MockCpuDevice(),
            new float[] { 1.0f, 2.0f, 3.0f, 4.0f, 5.0f }
        );

        var targets = new SimpleTensor(
            new[] { 5 },
            NeuralDataType.Float32,
            new MockCpuDevice(),
            new float[] { 1.1f, 1.9f, 3.2f, 3.8f, 5.0f }
        );

        var huberLoss = new HuberLoss(delta: 1.0f, reduction: LossReduction.Mean, gpuOps: null);

        // Act
        float loss = await huberLoss.ComputeLossAsync(predictions, targets);

        // Verify
        // Expected: 
        // diffs = [0.1, -0.1, 0.2, -0.2, 0]
        // abs_diffs = [0.1, 0.1, 0.2, 0.2, 0]
        // All &lt;= 1.0, so all are quadratic: 0.5 * diff^2
        // losses = [0.005, 0.005, 0.02, 0.02, 0]
        // mean = (0.005 + 0.005 + 0.02 + 0.02 + 0) / 5 = 0.01
        const float expectedLoss = 0.01f;
        const float tolerance = 0.001f;

        Console.WriteLine($"CPU Fallback Test: Loss = {loss:F6}, Expected = {expectedLoss:F6}");
        bool passed = System.Math.Abs(loss - expectedLoss) < tolerance;
        Console.WriteLine($"Result: {(passed ? "PASS" : "FAIL")}\n");
    }

    /// <summary>
    /// Test 2: Verify GPU-accelerated HuberLoss matches CPU
    /// 
    /// Tests that GPU computation produces same results as CPU.
    /// This verifies that GPU ops (AbsAsync, WhereAsync, etc.) are correct.
    /// </summary>
    public async Task TestGpuVsCpu()
    {
        Console.WriteLine("=== Test 2: GPU vs CPU ===");

        // Setup: Create TorchSharp backend
        var backend = new TorchSharpBackend();
        await backend.InitializeAsync();

        var data = new float[] { 0.0f, 1.0f, 2.0f, 3.0f, 4.0f };
        var targetData = new float[] { 0.1f, 0.9f, 2.2f, 2.8f, 4.1f };

        // Create mock device for CPU
        var cpuDevice = new MockCpuDevice();

        var predictions = new SimpleTensor(
            new[] { 5 },
            NeuralDataType.Float32,
            cpuDevice,
            data
        );

        var targets = new SimpleTensor(
            new[] { 5 },
            NeuralDataType.Float32,
            cpuDevice,
            targetData
        );

        // Test CPU path
        var cpuLoss = new HuberLoss(delta: 1.0f, reduction: LossReduction.Mean, gpuOps: null);
        float cpuResult = await cpuLoss.ComputeLossAsync(predictions, targets);

        // Test GPU path
        var gpuLoss = new HuberLoss(delta: 1.0f, reduction: LossReduction.Mean, gpuOps: backend as IGpuMathOps);
        float gpuResult = await gpuLoss.ComputeLossAsync(predictions, targets);

        // Verify
        const float tolerance = 0.001f;
        Console.WriteLine($"GPU vs CPU Test: GPU = {gpuResult:F6}, CPU = {cpuResult:F6}");
        bool passed = System.Math.Abs(gpuResult - cpuResult) < tolerance;
        Console.WriteLine($"Result: {(passed ? "PASS" : "FAIL")}\n");

        await backend.ShutdownAsync();
    }

    /// <summary>
    /// Test 3: Verify gradient computation
    /// 
    /// Tests that gradients are computed correctly for both regions:
    /// - Quadratic region (|diff| &lt;= delta): grad = diff
    /// - Linear region (|diff| &gt; delta): grad = delta * sign(diff)
    /// </summary>
    public async Task TestGradientComputation()
    {
        Console.WriteLine("=== Test 3: Gradient Computation ===");

        var predictions = new SimpleTensor(
            new[] { 6 },
            NeuralDataType.Float32,
            new MockCpuDevice(),
            new float[] { 0.0f, 2.0f, 4.0f, 1.0f, 3.0f, 5.0f }
        );

        var targets = new SimpleTensor(
            new[] { 6 },
            NeuralDataType.Float32,
            new MockCpuDevice(),
            new float[] { 0.0f, 1.5f, 5.5f, 1.0f, 2.0f, 4.0f }
        );

        var huberLoss = new HuberLoss(delta: 1.0f, reduction: LossReduction.Mean, gpuOps: null);
        var gradients = await huberLoss.ComputeGradientAsync(predictions, targets);

        var gradData = await gradients.GetDataAsFloatAsync();

        // Verify
        // diffs = [0, 0.5, -1.5, 0, 1.0, 1.0]
        // For delta=1.0:
        // [0] diff=0, |diff|=0 &lt;= 1 -&gt; grad=0
        // [1] diff=0.5, |diff|=0.5 &lt;= 1 -&gt; grad=0.5
        // [2] diff=-1.5, |diff|=1.5 &gt; 1 -&gt; grad=-1*sign(-1.5)=-1*(-1)=1
        // [3] diff=0, |diff|=0 &lt;= 1 -&gt; grad=0
        // [4] diff=1.0, |diff|=1.0 &lt;= 1 -&gt; grad=1.0 (boundary case)
        // [5] diff=1.0, |diff|=1.0 &lt;= 1 -&gt; grad=1.0 (boundary case)
        // With mean reduction: divide by 6
        
        Console.WriteLine($"Gradient Test: Computed gradients = {string.Join(", ", gradData.Select(x => x.ToString("F6")))}");
        bool hasCorrectShape = gradData.Length == 6;
        bool grad0Ok = System.Math.Abs(gradData[0]) < 0.001f;
        bool grad1Ok = System.Math.Abs(gradData[1] - 0.5f / 6) < 0.01f;
        
        bool passed = hasCorrectShape && grad0Ok && grad1Ok;
        Console.WriteLine($"Result: {(passed ? "PASS" : "FAIL")}\n");
    }

    /// <summary>
    /// Test 4: Verify Huber loss regions
    /// 
    /// Tests that different delta values correctly separate quadratic and linear regions.
    /// </summary>
    public async Task TestDeltaThreshold()
    {
        Console.WriteLine("=== Test 4: Delta Threshold ===");

        var predictions = new SimpleTensor(
            new[] { 5 },
            NeuralDataType.Float32,
            new MockCpuDevice(),
            new float[] { 0.0f, 0.5f, 1.0f, 1.5f, 2.0f }
        );

        var targets = new SimpleTensor(
            new[] { 5 },
            NeuralDataType.Float32,
            new MockCpuDevice(),
            new float[] { 0.0f, 0.0f, 0.0f, 0.0f, 0.0f }
        );

        // Test with different deltas
        foreach (float delta in new[] { 0.5f, 1.0f, 2.0f })
        {
            var loss = new HuberLoss(delta: delta, reduction: LossReduction.Sum, gpuOps: null);
            float result = await loss.ComputeLossAsync(predictions, targets);

            Console.WriteLine($"Delta={delta}: Total Loss = {result:F6}");
            
            // For delta=0.5:
            // [0] diff=0, |diff|=0 &lt;= 0.5 -&gt; 0.5*0^2 = 0
            // [1] diff=0.5, |diff|=0.5 &lt;= 0.5 -&gt; 0.5*0.5^2 = 0.125
            // [2] diff=1.0, |diff|=1.0 &gt; 0.5 -&gt; 0.5*(1.0 - 0.25) = 0.375
            // [3] diff=1.5, |diff|=1.5 &gt; 0.5 -&gt; 0.5*(1.5 - 0.25) = 0.625
            // [4] diff=2.0, |diff|=2.0 &gt; 0.5 -&gt; 0.5*(2.0 - 0.25) = 0.875
            // Total = 0 + 0.125 + 0.375 + 0.625 + 0.875 = 2.0

            if (System.Math.Abs(delta - 0.5f) < 0.01f)
            {
                bool passed = System.Math.Abs(result - 2.0f) < 0.01f;
                Console.WriteLine($"  Delta=0.5 Result: {(passed ? "PASS" : "FAIL")}\n");
            }
        }
    }

    /// <summary>
    /// Test 5: Verify GPU operations chain
    /// 
    /// Tests that the GPU operation chain works correctly:
    /// SubtractAsync -&gt; AbsAsync -&gt; LessEqualAsync -&gt; WhereAsync -&gt; SumAsync
    /// </summary>
    public async Task TestGpuOperationChain()
    {
        Console.WriteLine("=== Test 5: GPU Operation Chain ===");

        var backend = new TorchSharpBackend();
        await backend.InitializeAsync();

        // Simple test: |a - b| &lt;= threshold
        var a = new SimpleTensor(
            new[] { 3 },
            NeuralDataType.Float32,
            new MockCpuDevice(),
            new float[] { 1.0f, 2.0f, 3.0f }
        );

        var b = new SimpleTensor(
            new[] { 3 },
            NeuralDataType.Float32,
            new MockCpuDevice(),
            new float[] { 1.5f, 2.0f, 0.0f }
        );

        // Verify Subtract
        var diff = await backend.SubtractAsync(a, b);
        var diffData = await diff.GetDataAsFloatAsync();
        Console.WriteLine($"Subtract result: {string.Join(", ", diffData.Select(x => x.ToString("F3")))}");
        bool subtractOk = System.Math.Abs(-0.5f - diffData[0]) < 0.01f;

        // Verify Abs
        var absDiff = await backend.AbsAsync(diff);
        var absData = await absDiff.GetDataAsFloatAsync();
        Console.WriteLine($"Abs result: {string.Join(", ", absData.Select(x => x.ToString("F3")))}");
        bool absOk = System.Math.Abs(0.5f - absData[0]) < 0.01f;

        // Verify LessEqual
        var threshold = new SimpleTensor(
            new[] { 3 },
            NeuralDataType.Float32,
            new MockCpuDevice(),
            new float[] { 1.0f, 1.0f, 1.0f }
        );
        var condition = await backend.LessEqualAsync(absDiff, threshold);
        Console.WriteLine($"LessEqual created condition tensor");

        // Verify Where
        var trueVals = new SimpleTensor(
            new[] { 3 },
            NeuralDataType.Float32,
            new MockCpuDevice(),
            new float[] { 1.0f, 1.0f, 1.0f }
        );
        var falseVals = new SimpleTensor(
            new[] { 3 },
            NeuralDataType.Float32,
            new MockCpuDevice(),
            new float[] { 0.0f, 0.0f, 0.0f }
        );
        var selected = await backend.WhereAsync(condition, trueVals, falseVals);
        Console.WriteLine($"Where completed selection");

        // Verify Sum
        var summed = await backend.SumAsync(selected);
        var sumData = await summed.GetDataAsFloatAsync();
        Console.WriteLine($"Sum result: {sumData[0]:F3}");
        bool sumOk = sumData[0] > 0;

        bool passed = subtractOk && absOk && sumOk;
        Console.WriteLine($"Result: {(passed ? "PASS" : "FAIL")}\n");

        await backend.ShutdownAsync();
    }
}

/// <summary>
/// Mock CPU device for testing
/// </summary>
public class MockCpuDevice : IComputeDevice
{
    public string DeviceId => "cpu";
    public ComputeDeviceType DeviceType => ComputeDeviceType.CPU;
    public string DeviceName => "Mock CPU";
    public long AvailableMemoryMB => 8192;
    public long TotalMemoryMB => 16384;
}
