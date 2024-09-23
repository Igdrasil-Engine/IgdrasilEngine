using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Localization;

namespace OmnioFramework.Pawns;

public interface ISkill
{
    [SerializableField] public LocalizedString Name { get; }
    [SerializableField] public LocalizedString Description { get; }

    public void Apply(Pawn pawn);
    public void Cancel(Pawn pawn);
}