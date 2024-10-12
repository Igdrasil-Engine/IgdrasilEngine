using IgdrasilEditorLite.Helpers;
using Livet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using IgdrasilEditorLite.Tools.Building.Graph;
using IgdrasilEditorLite.Tools.Building.Graph.Attributes;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Math.Vectors;
using TextBox = Wpf.Ui.Controls.TextBox;

namespace IgdrasilEditorLite.ViewModels
{
    public interface INodeViewModel
    {
        Guid Guid { get; set; }
        Point Position { get; set; }
        bool IsSelected { get; set; }
    }

    public class GroupNodeViewModel : ViewModel, INodeViewModel
    {
        public Guid Guid
        {
            get => _Guid;
            set => RaisePropertyChangedIfSet(ref _Guid, value);
        }
        Guid _Guid = Guid.NewGuid();

        public string Name
        {
            get => _Name;
            set => RaisePropertyChangedIfSet(ref _Name, value);
        }
        string _Name = string.Empty;

        public Point Position
        {
            get => _Position;
            set => RaisePropertyChangedIfSet(ref _Position, value, nameof(Comment));
        }
        Point _Position = new(0, 0);

        public Point InterlockPosition
        {
            get => _InterlockPosition;
            set => RaisePropertyChangedIfSet(ref _InterlockPosition, value);
        }
        Point _InterlockPosition = new Point(0, 0);

        public Point InnerPosition
        {
            get => _InnerPosition;
            set => RaisePropertyChangedIfSet(ref _InnerPosition, value, nameof(Comment));
        }
        Point _InnerPosition = new Point(0, 0);

        public double InnerWidth
        {
            get => _InnerWidth;
            set => RaisePropertyChangedIfSet(ref _InnerWidth, value, nameof(Comment));
        }
        double _InnerWidth = 100;

        public double InnerHeight
        {
            get => _InnerHeight;
            set => RaisePropertyChangedIfSet(ref _InnerHeight, value, nameof(Comment));
        }
        double _InnerHeight = 100;

        public string Comment => "";

        public bool IsSelected
        {
            get => _IsSelected;
            set => RaisePropertyChangedIfSet(ref _IsSelected, value);
        }
        bool _IsSelected = false;

        public ICommand SizeChangedCommand => _SizeChangedCommand.Get(SizeChanged);
        ViewModelCommandHandler<Size> _SizeChangedCommand = new ViewModelCommandHandler<Size>();

        void SizeChanged(Size newSize)
        {

        }
    }
    

    public abstract class DefaultNodeViewModel : ViewModel, INodeViewModel
    {
        public double Width
        {
            get => _Width;
            set => RaisePropertyChangedIfSet(ref _Width, value);
        }
        double _Width = 0;

        public double Height
        {
            get => _Height;
            set => RaisePropertyChangedIfSet(ref _Height, value);
        }
        double _Height = 0;

        public Guid Guid
        {
            get => _Guid;
            set => RaisePropertyChangedIfSet(ref _Guid, value);
        }
        Guid _Guid = Guid.NewGuid();

        public Point Position
        {
            get => _Position;
            set => RaisePropertyChangedIfSet(ref _Position, value);
        }

        Point _Position = new(0, 0);

        public bool IsSelected
        {
            get => _IsSelected;
            set => RaisePropertyChangedIfSet(ref _IsSelected, value);
        }
        bool _IsSelected;

        public ICommand SizeChangedCommand => _SizeChangedCommand.Get(SizeChanged);
        ViewModelCommandHandler<Size> _SizeChangedCommand = new ViewModelCommandHandler<Size>();

        public abstract IEnumerable<NodeConnectorViewModel> Inputs { get; }
        public abstract IEnumerable<NodeConnectorViewModel> Outputs { get; }

        public abstract NodeConnectorViewModel FindConnector(Guid guid);

        void SizeChanged(Size newSize)
        {
            Width = newSize.Width;
            Height = newSize.Height;
        }
    }

