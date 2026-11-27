using MediatR;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Application.Abstractions;
using SupportDesk.Application.Common;
using SupportDesk.Domain.Entities;

namespace SupportDesk.Application.Categories.Create;

public sealed record CreateCategoryCommand(string Name, Guid DepartmentId) : IRequest<Result<CategoryDto>>;

public sealed class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Result<CategoryDto>>
{
    private readonly IApplicationDbContext _db;

    public CreateCategoryCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task<Result<CategoryDto>> Handle(CreateCategoryCommand request, CancellationToken ct)
    {
        if (!await _db.Departments.AnyAsync(d => d.Id == request.DepartmentId, ct))
            return Result<CategoryDto>.Failure(Error.NotFound("Department.NotFound", "Department not found."));

        var category = new Category(request.Name, request.DepartmentId);   // DomainException لو الاسم فاضي

        if (await _db.Categories.AnyAsync(
                c => c.DepartmentId == category.DepartmentId && c.Name == category.Name, ct))
            return Result<CategoryDto>.Failure(Error.Conflict(
                "Category.Duplicate", "A category with this name already exists in this department."));

        _db.Categories.Add(category);
        await _db.SaveChangesAsync(ct);

        return Result<CategoryDto>.Success(new CategoryDto(category.Id, category.Name, category.DepartmentId));
    }
}