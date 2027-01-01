using MediatR;

namespace DotNetArchitecture.Application.Queries.Employees.GetEmployees
{
    public record GetEmployeesQuery : IRequest<List<EmployeeDto>>;
}
