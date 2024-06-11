namespace OmnioFramework.Magic.Instructions.Logic;

public class Not : Instruction
{
    public override string Opcode => "not";

    public override void Apply(SpellCaster caster, Spell spell, ref int ptr)
    {
        dynamic a = caster.Pop();
        caster.Push(~a);
    }
}