using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;
using IgdrasilEditorLite.Helpers;
using IgdrasilEditorLite.Tools.Building;
using IgdrasilEditorLite.Tools.Building.Graph;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEditorLite.Tools.Building.Graph.Nodes.Input;
using IgdrasilEditorLite.Tools.Utils;
using IgdrasilEngine.Engine.IO;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.ResourceTree;
using Livet;
using Livet.Commands;
using NAudio.CoreAudioApi;
using NodeGraph.NET6.Controls;
using NodeGraph.NET6.Operation;
using MenuItem = Wpf.Ui.Controls.MenuItem;

namespace IgdrasilEditorLite.ViewModels.Pages
{
    public class BuildGraphViewModel : ViewModel
    {
        public double Scale
        {
            get => _Scale;
            set => RaisePropertyChangedIfSet(ref _Scale, value);
        }
        double _Scale = 1.0f;

        public ViewModelCommand RenameCommand => _RenameCommand.Get(Rename);
        ViewModelCommandHandler _RenameCommand = new();
        public ViewModelCommand AddGroupNodeCommand => _AddGroupNodeCommand.Get(AddGroupNode);
        ViewModelCommandHandler _AddGroupNodeCommand = new();

        public ViewModelCommand RemoveNodesCommand => _RemoveNodesCommand.Get(RemoveNodes);
        ViewModelCommandHandler _RemoveNodesCommand = new();

        public ListenerCommand<PreviewConnectLinkOperationEventArgs> PreviewConnectLinkCommand => _PreviewConnectLinkCommand.Get(PreviewConnect);
        ViewModelCommandHandler<PreviewConnectLinkOperationEventArgs> _PreviewConnectLinkCommand = new();

        public ListenerCommand<ConnectedLinkOperationEventArgs> ConnectedLinkCommand => _ConnectedLinkCommand.Get(Connected);
        ViewModelCommandHandler<ConnectedLinkOperationEventArgs> _ConnectedLinkCommand = new();

        public ListenerCommand<DisconnectedLinkOperationEventArgs> DisconnectedLinkCommand => _DisconnectedLinkCommand.Get(Disconnected);
        ViewModelCommandHandler<DisconnectedLinkOperationEventArgs> _DisconnectedLinkCommand = new();

        public ListenerCommand<IList> SelectionChangedCommand => _SelectionChangedCommand.Get(SelectionChanged);
        ViewModelCommandHandler<IList> _SelectionChangedCommand = new();
        
        public IEnumerable<DefaultNodeViewModel> NodeViewModels => _NodeViewModels;
        ObservableCollection<DefaultNodeViewModel> _NodeViewModels = new();

        public IEnumerable<NodeLinkViewModel> NodeLinkViewModels => _NodeLinkViewModels;
        ObservableCollection<NodeLinkViewModel> _NodeLinkViewModels = new();

        public IEnumerable<GroupNodeViewModel> GroupNodeViewModels => _GroupNodeViewModels;
        ObservableCollection<GroupNodeViewModel> _GroupNodeViewModels = new();
        public GroupIntersectType SelectedGroupIntersectType
        {
            get => _SelectedGroupIntersectType;
            set => RaisePropertyChangedIfSet(ref _SelectedGroupIntersectType, value);
        }
        GroupIntersectType _SelectedGroupIntersectType;

        public RangeSelectionMode SelectedRangeSelectionMode
        {
            get => _SelectedRangeSelectionMode;
            set => RaisePropertyChangedIfSet(ref _SelectedRangeSelectionMode, value);
        }
        RangeSelectionMode _SelectedRangeSelectionMode = RangeSelectionMode.Contain;

        public bool IsLockedAllNodeLinks
        {
            get => _IsLockedAllNodeLinks;
            set => UpdateIsLockedAllNodeLinksProperty(value);
        }
        bool _IsLockedAllNodeLinks;

        public bool IsEnableAllNodeConnectors
        {
            get => _IsEnableAllNodeConnectors;
            set => UpdateIsEnableAllNodeConnectorsProperty(value);
        }
        bool _IsEnableAllNodeConnectors = true;

        public bool AllowToOverrideConnection
        {
            get => _AllowToOverrideConnection;
            set => RaisePropertyChangedIfSet(ref _AllowToOverrideConnection, value);
        }
        bool _AllowToOverrideConnection = true;

