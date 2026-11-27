
using FluentValidation.TestHelper;
using SupportDesk.Application.Categories.Create;

namespace SupportDesk.UnitTests;

public class CreateCategoryCommandValidatorTests
{
    private readonly CreateCategoryCommandValidator _validator = new();

    private static CreateCategoryCommand Valid() =>
        new("Hardware", Guid.NewGuid());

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

    [Fact]
    public void Empty_department_id_fails() =>
        _validator.TestValidate(Valid() with { DepartmentId = Guid.Empty })
            .ShouldHaveValidationErrorFor(x => x.DepartmentId);
}
