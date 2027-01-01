using DotNetArchitecture.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DotNetArchitecture.Application.Queries.Employees.GetEmployees
{
    public class GetEmployeesQueryHandler
    : IRequestHandler<GetEmployeesQuery, List<EmployeeDto>>
    {
        private readonly ApplicationDbContext _context;

        public GetEmployeesQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<EmployeeDto>> Handle(
            GetEmployeesQuery request,
            CancellationToken cancellationToken)
        {
            return await _context.Employees
                .AsNoTracking()
                .Select(x => new EmployeeDto(
                    x.Id,
                    x.FirstName,
                    x.LastName,
                    x.Email,
                    x.HireDate,
                    x.IsActive))
                .ToListAsync(cancellationToken);
        }
    }
}
