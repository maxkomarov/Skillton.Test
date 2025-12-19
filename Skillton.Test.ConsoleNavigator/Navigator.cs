using System;
using System.Linq;

namespace Skillton.Test.ConsoleNavigator
{
    public class Navigator
    {
        SubMenuNode _rootNode = null;

        private NavigatorNodeCollection<int, INavigatorNode> _childNodes 
            = new NavigatorNodeCollection<int, INavigatorNode>();
        

        private string _prefix = string.Empty;
        private string _suffix = string.Empty;
        private readonly char _exitKey = 'x';

        public Navigator (
            NavigatorNodeCollection<int, INavigatorNode> _nodes,
            char exitKey)
        {
            _exitKey = exitKey;
            
            _nodes.Add(
                999,
                new ExitNode(
                    _exitKey,
                    Formatter.FormatSelectionPrpmpt(Constants.CAPTION_EXIT_COMMAND_RES, _exitKey.ToString(), string.Empty)));

            _rootNode = new SubMenuNode('/', "Корневая нода навигатора", _nodes);
        }      


        public void Run()
        {
            RewriteNode(_rootNode.ChildNodes);

            bool repeat = true;
            while (repeat)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(false);

                if (_rootNode.ChildNodes.Values.Where(x 
                    => x.Key == keyInfo.KeyChar).FirstOrDefault() 
                        is INavigatorNode node)
                {                    
                    if (node.NodeType == NavigatorNodeTypes.ExitNode)
                    {
                        repeat = false;
                        Console.WriteLine();
                    }
                    else if (node.NodeType == NavigatorNodeTypes.CommandNode 
                        && node is CommandNode commandNode
                        && commandNode.Process is Action action)
                    {                           
                        Console.WriteLine();
                        action.Invoke();
                        RewriteNode(_rootNode.ChildNodes);
                        Console.WriteLine();
                    }
                }
                    
            }
        }

        private void RewriteNode(NavigatorNodeCollection<int, INavigatorNode> childNodes)
        {
            foreach (var item in childNodes.Sort())
            {
                Console.WriteLine(Formatter.FormatNodeCaption(item.Value.Caption));
            }

            Console.WriteLine();
            Console.WriteLine(Formatter.FormatSelectionPrpmpt
                (Constants.PROMPT_SELECT_COMMAND_RES, _prefix, _suffix));
        }

        public void AddNode(int index, INavigatorNode navigatorNode)
        {
            _childNodes.Add(index, navigatorNode);
        }
    }
}
