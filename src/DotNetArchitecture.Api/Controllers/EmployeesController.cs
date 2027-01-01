using DotNetArchitecture.Application.Commands.Employees.CreateEmployee;
using DotNetArchitecture.Application.Queries.Employees;
using DotNetArchitecture.Application.Queries.Employees.GetEmployeeById;
using DotNetArchitecture.Application.Queries.Employees.GetEmployees;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DotNetArchitecture.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EmployeesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> Create(
            [FromBody] CreateEmployeeCommand command)
        {
            var employeeId = await _mediator.Send(command);

            return CreatedAtAction(
                nameof(GetById),
                new { id = employeeId },
                new { id = employeeId });
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _mediator.Send(
                new GetEmployeeByIdQuery(id));

            if (employee is null)
                return NotFound();

            return Ok(employee);
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<EmployeeDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _mediator.Send(
                new GetEmployeesQuery());

            return Ok(employees);
        }
    }
}
