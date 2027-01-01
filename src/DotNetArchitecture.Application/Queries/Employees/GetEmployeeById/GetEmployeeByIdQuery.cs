using MediatR;

namespace DotNetArchitecture.Application.Queries.Employees.GetEmployeeById
{
    public record GetEmployeeByIdQuery(int Id) : IRequest<EmployeeDto?>;
}
