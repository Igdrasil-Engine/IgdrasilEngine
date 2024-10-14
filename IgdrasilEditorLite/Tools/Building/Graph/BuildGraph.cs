using System.Collections;
using System.IO;
using System.Reflection;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Editor.IO.Serializables;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEditorLite.Tools.Building.Graph;

public class BuildGraph
{
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    private readonly Dictionary<Guid, BuildNode> _nodes = [];
    private readonly List<Connection> _connections = [];
    
    public void Add(BuildNode node) => _nodes.Add(node.Id, node);
    public void Remove(BuildNode node)
    {
        _nodes.Remove(node.Id);
        _connections.RemoveAll(connection => connection.FromId == node.Id || connection.ToId == node.Id);
    }
    public void Remove(Guid id)
    {
        _nodes.Remove(id);
        _connections.RemoveAll(connection => connection.FromId == id || connection.ToId == id);
    }

    public IEnumerable<BuildNode> GetNodes() => _nodes.Values;
    
    public void Connect(BuildNode fromNode, int fromPort, BuildNode toNode, int toPort) => 
        _connections.Add(new Connection(fromNode.Id, fromPort, toNode.Id, toPort));
    public void Connect(Guid fromNode, int fromPort, Guid toNode, int toPort) => 
        _connections.Add(new Connection(fromNode, fromPort, toNode, toPort));
    public void Disconnect(Connection connection) => _connections.Remove(connection);
    public void Disconnect(Predicate<Connection> predicate) => _connections.RemoveAll(predicate);
    public IEnumerable<Connection> GetConnections() => _connections;

    public void Execute()
    {
        var connections = _connections.ToList();
        var inputs = new HashSet<Guid>();
        var nodes = _nodes.Keys.ToHashSet();
        while (nodes.Count > 0)
        {
            inputs.Clear();
            foreach (var node in nodes) inputs.Add(node);
            foreach (var connection in connections)
                inputs.Remove(connection.ToId);


            foreach (var input in inputs)
            {
                var node = _nodes[input];
                if (node.CanExecute)
                {
                    node.Execute();
                    node.IsCompleted = true;
                }
                nodes.Remove(input);
            }

            foreach (var connection in connections.ToList())
            {
                var fromNode = _nodes[connection.FromId];
                if (!inputs.Contains(connection.FromId)) continue;
                connections.Remove(connection);
                    
                var fromType = fromNode.GetType();
                var fromFields = fromType.GetFields(Flags)
                    .Where(field => field.GetCustomAttribute<PortAttribute>()?.Type == PortType.Output).ToList();
                var fromProperties = fromType.GetProperties(Flags)
                    .Where(field => field.GetCustomAttribute<PortAttribute>()?.Type == PortType.Output).ToList();

                var value = connection.FromPort < fromFields.Count 
                    ? fromFields[connection.FromPort].GetValue(fromNode) 
                    : fromProperties[connection.FromPort - fromFields.Count].GetValue(fromNode);
                    

                var toNode = _nodes[connection.ToId];
                var toType = toNode.GetType();
                var toFields = toType.GetFields(Flags)
                    .Where(field => field.GetCustomAttribute<PortAttribute>()?.Type == PortType.Input).ToList();
                var toProperties = toType.GetProperties(Flags)
                    .Where(field => field.GetCustomAttribute<PortAttribute>()?.Type == PortType.Input).ToList();
                    
                if (connection.ToPort < toFields.Count) 
                    toFields[connection.ToPort].SetValue(toNode, value); 
                else
                    toProperties[connection.ToPort - toFields.Count].SetValue(toNode, value); 
            }
        }
    }
}