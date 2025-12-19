using Microsoft.AspNetCore.Mvc;
using Skillton.Test.Abstract;

namespace Skillton.Test.WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StaffController : ControllerBase
    {
        private readonly Abstract.ILogger _logger;
        private readonly IEmployeeRepository _employeeRepository;

        public StaffController(IEmployeeRepository employeeRepository, Abstract.ILogger logger)
        {
            _employeeRepository = employeeRepository;
            _logger = logger;
        }


        [HttpGet]
        public IEnumerable<IEmployee> GetEmployees()
        {
            return _employeeRepository.GetEmployees();
        }

        [HttpGet("{id}")]
        public IEmployee GetEmployee([FromQuery]int id)
        {
            return _employeeRepository.GetEmployee(id);
        }

        [HttpDelete]
        public int Delete([FromQuery] int id)
        {
            return _employeeRepository.DeleteEmployee(id);
        }

        [HttpPost]
        public int Update([FromBody] IEmployee employee)
        {
            return _employeeRepository.UpdateEmployee(employee);
        }

        [HttpPut]
        public int Add([FromBody] IEmployee employee)
        {
            return _employeeRepository.AddEmployee(employee);
        }
    }
}
