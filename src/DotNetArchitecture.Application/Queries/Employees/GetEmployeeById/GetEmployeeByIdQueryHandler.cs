using DotNetArchitecture.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DotNetArchitecture.Application.Queries.Employees.GetEmployeeById
{
    public class GetEmployeeByIdQueryHandler
    : IRequestHandler<GetEmployeeByIdQuery, EmployeeDto?>
    {
        private readonly ApplicationDbContext _context;

        public GetEmployeeByIdQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<EmployeeDto?> Handle(
            GetEmployeeByIdQuery request,
            CancellationToken cancellationToken)
        {
            return await _context.Employees
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new EmployeeDto(
                    x.Id,
                    x.FirstName,
                    x.LastName,
                    x.Email,
                    x.HireDate,
                    x.IsActive))
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
