

using IgdrasilEngine.Engine.SceneManagement;

namespace OmnioFramework.Magic;

public class SpellCaster
{
    private static readonly List<Instruction> Instructions = new();

    public static void AddInstruction(Instruction instruction)
    {
        Instructions.Add(instruction);
    }

    public readonly Collection Collection;
    private readonly Stack<object> _stack = new();

    public SpellCaster(Collection collection)
    {
        Collection = collection;
    }

    public string? Cast(Spell spell)
    {
        try
        {
            var ptr = 0;
            while (ptr < spell.Code.Length)
            {
                var index = spell.Code[ptr];
                if (index < 0 || index >= Instructions.Count) return null;
                ptr++;
                Instructions[index].Apply(this, spell, ref ptr);
            }
        }
        catch (Exception e)
        {
            return e.Message;
        }
        return null;
    }

    
    public void Push(object obj)
    {
        _stack.Push(obj);
    }
    public object Pop()
    {
        return _stack.Pop();
    }
    public bool TryPop(out object? result)
    {
        return _stack.TryPop(out result);
    }
    public object Peek()
    {
        return _stack.Peek();
    }
    public bool TryPeek(out object? result)
    {
        return _stack.TryPeek(out result);
    }
}