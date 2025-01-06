using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;

namespace IgdrasilUtilities.Engine.Story;

public class StoryNode : GameObject
{
    [SerializableField] public string Text { get; }
    [SerializableField] private readonly StoryVariant[] _variants;
    [SerializableField] public GameEvent<int, StoryNode> OnSelect { get; private set; } = new();
    [SerializableField] public GameEvent OnVariantsChanged { get; private set; } = new();
    
    private StoryVariant[] _selectedVariants;
    public StoryNode(string text, StoryVariant[] variants)
    {
        Text = text;
        _variants = variants;
        VariantsChanged();
        foreach (var variant in _variants)
            variant.OnSelectionChanged.Add(VariantsChanged);
    }

    public string[] Variants => _selectedVariants.Select(variant => variant.Text).ToArray();
    public int ActiveVariantCount => _selectedVariants.Length;
    public int VariantCount => _variants.Length;
    public StoryNode SelectVariant(int variant)
    {
        var node = _selectedVariants[variant].Node;
        OnSelect.Invoke(variant, node);
        return node;
    }

    public void VariantsChanged()
    {
        _selectedVariants = _variants.Where(variant => variant.IsSelected).ToArray();
        OnVariantsChanged.Invoke();
    }
}