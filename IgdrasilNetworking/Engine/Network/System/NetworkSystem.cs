
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.Network.MessageConverters;

namespace IgdrasilEngine.Engine.Network.System;

public class NetworkSystem : ECS.System
{
    private readonly IMessageConverter<Component> _converter = new AssetBundleConverter<Component>(new AssetBundleBinarySerializer());

    public override void OnStartScene() => Network.OnDataReceived += OnReceive;

    public override void OnStart(Entity entity)
    {
        if (Network.IsServer) return;
        foreach (var component in entity.GetComponents())
            component.OnChange.Add(OnChange);
    }

    public override void OnEnd(Entity entity)
    {
        if (Network.IsServer) return;
        foreach (var component in entity.GetComponents())
            component.OnChange.Add(OnChange);
    }
    public override void OnEndScene() => Network.OnDataReceived -= OnReceive;


    private void OnReceive(string address, byte[] data, Action<byte[]> send)
    {
        var component = _converter.Decode(data);
        // TODO: Changes applying
        
        if (Network.IsServer) Network.Send(data);
    }

    private void OnChange(Component component) => Network.Send(_converter.Encode(component));
}