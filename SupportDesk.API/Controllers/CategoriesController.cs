using MediatR;
using Microsoft.AspNetCore.Mvc;
using SupportDesk.API.Extensions;
using SupportDesk.Application.Categories.Create;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ISender _sender;

    public CategoriesController(ISender sender) => _sender = sender;

    [HttpPost]
    public async Task<IActionResult> Create(CreateCategoryRequest request, CancellationToken ct)
    {
        var result = await _sender.Send(new CreateCategoryCommand(request.Name, request.DepartmentId), ct);
        return result.ToActionResult(this, dto => Created($"/api/categories/{dto.Id}", dto));
    }

}

public record CreateCategoryRequest(string Name, Guid DepartmentId);