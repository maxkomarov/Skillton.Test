namespace Skillton.Test.ConsoleNavigator
{
    /// <summary>
    /// Типы узлов навигатора
    /// </summary>
    public enum NavigatorNodeTypes
    {
        /// <summary>
        /// Нода выхода из навигатора или подменю
        /// </summary>
        ExitNode = 0,

        /// <summary>
        /// Нода, содержащая дочернее меню
        /// </summary>
        SubMenuNode = 1,

        /// <summary>
        /// Нода исполняющая команду
        /// </summary>
        CommandNode = 2,

        /// <summary>
        /// Нода, принимающая ввод скалярного поля
        /// </summary>
        ScalarInputNode = 3,

        /// <summary>
        /// Нода, принимающая последовательный ввод скалярного поля
        /// </summary>
        ScalarSequenceInputNode = 4
    }
}
