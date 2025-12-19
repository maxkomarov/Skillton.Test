using System;

namespace Skillton.Test.Abstract
{
    /// <summary>
    /// Интерфейс конфигурации
    /// </summary>
    public interface IConfigService
    {
        /// <summary>
        /// Конфигурация
        /// </summary>
        /// <value>
        /// The configuration.
        /// </value>
        IConfig Config { get; }

        /// <summary>
        /// Определяет наличие установленной версии SQL CE
        /// </summary>
        /// <returns></returns>
        /// <exception cref="System.Exception">Ошибка при проверке доступной инсталляции SQL CE: {ex.Message}</exception>
        Tuple<bool, string> IsSqlCeInstalled();
    }
}
