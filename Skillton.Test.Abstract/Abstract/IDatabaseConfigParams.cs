namespace Skillton.Test.Abstract
{
    /// <summary>
    /// Интерфейс с параметрами БД
    /// </summary>
    public interface IDatabaseConfigParams : IConfigParams
    {
        /// <summary>
        /// Строка подключения на основе параметров конфига
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; }

        string DatabaseFileName { get; }
    }
}
