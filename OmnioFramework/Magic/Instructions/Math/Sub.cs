namespace OmnioFramework.Magic.Instructions.Math;

public class Sub : Instruction
{
    public override string Opcode => "sub";

    public override void Apply(SpellCaster caster, Spell spell, ref int ptr)
    {
        dynamic a = caster.Pop();
        dynamic b = caster.Pop();
        caster.Push(a - b);
    }
}