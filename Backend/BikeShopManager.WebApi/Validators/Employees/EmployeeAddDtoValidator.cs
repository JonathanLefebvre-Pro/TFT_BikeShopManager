using BikeShopManager.AppCore.Features.Commands.Stock;
using BikeShopManager.AppCore.Interfaces.Commands;
using BikeShopManager.AppCore.Interfaces.Dispatcher;
using BikeShopManager.WebApi.Dtos;
using BikeShopManager.WebApi.Extensions;
using FluentValidation;

namespace BikeShopManager.WebApi.Validators.Employees;

public class EmployeeAddDtoValidator : AbstractValidator<EmployeeAddDto>
{
    private readonly IDispatcher _dispatcher;

    public EmployeeAddDtoValidator(IDispatcher dispatcher)
    {
        _dispatcher = dispatcher;

        RuleFor(dto => dto.Password).Cascade(CascadeMode.Stop).MustBeValidPassword();

        RuleFor(dto => dto.HiredAt).Cascade(CascadeMode.Stop).NotEmpty();

        // SQL : CK_Employees_Contract (ContractEndAt >= HiredAt) => a one-day contract is allowed
        RuleFor(dto => dto.ContractEndAt).Cascade(CascadeMode.Stop).GreaterThanOrEqualTo(dto => dto.HiredAt);

        RuleFor(dto => dto.FirstName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100)
            .Matches(@"^(?=.{2,100}$)\p{L}+(?:[ '’-]\p{L}+)*$");

        RuleFor(dto => dto.LastName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100)
            .Matches(@"^(?=.{2,100}$)\p{L}+(?:[ '’-]\p{L}+)*$");

        // Required : the email is the employee login
        RuleFor(dto => dto.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(254)
            .Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9-]+(\.[a-zA-Z0-9-]+)*\.[a-zA-Z]{2,}$");

        // Belgian and foreign numbers (SQL : NVARCHAR(20))
        RuleFor(dto => dto.PhoneNumber)
            .Cascade(CascadeMode.Stop)
            .MaximumLength(20)
            .MustBeValidPhoneNumber();

        RuleFor(dto => dto.Address).Cascade(CascadeMode.Stop).MaximumLength(200);

        RuleFor(dto => dto.City)
            .Cascade(CascadeMode.Stop)
            .MaximumLength(50)
            .Matches(@"^\p{L}+\.?(?:[ '’\-]\p{L}+\.?)*$");

        RuleFor(dto => dto.ZipCode)
            .Cascade(CascadeMode.Stop)
            .MaximumLength(10)
            .Matches(@"^[A-Z0-9]+(?:[ -][A-Z0-9]+)*$");

        RuleFor(dto => dto.Country)
            .Cascade(CascadeMode.Stop)
            .MaximumLength(50)
            .Matches(@"^\p{L}+(?:[ '’\-.]\p{L}+)*$");

        RuleFor(dto => dto.BirthDate)
            .Cascade(CascadeMode.Stop)
            .Must(ValidatorExtensions.BeValidBirthDate);

        RuleFor(dto => dto.RoleId).Cascade(CascadeMode.Stop).NotEmpty().GreaterThan(0);
    }
}
