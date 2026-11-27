using MediatR;
using Microsoft.AspNetCore.Mvc;
using SupportDesk.API.Extensions;
using SupportDesk.Application.Departments;
using SupportDesk.Application.Departments.Create;

namespace SupportDesk.API.Controllers;

[ApiController]
[Route("api/departments")]
public class DepartmentsController : ControllerBase
{
    private ISender _sender;

    public DepartmentsController(ISender sender) => _sender = sender;

    public record CreateDepartmentRequest(string Name);


    [HttpPost]
    public async Task<IActionResult> Create(CreateDepartmentRequest request, CancellationToken ct)
    {
        var result = await _sender.Send(new CreateDepartmentCommand(request.Name), ct);
        return result.ToActionResult(this, dto => Created($"/api/departments/{dto.Id}", dto));
    }
}