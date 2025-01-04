using IgdrasilUtilities.Engine.AI;
using IgdrasilUtilities.Engine.AI.Modules;
using LLama.Common;
using LLama.Sampling;

namespace EngineUnitTests;

[TestFixture]
public class ChatTests
{
    
    [SetUp]
    public void Setup() => LLaMA.Initialize(@"D:\Programs\nomic.ai\GPT4All\Meta-Llama-3-8B-Instruct.Q4_0.gguf");

    [Test]
    public async Task TestSerializable()
    {
        var person = new ArtificialPersonLLaMA(new InferenceParams
        {
            MaxTokens = 256,
            AntiPrompts = new [] { "User:" },
            SamplingPipeline = new DefaultSamplingPipeline()
        }, new IModule[]
        {
            new MemoryModule(8)
        });
        await foreach (var s in person.Chat("Say 'Hello world!' and after memorize message 'First memory'."))
            Console.Write(s);
    }
}