namespace IgdrasilEngine.Engine.IO.Containing;

public class EngineRequest : ISerialiable
{
    public readonly string Instruction;
    public readonly string StringArg;
    public readonly object ObjectArg;

    public EngineRequest(string instruction, string stringArg, object objectArg)
    {
        Instruction = instruction;
        ObjectArg = objectArg;
        StringArg = stringArg;
    }


    public Content Serialize(Container container)
    {
        var content = new Content(GetType(), Guid.NewGuid())
        {
            Data =
            {
                ["Instruction"] = Instruction,
                ["StringArg"] = StringArg
            },
            Links =
            {
                ["ObjectArg"] = container.AddContent(ObjectArg)
            }
        };
        return content;
    }

    public object Deserialize(Content data, Container container)
    {
        if (!data.Data.TryGetValue("Instruction", out var instruction))
            throw new IOException("Instruction value not exists!");
        if (!data.Data.TryGetValue("StringArg", out var arg))
            throw new IOException("String argument value not exists!");
        
        if (!data.Links.TryGetValue("ObjectArg", out var guid) || !guid.HasValue)
            throw new IOException("Object argument value not exists!");
        
        return new EngineRequest(
            instruction,
            arg,
            container.GetObjectByGUID(guid.Value)
        );
    }
}