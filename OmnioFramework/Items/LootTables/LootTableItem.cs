using IgdrasilEngine.Editor.Attributes;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace OmnioFramework.Items.LootTables;

public class LootTableItem : ILootTableItem
{
    [SerializableField] public Item Item { get; private set; }
    [SerializableField("Probabilities")] private readonly NumberProbability[] _probabilities;

    public LootTableItem(Item item, params NumberProbability[] probabilities)
    {
        Item = item;
        var sum = probabilities.Sum(count => count.Probability);
        _probabilities = probabilities.Select(probability => 
            new NumberProbability(probability.Number, probability.Probability / sum)).ToArray();
    }

    public (Item, uint)? Generate(Random random)
    {
        var r = random.NextNormalizedFloat();
        var i = 0;
        while (r > _probabilities[i].Probability)
        {
            r -= _probabilities[i].Probability;
            i++;
        }

        if (_probabilities[i].Number == 0) return null;
        return (Item, _probabilities[i].Number);
    }
    
    public struct NumberProbability
    {
        [SerializableField] public uint Number { get; private set; }
        [SerializableField] public float Probability { get; internal set; }

        public NumberProbability(uint number, float probability)
        {
            Number = number;
            Probability = probability;
        }
    }
}