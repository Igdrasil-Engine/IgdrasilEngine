namespace OmnioFramework.Magic.Instructions.Logic;

public class Xor : Instruction
{
    public override string Opcode => "xor";

    public override void Apply(SpellCaster caster, Spell spell, ref int ptr)
    {
        dynamic a = caster.Pop();
        dynamic b = caster.Pop();
        caster.Push(a ^ b);
    }
}