using System;
using System.Linq;

namespace Skillton.Test.ConsoleNavigator
{
    public class NavigatorNode
    {
        private readonly NavigatorNodeCollection<char, NavigatorNode> _childNodes 
            = new NavigatorNodeCollection<char, NavigatorNode>();

        public NavigatorNode(
            char key, 
            string caption, 
            object action, 
            object context = null, 
            object parameters = null, 
            NavigatorNode parentNode = null)
        {
            Key = key;
            Action = action;
            Caption = caption;
            Context = context;
            Parameters = parameters;
            ParentNode = parentNode;
        }

        #region Атрибуты

        public NavigatorNodeCollection<char, NavigatorNode> ChildNodes { get => _childNodes; }

        public string Caption { get; private set; }

        public char Key { get; private set; }

        public object Context { get; private set; }

        public object Action { get; private set; }

        public object Parameters { get; private set; }

        public NavigatorNode ParentNode { get; private set; }
        public bool IsExitNode { get; internal set; }

        #endregion

        public void Run()
        {
            foreach (var item in _childNodes.Sort())
            {
                Console.WriteLine(Formatter.FormatNodeCaption(item.Value.Caption));
            }

            Console.WriteLine();
            Console.WriteLine(Formatter.FormatSelectionPrpmpt(
                        Constants.CAPTION_EXIT_COMMAND_RES,
                        Key.ToString(),
                        string.Empty),
                        null, null, null);

            bool repeat = true;
            while (repeat)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(false);
                if (_childNodes.Values.Where(x
                    => x.Key == keyInfo.KeyChar).FirstOrDefault()
                        is NavigatorNode node)
                {
                    if (node.ChildNodes.Count > 0)
                        node.Run();
                    else
                        node.Execute();
                }

            }
        }

        private void Execute()
        {
            if (Action is Action action)
                action.Invoke();
        }
    }
}
