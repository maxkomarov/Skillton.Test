namespace Skillton.Test.ConsoleNavigator
{
    /// <summary>
    /// Нода навигатора, обеспечивающая ввод скалярного значения
    /// </summary>
    /// <seealso cref="Skillton.Test.ConsoleNavigator.NavigatorNodeBase" />
    public class ScalarSequenceInputNode : SubMenuNode
    {
        public ScalarSequenceInputNode(char key, string caption, NavigatorNodeCollection<int, INavigatorNode> childNodes, bool requestConfirmation = false) 
            : base( NavigatorNodeTypes.ScalarSequenceInputNode, key, caption, childNodes, requestConfirmation)
        {
        }
    }
}
