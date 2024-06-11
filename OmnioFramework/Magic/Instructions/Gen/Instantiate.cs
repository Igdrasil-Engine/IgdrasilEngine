using IgdrasilEngine.Engine.ECS;

namespace OmnioFramework.Magic.Instructions.Gen;

public class Instantiate : Instruction
{
    public override string Opcode => "inst";
    public override void Apply(SpellCaster caster, Spell spell, ref int ptr)
    {
        var entity = new Entity();
        caster.Collection.Entities.Add(entity);
        caster.Push(entity);
    }
}