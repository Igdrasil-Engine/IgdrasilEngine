namespace OmnioFramework.Magic.Instructions.System;

public class Set : Instruction
{
    public override string Opcode => "set";

    public override void Apply(SpellCaster caster, Spell spell, ref int ptr)
    {
        caster.Push(spell.Code[ptr] switch
        {
            0 => spell.Code[ptr + 1],
            1 => Convert.ToSingle(spell.Code[ptr + 1]),
            _ => throw new ArgumentOutOfRangeException()
        });
        ptr += 2;
    }
}