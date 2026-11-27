
using FluentValidation.TestHelper;
using SupportDesk.Application.Departments.Create;

namespace SupportDesk.UnitTests;

public class CreateDepartmentCommandValidatorTests
{
    private readonly CreateDepartmentCommandValidator _validator = new();

    private static CreateDepartmentCommand Valid() =>
        new("Technical Support");

    [Fact]
    public void Valid_command_passes() =>
        _validator.TestValidate(Valid())
            .ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void Blank_name_fails() =>
        _validator.TestValidate(Valid() with { Name = "   " })
            .ShouldHaveValidationErrorFor(x => x.Name);

    [Fact]
    public void Empty_name_fails() =>
        _validator.TestValidate(Valid() with { Name = "" })
            .ShouldHaveValidationErrorFor(x => x.Name);

    [Fact]
    public void Too_long_name_fails() =>
        _validator.TestValidate(Valid() with { Name = new string('a', 101) })
            .ShouldHaveValidationErrorFor(x => x.Name);
}
