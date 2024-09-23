using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine;
using OmnioFramework.Items;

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
    [SerializableField] private readonly Dictionary<string, Item> _equipped = new();
    [SerializableField] private readonly List<string> _equipmentSlots = new();
    
    public int StrengthBonus => (int)(Strength / 2) - 5;
    public int DexterityBonus => (int)(Dexterity / 2) - 5;
    public int ConstitutionBonus => (int)(Constitution / 2) - 5;
    public int IntelligenceBonus => (int)(Intelligence / 2) - 5;
    public int WisdomBonus => (int)(Wisdom / 2) - 5;
    public int CharismaBonus => (int)(Charisma / 2) - 5;
    public IReadOnlyList<ISkill> Skills => _skills;
    public IReadOnlyDictionary<string, Item> Equipped => _equipped;
    public IReadOnlyList<string> EquipmentSlots => _equipmentSlots;
    
    
    public void AddSkill(ISkill skill) => _skills.Add(skill);
    public void AddEquipmentSlot(string slot) => _equipmentSlots.Add(slot);
    public void RemoveEquipmentSlot(string slot)
    {
        _equipmentSlots.Remove(slot);
        Unequip(slot);
    }
    public void Equip(string slot, Item item)
    {
        if (!_equipmentSlots.Contains(slot)) return;
        if (!Inventory.Contains(item)) return;
        Inventory[item] -= 1;
        Unequip(slot);
        _equipped.Add(slot, item);
        item.OnEquipped(this);
    }
    public void Unequip(string slot)
    {
        if (!_equipped.Remove(slot, out var item)) return;
        Inventory[item] += 1;
        item.OnUnequipped(this);
    }
}