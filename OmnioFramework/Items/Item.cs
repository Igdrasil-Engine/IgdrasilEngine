using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Localization;
using OmnioFramework.Pawns;

namespace OmnioFramework.Items;

public class Item : GameObject
{
    [SerializableField] public LocalizedString Name { get; private set; }
    [SerializableField] public LocalizedString Description { get; private set; }
    [SerializableField] public float Mass { get; private set; }
    [SerializableField] public string TextureName { get; private set; }

    public Item(LocalizedString name, LocalizedString description, float mass, string textureName)
    {
        Name = name;
        Description = description;
        Mass = mass;
        TextureName = textureName;
    }

    public virtual void OnEquipped(Pawn pawn) { }

    public virtual void OnUnequipped(Pawn pawn) { }
}