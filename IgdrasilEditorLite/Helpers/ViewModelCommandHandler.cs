using Livet.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NodeGraph.NET6.Operation;

namespace IgdrasilEditorLite.Helpers
{
    public class ViewModelCommandHandler
    {
        public ViewModelCommand Get(Action execute, Func<bool> canExecute = null)
        {
            if (_Command == null)
            {
                _Command = new ViewModelCommand(execute, canExecute);
            }

            return _Command;
        }

        ViewModelCommand _Command;
    }

    public class ViewModelCommandHandler<T>
    {
        public ListenerCommand<T> Get(Action<T> execute, Func<bool> canExecute = null)
        {
            if (_Command == null)
            {
                _Command = new ListenerCommand<T>(execute);
            }

            return _Command;
        }

        ListenerCommand<T> _Command;
    }
}
