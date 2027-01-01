namespace DotNetArchitecture.Application.Queries.Employees
{
    public record EmployeeDto(
        int Id,
        string FirstName,
        string LastName,
        string Email,
        DateTime HireDate,
        bool IsActive);
}
