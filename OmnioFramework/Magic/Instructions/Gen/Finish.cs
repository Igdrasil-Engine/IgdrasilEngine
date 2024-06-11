using IgdrasilEngine.Engine.ECS;

namespace OmnioFramework.Magic.Instructions.Gen;

public class Finish : Instruction
{
    public override string Opcode => "fin";
    public override void Apply(SpellCaster caster, Spell spell, ref int ptr)
    {
        if (caster.Pop() is not Entity entity)
            throw new Exception("Instance not exists"); 

        caster.Collection.Entities.Add(entity);
    }
}