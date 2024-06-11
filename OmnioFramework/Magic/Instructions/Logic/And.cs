namespace OmnioFramework.Magic.Instructions.Logic;

public class And : Instruction
{
    public override string Opcode => "and";

    public override void Apply(SpellCaster caster, Spell spell, ref int ptr)
    {
        dynamic a = caster.Pop();
        dynamic b = caster.Pop();
        caster.Push(a & b);
    }
}