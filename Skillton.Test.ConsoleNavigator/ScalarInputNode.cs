namespace Skillton.Test.ConsoleNavigator
{
    /// <summary>
    /// Нода навигатора, обеспечивающая ввод скалярного значения
    /// </summary>
    /// <seealso cref="Skillton.Test.ConsoleNavigator.NavigatorNodeBase" />
    public class ScalarInputNode : NavigatorNodeBase
    {
        private string _promptText;

        public ScalarInputNode(
            char key, 
            string caption, 
            object processValue,
            string promptText = Constants.INPUT_PROMPT_TEXT,
            object validateValue = null,
            bool requestConfirmation = false) 
            : base(NavigatorNodeTypes.ScalarInputNode, key, caption, requestConfirmation)
        {
           _promptText = promptText;
        }

        

        public object ProcessValue {  get; private set; }

        public object ValidateValue { get; private set; }

        public object Value { get; private set; }
    }
}
