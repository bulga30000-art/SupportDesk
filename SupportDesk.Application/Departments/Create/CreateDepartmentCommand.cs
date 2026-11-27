using MediatR;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Application.Abstractions;
using SupportDesk.Application.Common;
using SupportDesk.Domain.Entities;

namespace SupportDesk.Application.Departments.Create;

public sealed record CreateDepartmentCommand(string Name) : IRequest<Result<DepartmentDto>>;

public sealed class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, Result<DepartmentDto>>
{
    private readonly IApplicationDbContext _db;

    public CreateDepartmentCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task<Result<DepartmentDto>> Handle(CreateDepartmentCommand request, CancellationToken ct)
    {
        var department = new Department(request.Name);   // DomainException لو الاسم فاضي

        if (await _db.Departments.AnyAsync(d => d.Name == department.Name, ct))
            return Result<DepartmentDto>.Failure(Error.Conflict(
                "Department.Duplicate", "A department with this name already exists."));

        _db.Departments.Add(department);
        await _db.SaveChangesAsync(ct);

        return Result<DepartmentDto>.Success(new DepartmentDto(department.Id, department.Name));
    }
}