using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace JobClick.Api.Controllers;

/// <summary>
/// Base for all v1 API controllers: provides the <see cref="Mediator"/> accessor
/// and roots every controller under <c>/api/v1</c>.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    private ISender? _mediator;
    protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();
}
