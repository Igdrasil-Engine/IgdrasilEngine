namespace OmnioFramework.Magic;

public abstract class Instruction
{
    public abstract string Opcode { get; }
    public abstract void Apply(SpellCaster caster, Spell spell, ref int ptr);
}