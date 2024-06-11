namespace OmnioFramework.Magic;

public class Spell
{
    public string Name { get; }
    public string Description { get; }
    public int[] Code { get; }

    public Spell(string name, string description, int[] code)
    {
        Name = name;
        Description = description;
        Code = code;
    }
}