
using FluentValidation;

namespace DotNetArchitecture.Application.Commands.Employees.CreateEmployee
{
    public class CreateEmployeeCommandValidator
        : AbstractValidator<CreateEmployeeCommand>
    {
        public CreateEmployeeCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.LastName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(150);

            RuleFor(x => x.HireDate)
                .NotEmpty()
                .LessThanOrEqualTo(DateTime.UtcNow);
        }
    }
}
