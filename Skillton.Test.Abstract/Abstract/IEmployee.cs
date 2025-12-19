using System;

namespace Skillton.Test.Abstract
{
    /// <summary>
    /// Интерфейс сущности Employee
    /// </summary>
    public interface IEmployee
    {
        int EmployeeId { get; set; }
        string FirstName { get; set; }
        string LastName { get; set; }
        string Email { get; set; }
        DateTime DateOfBirth { get; set; }
        decimal Salary { get; set; }        
    }
}
