namespace Skillton.Test.ConsoleNavigator
{
    /// <summary>
    /// Базовый класс узлов навигатора
    /// </summary>
    /// <seealso cref="Skillton.Test.ConsoleNavigator.INavigatorNode" />
    public class NavigatorNodeBase : INavigatorNode
    {
        /// <summary>
        /// Конструктор нового экземпляра <see cref="NavigatorNodeBase"/> class.
        /// </summary>
        /// <param name="nodeType">Тип ноды</param>
        /// <param name="key">Ключ команды</param>
        /// <param name="caption">Заголовок</param>
        public NavigatorNodeBase(
            NavigatorNodeTypes nodeType,
            char key,
            string caption,
            bool requestConfirmation = false)
        {
            NodeType = nodeType;
            Key = key;
            Caption = caption;
            RequestConfirmation = requestConfirmation;            
        }


        #region INavigatorNode имплементация
        /// <summary>
        /// Тип узла навигатора
        /// </summary>
        /// <value>
        /// The type of the node.
        /// </value>
        public NavigatorNodeTypes NodeType { get; private set; }

        /// <summary>
        /// Символ ввода команды
        /// </summary>
        /// <value>
        /// The key.
        /// </value>
        public char Key { get; set; }

        /// <summary>
        /// Заголовок (текст) узла навигатора
        /// </summary>
        /// <value>
        /// The caption.
        /// </value>
        public string Caption { get; set; }

        #endregion

        public override string ToString()
        {
            return $"[{Key}] {Caption}";
        }

        public bool RequestConfirmation { get; protected set; }
    }
}
