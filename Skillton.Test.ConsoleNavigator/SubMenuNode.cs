using System;

namespace Skillton.Test.ConsoleNavigator
{
    public class SubMenuNode : NavigatorNodeBase
    {
        /// <summary>
        /// Конструктор нового экземпляра <see cref="NavigatorNodeBase"/> class.
        /// </summary>
        /// <param name="nodeType">Тип ноды</param>
        /// <param name="key">Ключ команды</param>
        /// <param name="caption">Заголовок</param>
        public SubMenuNode(
            char key,
            string caption,
            NavigatorNodeCollection<int, INavigatorNode> childNodes,
            bool requestConfirmation = false) : base(NavigatorNodeTypes.SubMenuNode, key, caption, requestConfirmation)
        {
            Key = key;
            Caption = caption;
            _childNodes = childNodes;
        }

        protected SubMenuNode(
            NavigatorNodeTypes nodeType,
            char key,
            string caption,
            NavigatorNodeCollection<int, INavigatorNode> childNodes,
            bool requestConfirmation = false) : base(nodeType, key, caption, requestConfirmation)
        {
            if (nodeType != NavigatorNodeTypes.ScalarSequenceInputNode)
                throw new ArgumentException(Constants.INVALID_NODETYPE, nameof(nodeType));

            Key = key;
            Caption = caption;

            _childNodes = childNodes ?? throw new ArgumentNullException(Constants.INVALID_ARGUMENT_NULL, nameof(childNodes));
        }

        private NavigatorNodeCollection<int, INavigatorNode> _childNodes
            = new NavigatorNodeCollection<int, INavigatorNode>();

        public NavigatorNodeCollection<int, INavigatorNode> ChildNodes { get => _childNodes; private set => _childNodes = value; }
    }
}
