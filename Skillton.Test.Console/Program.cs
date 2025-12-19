using Skillton.Test.Abstract;
using Skillton.Test.Abstract.Constants;
using Skillton.Test.Logging;
using Skillton.Test.Console_Net48.Repositories;
using Skillton.Test.Console_Net48.Services;
using System;
using System.Text;
using Skillton.Test.Settings;

namespace Skillton.Test.Console_Net48
{
    internal class Program
    {
        static LogService _logger = null;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8; //Иначе символ рубля не выводится           

            //Цепляемся к необработанным
            AppDomain currentDomain = AppDomain.CurrentDomain;
            currentDomain.UnhandledException += (o,e) =>
            {
                _logger?.Write(e.ToString());
                WriteMessage(_logger, $"\r\n{General.UNHALTED_EXCEPTION}");
                if (e.IsTerminating)
                    WriteMessage(_logger, $"{General.APPLICATION_TERMINATING}\r\n");
                WriteMessage(_logger, e.ExceptionObject?.ToString());
            };

            try
            {
                //Инициализация контроллера конфигурации
                ConfigService configController = new ConfigService();
                if (configController.Config == null)
                    throw new Exception(General.APP_NOT_CONFIGURED_PROPERLY);

                //Проверяем наличие SQL CE
                Tuple<bool, string> res = configController.IsSqlCeInstalled();
                if (res.Item1)
                    WriteMessage(_logger, $"\r\n{General.MS_SQL_CE_INTALLED} [{res.Item2}]");
                else
                    throw new PlatformNotSupportedException(General.MS_SQL_CE_NOT_INSTALLED);

                //Инициализация логгера
                _logger = new LogService(configController.Config.LogConfigParams);
                _logger.Write(General.APP_RUNNING);

                //Инициализация валидатора сущности
                ValidationService validationService
                    = new ValidationService(configController.Config.EmployeeValidationParams);

                //Инициализация контроллера БД
                SqlCEDatabaseService databaseController
                    = new SqlCEDatabaseService(
                        configController.Config.DataBaseConfigParams,
                        _logger.Write);

                //Инициализация БД (если её нет)
                databaseController.EnsureCreated();

                //Инициализация моста к контроллеру БД
                EmployeeRepository repository
                    = new EmployeeRepository(
                        databaseController,
                        _logger.Write);

                //Инициализация контроллера ввода
                RootInputController inputController
                    = new RootInputController(
                        validationService,
                        repository,
                        _logger.Write);

                //Запуск главного процесса
                //inputController.Run();

                //Запуск главного процесса через навигатор в контроллере
                //RootPresenter rootPresenter = new RootPresenter(validationService, repository);
                //NavigationController navigationController = new NavigationController(rootPresenter);
                //navigationController.Run();

                //Закочили по команде, выходим...
                _logger.Write(General.APP_CLOSING);
            }
            catch (PlatformNotSupportedException pnse)
            {
                WriteMessage(_logger, General.APP_CONFIG_MISMATCH);
                WriteMessage(_logger, pnse.Message);
            }
            catch (Exception ex)
            {
                WriteMessage(_logger, General.APP_EXCEPTION);
                WriteMessage(_logger, ex.ToString());
                WriteMessage(_logger, ex.Source.ToString());
                WriteMessage(_logger, ex.StackTrace.ToString());
            }
        }

        private static void WriteMessage(ILogger logger, string text)
        {
            if (logger == null)
                Console.WriteLine(text);
            else
                logger.Write(text);
        }
    }
}
