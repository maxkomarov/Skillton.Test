namespace Skillton.Test.ConsoleNavigator
{
    public interface INavigatorNode
    {
        string Caption { get; set; }
        char Key { get; set; }
        NavigatorNodeTypes NodeType { get; }
    }
}