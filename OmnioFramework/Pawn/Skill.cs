using IgdrasilEngine.Engine.Localization;

namespace OmnioFramework.Pawn;

public interface Skill
{
    public LocalizedString Name { get; }
    public LocalizedString Description { get; }

    public void Use(Pawn pawn);
}