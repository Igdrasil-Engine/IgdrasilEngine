using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;

namespace IgdrasilUtilities.Engine.Story;

public class StoryVariant : GameObject
{
    private bool _isSelected;
    [SerializableField] public string Text { get; private set; }
    [SerializableField("Node")] public StoryNode Node { get; private set; }

    [SerializableField]
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            _isSelected = value;
            OnSelectionChanged.Invoke(this);
        }
    }

    [SerializableField] public GameEvent<StoryVariant> OnSelectionChanged { get; } = new();
    
    public StoryVariant(StoryNode node, bool isSelected, string text = "")
    {
        Text = text;
        Node = node;
        _isSelected = isSelected;
    }
}