        public bool ClipToBounds
        {
            get => _ClipToBounds;
            set => RaisePropertyChangedIfSet(ref _ClipToBounds, value);
        }
        bool _ClipToBounds = true;


        public IEnumerable AddNodeMenu { get; }

        public BuildGraphViewModel()
        {
            var tree = new ResourceTree<Type>(null);
            foreach (var type in Assembly.GetExecutingAssembly().GetTypes().Where(t =>
                         typeof(BuildNode).IsAssignableFrom(t) 
                         && t is { IsAbstract: false, IsInterface: false }))
            {
                var attribute = type.GetCustomAttribute<NodeAttribute>();
                if (attribute == null) continue;
                tree[Path.Join(attribute.Path, attribute.Name ?? type.Name.SplitCamelCase())] = type;
            }
            AddNodeMenu = BuildTree(tree);
            Reload();
        }

        public bool RenameVisibility { get; set; }
        private void Rename()
        {
            
        }


        public void Reload()
        {
            var graph = ProjectManager.Graph;
            if (graph == null) return;
            ClearNodes();
            
            foreach (var node in graph.GetNodes())
                _NodeViewModels.Add(new BuildActionNodeViewModel(node));
            foreach (var connection in graph.GetConnections())
            { 
                var outputNode = NodeViewModels.First(arg => arg.Guid == connection.FromId);
                var inputNode = NodeViewModels.First(arg => arg.Guid == connection.ToId);
                var nodeLink = new NodeLinkViewModel
                {
                    OutputConnectorNodeGuid = connection.FromId,
                    OutputConnectorGuid = outputNode.Outputs.ElementAt(connection.FromPort).Guid,
                    InputConnectorNodeGuid = connection.ToId,
                    InputConnectorGuid = inputNode.Inputs.ElementAt(connection.ToPort).Guid,
                    IsLocked = IsLockedAllNodeLinks,
                };
                _NodeLinkViewModels.Add(nodeLink);
            }
        }

        public void Save()
        {
            foreach (var model in NodeViewModels)
                if (model is BuildActionNodeViewModel node)
                    node.Save();
        }
        
        public IEnumerable<MenuItem> BuildTree(IReadOnlyResourceTree<Type> tree)
        {
            var items = new List<MenuItem>();
            foreach (var branchName in tree.Branches)
            {
                var branch = tree.GetBranch(branchName);
                var item = new MenuItem
                {
                    Header = branchName,
                    ItemsSource = BuildTree(branch)
                };
                if (branch.Value != null)
                    item.Click += (_, _) =>
                    {
                        object? obj;
                        try {
                            obj = Activator.CreateInstance(branch.Value, true) 
                                   ?? throw new ArgumentNullException();
                        }catch (MissingMethodException) {
                            obj = RuntimeHelpers.GetUninitializedObject(branch.Value);
                        }
                        var node = (BuildNode) obj;
                        ProjectManager.Graph?.Add(node);
                        _NodeViewModels.Add(new BuildActionNodeViewModel(node));
                    };
                items.Add(item);
            }

            return items;
        }

        void AddGroupNode()
        {
            _GroupNodeViewModels.Add(new GroupNodeViewModel() { Name = "NewGroupNode" });
        }

        void RemoveNodes()
        {
            var removeNodes = _NodeViewModels.Where(arg => arg.IsSelected).ToArray();
            foreach (var removeNode in removeNodes)
            {
                ProjectManager.Graph?.Remove(removeNode.Guid);
                _NodeViewModels.Remove(removeNode);

                var removeNodeLink = NodeLinkViewModels.FirstOrDefault(arg => arg.InputConnectorNodeGuid == removeNode.Guid || arg.OutputConnectorNodeGuid == removeNode.Guid);
                _NodeLinkViewModels.Remove(removeNodeLink);
            }
            
            var removeGroups = _GroupNodeViewModels.Where(arg => arg.IsSelected).ToArray();
            foreach (var removeNode in removeGroups)
                _GroupNodeViewModels.Remove(removeNode);
        }

        void ClearNodes()
        {
            _NodeLinkViewModels.Clear();
            _NodeViewModels.Clear();
        }

        void ClearNodeLinks()
        {
            _NodeLinkViewModels.Clear();
        }

        void MoveGroupNode()
        {
            _GroupNodeViewModels[0].InterlockPosition = new Point(0, 0);
        }

        void ChangeGroupInnerSize()
        {
            _GroupNodeViewModels[0].InnerWidth = 300;
            _GroupNodeViewModels[0].InnerHeight = 300;
        }

