namespace Skillton.Test.Abstract
{
    /// <summary>
    /// Интерфейс параметров логгирования
    /// </summary>
    public interface ILogConfigParams : IConfigParams
    {
        /// <summary>
        /// Имя файла лога
        /// </summary>
        /// <value>
        /// The name of the log file.
        /// </value>
        string LogFileName { get; set; }
    }
}