    public class BuildActionNodeViewModel : DefaultNodeViewModel
    {
        private readonly IBuildNode _node;
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        public string Name
        {
            get => _Name;
            set => RaisePropertyChangedIfSet(ref _Name, value);
        }
        string _Name = string.Empty;

        public object Body
        {
            get => _Body;
            set => RaisePropertyChangedIfSet(ref _Body, value);
        }
        object _Body = null;

        public override IEnumerable<NodeConnectorViewModel> Inputs => _Inputs;
        readonly ObservableCollection<NodeInputViewModel> _Inputs = new();

        public override IEnumerable<NodeConnectorViewModel> Outputs => _Outputs;
        readonly ObservableCollection<NodeOutputViewModel> _Outputs = new();

        public BuildActionNodeViewModel(IBuildNode node)
        {
            _node = node;
            Guid = node.Id;
            Position = new Point(node.Position.X, node.Position.Y);
            
            var type = node.GetType();
            var nodeAttribute = type.GetCustomAttribute<NodeAttribute>();
            if (nodeAttribute != null)
                Name = nodeAttribute.Name ?? type.Name;

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            
            foreach (var info in type.GetFields(Flags))
            {
                var portAttribute = info.GetCustomAttribute<PortAttribute>();
                if (portAttribute != null) AttributeToPort(portAttribute, info, () => false);
                
                var inspectorAttribute = info.GetCustomAttribute<ShowInInspectorAttribute>();
                if (inspectorAttribute != null) AddFieldInInspector(grid, inspectorAttribute, info, 
                    () => Convert.ToString(info.GetValue(node)) ?? "",
                    str => info.SetValue(node, Convert.ChangeType(str, info.FieldType)));
            }
            foreach (var info in type.GetProperties(Flags))
            {
                var portAttribute = info.GetCustomAttribute<PortAttribute>();
                if (portAttribute != null) AttributeToPort(portAttribute, info, () => false);
                
                var inspectorAttribute = info.GetCustomAttribute<ShowInInspectorAttribute>();
                if (inspectorAttribute != null) AddFieldInInspector(grid, inspectorAttribute, info, 
                    () => Convert.ToString(info.GetValue(node)) ?? "",
                    str => info.SetValue(node, Convert.ChangeType(str, info.PropertyType)));
            }
            Body = grid;
        }

        private void AttributeToPort(PortAttribute attribute, MemberInfo info, Func<bool> allowToConnectMultiple)
        {
            switch (attribute.Type)
            {
                case PortType.Input:
                    _Inputs.Add(new NodeInputViewModel(attribute.DataType,attribute.Name ?? info.Name,
                        allowToConnectMultiple.Invoke()));
                    break;
                case PortType.Output:
                    _Outputs.Add(new NodeOutputViewModel(attribute.DataType, attribute.Name ?? info.Name));
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void AddFieldInInspector(Grid grid, ShowInInspectorAttribute attribute, MemberInfo info,
            Func<string> getValue, Action<string> setValue)
        {
            var pos = grid.RowDefinitions.Count;
            
            var label = new Label
            {
                Content = info.Name,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalContentAlignment = VerticalAlignment.Center,
                HorizontalContentAlignment = HorizontalAlignment.Center
            };
            Grid.SetRow(label, pos);
            grid.Children.Add(label);
            
            var box = new TextBox
            {
                IsReadOnly = !attribute.Editable,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalContentAlignment = VerticalAlignment.Center,
                Text = getValue(),
            };
            box.TextChanged += (_, _) => setValue(box.Text);
            Grid.SetRow(box, pos);
            Grid.SetColumn(box, 1);
            grid.Children.Add(box);
            
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
        }

        public override NodeConnectorViewModel FindConnector(Guid guid)
        {
            var input = Inputs.FirstOrDefault(arg => arg.Guid == guid);
            if (input != null)
            {
                return input;
            }

            var output = Outputs.FirstOrDefault(arg => arg.Guid == guid);
            return output;
        }

        public void Save()
        {
            _node.Position = new Vector2((float)Position.X, (float)Position.Y);
        }
    }
}
