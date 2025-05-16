using LLama;
using LLama.Common;
using LLama.Native;

namespace IgdrasilEngine.Engine.AI;

public static class LLaMA
{
    private static InteractiveExecutor executor;

    public static void Initialize(string modelPath)
    {
        var parameters = new ModelParams(modelPath)
        {
            ContextSize = 1024,
            GpuLayerCount = 5,
            AttentionType = LLamaAttentionType.NonCausal
        };
        var model = LLamaWeights.LoadFromFile(parameters);
        var context = model.CreateContext(parameters);
        executor = new InteractiveExecutor(context);
    }
    
    public static ChatSession CreateSession(ChatHistory history) => new(executor, history);
}