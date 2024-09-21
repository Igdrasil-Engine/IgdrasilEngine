using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine;

namespace OmnioFramework.Pawns;

public class Pawn : GameObject
{
    [SerializableField] public uint Strength { get; set; } = 10;
    [SerializableField] public uint Dexterity { get; set; } = 10;
    [SerializableField] public uint Constitution { get; set; } = 10;
    [SerializableField] public uint Intelligence { get; set; } = 10;
    [SerializableField] public uint Wisdom { get; set; } = 10;
    [SerializableField] public uint Charisma { get; set; } = 10;
    [SerializableField] public Inventory Inventory { get; private set;  } = new();
    [SerializableField] private readonly List<ISkill> _skills = new();
    
    public int StrengthBonus => (int)(Strength / 2) - 5;
    public int DexterityBonus => (int)(Dexterity / 2) - 5;
    public int ConstitutionBonus => (int)(Constitution / 2) - 5;
    public int IntelligenceBonus => (int)(Intelligence / 2) - 5;
    public int WisdomBonus => (int)(Wisdom / 2) - 5;
    public int CharismaBonus => (int)(Charisma / 2) - 5;
    public IReadOnlyList<ISkill> Skills => _skills;


    
    public void AddSkill(ISkill skill)
    {
        _skills.Add(skill);
    }
}