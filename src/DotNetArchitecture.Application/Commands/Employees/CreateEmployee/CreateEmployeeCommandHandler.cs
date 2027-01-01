using DotNetArchitecture.Domain.Entities;
using DotNetArchitecture.Infrastructure.Persistence;
using MediatR;

namespace DotNetArchitecture.Application.Commands.Employees.CreateEmployee
{
    public class CreateEmployeeCommandHandler
    : IRequestHandler<CreateEmployeeCommand, int>
    {
        private readonly ApplicationDbContext _context;

        public CreateEmployeeCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(
            CreateEmployeeCommand request,
            CancellationToken cancellationToken)
        {
            var employee = new Employee(
                request.FirstName,
                request.LastName,
                request.Email,
                request.HireDate);

            await _context.Employees.AddAsync(employee, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            return employee.Id;
        }
    }
}
