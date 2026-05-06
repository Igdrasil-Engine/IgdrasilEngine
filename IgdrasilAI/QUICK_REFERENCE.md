# GPU-Accelerated HuberLoss - Quick Reference

## Quick Start

```csharp
// 1. Initialize backend
var backend = new TorchSharpBackend();
await backend.InitializeAsync();

// 2. Create loss function
var loss = new HuberLoss(
    delta: 1.0f,
    reduction: LossReduction.Mean,
    gpuOps: backend as IGpuMathOps
);

// 3. Compute loss
float lossValue = await loss.ComputeLossAsync(predictions, targets);

// 4. Get gradients
var gradients = await loss.ComputeGradientAsync(predictions, targets);
```

## Common Parameters

### Delta Values

```csharp
// Sensitive to outliers (mostly quadratic)
var loss = new HuberLoss(delta: 0.5f, gpuOps: gpuOps);

// Balanced (recommended default)
var loss = new HuberLoss(delta: 1.0f, gpuOps: gpuOps);

// Robust to outliers (mostly linear)
var loss = new HuberLoss(delta: 5.0f, gpuOps: gpuOps);
```

### Reduction Modes

```csharp
// Average loss across batch
var loss = new HuberLoss(reduction: LossReduction.Mean, gpuOps: gpuOps);

// Sum loss across batch
var loss = new HuberLoss(reduction: LossReduction.Sum, gpuOps: gpuOps);
```

## Integration with Optimizers

### With AdamW (Recommended)

```csharp
var optimizer = new AdamWOptimizer(
    learningRate: 0.001f,
    weightDecay: 0.01f,
    gpuOps: backend as IGpuMathOps
);

float loss = await huberLoss.ComputeLossAsync(pred, target);
var grad = await huberLoss.ComputeGradientAsync(pred, target);
await optimizer.ApplyGradientsAsync(weights, grad);
```

### With SGD

```csharp
var optimizer = new SgdOptimizer(
    learningRate: 0.01f,
    momentum: 0.9f,
    gpuOps: backend as IGpuMathOps
);

float loss = await huberLoss.ComputeLossAsync(pred, target);
var grad = await huberLoss.ComputeGradientAsync(pred, target);
await optimizer.ApplyGradientsAsync(weights, grad);
```

## Training Loop Template

```csharp
var backend = new TorchSharpBackend();
await backend.InitializeAsync();

var loss = new HuberLoss(delta: 1.0f, gpuOps: backend as IGpuMathOps);
var optimizer = new AdamWOptimizer(learningRate: 0.001f, gpuOps: backend as IGpuMathOps);

for (int epoch = 0; epoch < 10; epoch++)
{
    float epochLoss = 0f;
    int batchCount = 0;

    foreach (var (predictions, targets) in trainingData)
    {
        // Forward pass (GPU)
        float batchLoss = await loss.ComputeLossAsync(predictions, targets);
        
        // Backward pass (GPU)
        var gradients = await loss.ComputeGradientAsync(predictions, targets);
        
        // Update weights (GPU)
        await optimizer.ApplyGradientsAsync(weights, gradients);
        
        epochLoss += batchLoss;
        batchCount++;
    }
    
    Console.WriteLine($"Epoch {epoch}: Loss = {epochLoss / batchCount:F6}");
}
```

## Troubleshooting

| Issue | Cause | Solution |
|-------|-------|----------|
| Loss = NaN | Delta too small or data has NaN | Increase delta, normalize data |
| GPU out of memory | Batch size too large | Reduce batch size |
| Loss not decreasing | Bad learning rate or delta | Experiment with LR, try delta=1.0 |
| CPU fallback slow | Too small batches | Use GPU only for batch_size > 100 |

## Performance Tips

1. **Use GPU for large batches** (> 1000 elements)
   ```csharp
   if (batchSize > 1000)
       gpuOps = backend as IGpuMathOps;
   else
       gpuOps = null;  // Use CPU for small batches
   ```

2. **Set delta based on data range**
   ```csharp
   float stdDev = CalculateStdDev(errors);
   float delta = stdDev * 1.5f;  // Start with 1.5σ
   ```

3. **Use Mean reduction for per-sample loss**
   ```csharp
   var loss = new HuberLoss(reduction: LossReduction.Mean);
   // Per-sample loss = total_loss / num_samples
   ```

## Testing Correctness

```csharp
// Verify GPU matches CPU
var cpuLoss = new HuberLoss(delta: 1.0f, gpuOps: null);
var gpuLoss = new HuberLoss(delta: 1.0f, gpuOps: backend as IGpuMathOps);

float cpuResult = await cpuLoss.ComputeLossAsync(pred, target);
float gpuResult = await gpuLoss.ComputeLossAsync(pred, target);

bool matches = Math.Abs(cpuResult - gpuResult) < 0.001f;
Console.WriteLine($"GPU/CPU Match: {matches}");
```

## Device Management

```csharp
// Check available devices
var backend = new TorchSharpBackend();
await backend.InitializeAsync();

foreach (var device in backend.AvailableDevices)
{
    Console.WriteLine($"Device: {device.DeviceName}");
    Console.WriteLine($"Type: {device.DeviceType}");
    Console.WriteLine($"Memory: {device.TotalMemoryMB} MB");
}

// Switch device
backend.ActiveDevice = backend.AvailableDevices[0];
```

## Mathematical Reference

### Loss Computation

For each element:
- If |diff| ≤ δ: loss = 0.5 * diff²
- If |diff| > δ: loss = δ * (|diff| - 0.5*δ)

### Gradient Computation

For each element:
- If |diff| ≤ δ: grad = -diff
- If |diff| > δ: grad = -δ * sign(diff)

### Reduction

```
final_loss = Σ(element_loss) / num_elements  (Mean)
final_loss = Σ(element_loss)                  (Sum)
```

## Documentation Files

- **GPU_ACCELERATED_HUBERLOSS.md** - Full documentation
- **IMPLEMENTATION_SUMMARY.md** - Project summary
- **HuberLossExamples.cs** - Usage examples
- **HuberLossGpuTest.cs** - Test suite

## Related Classes

- `HuberLoss` - Loss function implementation
- `TorchSharpBackend` - GPU operations
- `IGpuMathOps` - GPU interface
- `AdamWOptimizer` - Recommended optimizer
- `SgdOptimizer` - Alternative optimizer

## Key Files

```
IgdrasilAI/
├── Neural/Core/Losses/HuberLoss.cs
├── Neural/Backends/TorchSharpBackend.cs
├── Examples/HuberLossExamples.cs
├── Tests/HuberLossGpuTest.cs
├── GPU_ACCELERATED_HUBERLOSS.md
└── IMPLEMENTATION_SUMMARY.md
```

## Support

For issues or questions:
1. Check troubleshooting section above
2. Review GPU_ACCELERATED_HUBERLOSS.md
3. Run verification tests in HuberLossGpuTest.cs
4. Check console output for GPU device info