        void ChangeGroupInnerPosition()
        {
            _GroupNodeViewModels[0].InnerPosition = new Point(0, 0);
        }

        void ResetScale()
        {
            Scale = 1.0f;
        }

        void UpdateIsLockedAllNodeLinksProperty(bool value)
        {
            _IsLockedAllNodeLinks = !_IsLockedAllNodeLinks;

            foreach (var nodeLink in _NodeLinkViewModels)
            {
                nodeLink.IsLocked = _IsLockedAllNodeLinks;
            }

            RaisePropertyChanged(nameof(IsLockedAllNodeLinks));
        }

        void UpdateIsEnableAllNodeConnectorsProperty(bool value)
        {
            _IsEnableAllNodeConnectors = !_IsEnableAllNodeConnectors;

            foreach (var node in _NodeViewModels)
            {
                foreach (var input in node.Inputs)
                {
                    input.IsEnable = _IsEnableAllNodeConnectors;
                }
                foreach (var output in node.Outputs)
                {
                    output.IsEnable = _IsEnableAllNodeConnectors;
                }
            }

            RaisePropertyChanged(nameof(IsEnableAllNodeConnectors));
        }

        void PreviewConnect(PreviewConnectLinkOperationEventArgs args)
        {
            var outputNode = NodeViewModels.First(arg => arg.Guid == args.ConnectStartNodeGuid);
            var outputConnector = outputNode.FindConnector(args.ConnectStartConnectorGuid);
            
            var inputNode = NodeViewModels.First(arg => arg.Guid == args.ConnectToEndNodeGuid);
            var inputConnector = inputNode.FindConnector(args.ConnectToEndConnectorGuid);
            args.CanConnect = inputConnector.Type.IsAssignableFrom(outputConnector.Type) 
                              || outputConnector.Type.IsAssignableFrom(inputConnector.Type);
        }

        void Connected(ConnectedLinkOperationEventArgs param)
        {
            var nodeLink = new NodeLinkViewModel()
            {
                OutputConnectorGuid = param.OutputConnectorGuid,
                OutputConnectorNodeGuid = param.OutputConnectorNodeGuid,
                InputConnectorGuid = param.InputConnectorGuid,
                InputConnectorNodeGuid = param.InputConnectorNodeGuid,
                IsLocked = IsLockedAllNodeLinks,
            };
            var outputNode = NodeViewModels.First(arg => arg.Guid == param.OutputConnectorNodeGuid);
            var outputPort = outputNode.Outputs.First(model => model.Guid == param.OutputConnectorGuid);
            var inputNode = NodeViewModels.First(arg => arg.Guid == param.InputConnectorNodeGuid);
            var inputPort = inputNode.Inputs.First(model => model.Guid == param.InputConnectorGuid);
            

            ProjectManager.Graph?.Connect(
                param.OutputConnectorNodeGuid,
                outputNode.Outputs.IndexOf(outputPort),
                param.InputConnectorNodeGuid,
                inputNode.Inputs.IndexOf(inputPort));
            _NodeLinkViewModels.Add(nodeLink);
        }

        void Disconnected(DisconnectedLinkOperationEventArgs param)
        {
            var nodeLink = _NodeLinkViewModels.First(arg => arg.Guid == param.NodeLinkGuid);
            var outputNode = NodeViewModels.First(arg => arg.Guid == nodeLink.OutputConnectorNodeGuid);
            var outputPort = outputNode.Outputs.First(model => model.Guid == nodeLink.OutputConnectorGuid);
            var inputNode = NodeViewModels.First(arg => arg.Guid == nodeLink.InputConnectorNodeGuid);
            var inputPort = inputNode.Inputs.First(model => model.Guid == nodeLink.InputConnectorGuid);
            
            ProjectManager.Graph?.Disconnect(c =>
                c.FromId == param.OutputConnectorNodeGuid
                && c.FromPort == outputNode.Outputs.IndexOf(outputPort)
                && c.ToId == param.InputConnectorNodeGuid
                && c.ToPort == inputNode.Inputs.IndexOf(inputPort));
            _NodeLinkViewModels.Remove(nodeLink);
        }

        void SelectionChanged(IList list)
        {
            if (list.Count != 1) return;
            RenameVisibility = _GroupNodeViewModels.Contains(list[0]);
        }
    }
}
