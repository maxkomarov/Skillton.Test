namespace Skillton.Test.ConsoleNavigator
{
    public class CommandNode : NavigatorNodeBase
    {
        /// <summary>
        /// Конструктор нового экземпляра <see cref="NavigatorNodeBase"/> class.
        /// </summary>
        /// <param name="key">Ключ команды</param>
        /// <param name="caption">Заголовок</param>
        /// <param name="process">Выражение команды</param>
        public CommandNode(
            char key,
            string caption,
            object process) : base(NavigatorNodeTypes.CommandNode, key, caption) 
        {
            Process = process;
        }

        /// <summary>
        /// Референс на метод/функцию обработки выбора узла
        /// </summary>
        /// <value>
        /// The action.
        /// </value>
        public object Process { get; set; }
    }
}
