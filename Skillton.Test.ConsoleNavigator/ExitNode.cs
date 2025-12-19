namespace Skillton.Test.ConsoleNavigator
{
    internal class ExitNode : NavigatorNodeBase
    {
        /// <summary>
        /// Конструктор нового экземпляра <see cref="NavigatorNodeBase"/> class.
        /// </summary>
        /// <param name="key">Ключ команды</param>
        /// <param name="caption">Заголовок</param>
        /// <param name="process">Выражение команды</param>
        public ExitNode(
            char key,
            string caption) : base(NavigatorNodeTypes.ExitNode, key, caption)
        {


        }
    }
}
