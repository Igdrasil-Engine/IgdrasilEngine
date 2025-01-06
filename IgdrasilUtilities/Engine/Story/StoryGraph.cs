using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;

namespace IgdrasilUtilities.Engine.Story;

public class StoryGraph : GameObject
{
    private StoryNode _current;
    
    [SerializableField("Start")] private readonly StoryNode _root;
    [SerializableField] public GameEvent<StoryNode> OnStart { get; private set; } = new();
    [SerializableField] public GameEvent<StoryNode> OnEnd { get; private set; } = new();
    private StoryGraph(StoryNode root)
    {
        _root = root;
        _current = _root;
    }
    
    public void StartDialog()
    {
        _current = _root;
        OnStart.Invoke(_current);
    }
    public string Text => _current.Text;
    public bool IsEnd => _current.VariantCount == 0;
    public bool IsDeadEnd => _current.ActiveVariantCount == 0;
    public bool IsFork => _current.ActiveVariantCount > 1;
    public string[] Variants => _current.Variants;
    public bool Next(int variant = 0)
    {
        if (variant < 0) return false;
        if (variant >= _current.VariantCount) return false;
        _current = _current.SelectVariant(variant);
        if (IsEnd) OnEnd.Invoke(_current);
        return true;
    }
}