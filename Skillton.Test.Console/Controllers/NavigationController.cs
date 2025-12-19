using Skillton.Test.Abstract.Constants;
using Skillton.Test.Console_Net48.Presenters;
using Skillton.Test.ConsoleNavigator;
using System;

namespace Skillton.Test.Console_Net48.Controllers
{
    internal class NavigationController
    {
        private readonly Navigator _navigator;
        private readonly RootPresenter _rootPresenter;

        public NavigationController(RootPresenter rootPresenter)
        {
            _rootPresenter = rootPresenter;            

            NavigatorNodeCollection<int, INavigatorNode> addSequenceNodes = new NavigatorNodeCollection<int, INavigatorNode>
            {
                { 1, new CommandNode('1', $"1. {Navigation.EDIT_LAST_NAME}", null) },
                { 2, new CommandNode('2', $"2. {Navigation.EDIT_FIRST_NAME}", new Action(() => _rootPresenter.ShowAll())) },
                { 3, new CommandNode('3', $"3. {Navigation.EDIT_EMAIL}", null) },
                { 4, new CommandNode('4', $"4. {Navigation.EDIT_DATE_OF_BIRTH}", null) },
                { 5, new CommandNode('5', $"5. {Navigation.EDIT_SALARY}", new Action(() => _rootPresenter.GetAboveAvgSalaryCount())) },
                { 6, new CommandNode('8', $"8. {Navigation.EDIT_SAVE_CHANGES}", new Action(() => _rootPresenter.AddSamples())) }
            };

            NavigatorNodeCollection<int, INavigatorNode> updateSequenceNodes = new NavigatorNodeCollection<int, INavigatorNode>
            {
                { 1, new CommandNode('1', $"1. {Navigation.EDIT_LAST_NAME}", null) },
                { 2, new CommandNode('2', $"2. {Navigation.EDIT_FIRST_NAME}", new Action(() => _rootPresenter.ShowAll())) },
                { 3, new CommandNode('3', $"3. {Navigation.EDIT_EMAIL}", null) },
                { 4, new CommandNode('4', $"4. {Navigation.EDIT_DATE_OF_BIRTH}", null) },
                { 5, new CommandNode('5', $"5. {Navigation.EDIT_SALARY}", new Action(() => _rootPresenter.GetAboveAvgSalaryCount())) },
                { 6, new CommandNode('8', $"8. {Navigation.EDIT_SAVE_CHANGES}", new Action(() => _rootPresenter.AddSamples())) }
            };

            NavigatorNodeCollection<int, INavigatorNode> rootNodes = new NavigatorNodeCollection<int, INavigatorNode>
            {
                { 1, new ScalarSequenceInputNode('1', $"1. {Navigation.NAV_ROOT_ADD}", addSequenceNodes) },
                { 2, new CommandNode('2', $"2. {Navigation.NAV_ROOT_GETALL}", new Action(() => _rootPresenter.ShowAll())) },
                { 3, new ScalarSequenceInputNode('3', $"3. {Navigation.NAV_ROOT_UPDATE}", updateSequenceNodes) },
                { 4, new ScalarInputNode('4', $"4. {Navigation.NAV_ROOT_DEL}", null) },
                { 5, new CommandNode('5', $"5. {Navigation.NAV_ROOT_ABV_AFG}", new Action(() => _rootPresenter.GetAboveAvgSalaryCount())) },
                { 6, new CommandNode('6', $"6. {Navigation.NAV_ROOT_CREATE_TESTS}", new Action(() => _rootPresenter.AddSamples())) }
            };

            _navigator = new Navigator(rootNodes, 'x');
        }        

        public void Run()
        {
            _navigator.Run();
        }
    }
}
