using Api.Helpers;
using Api.Results;
using PortalPanel.Application.Handlers.CommonHandlers;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Infrastructure.Queries.QueryBuilderEngine;
using Domain.Entites;
using Application.Requests.DTOs;
namespace PortalPanel.Api.Controllers;

/// <summary>
/// Generic CRUD endpoints for any <see cref="BaseDomainEntity"/>.
/// Subclass with <c>[ApiController] [Route("api/...")]</c> to expose them:
/// GET /, GET /{id}, POST /, PUT /{id}, DELETE /{id}.
/// Failures come back from the handlers as Result errors and are returned as ApiErrorResponse.
/// </summary>
public class BaseController<TEntity> : ControllerBase
    where TEntity : BaseDomainEntity
{
    protected IMediator mediator =>
        HttpContext.RequestServices.GetRequiredService<IMediator>();

    protected QueryOptions options =>
        HttpContext.RequestServices.GetRequiredService<QueryOptions>();

    [HttpGet]
    public virtual async Task<ActionResult<PaginatedResult<Dictionary<string, object?>>>> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAll<TEntity>(), ct);
        // Same shape as GetById: only [IncludeInResponse] properties, never tenant ids or navigations.
        return result.ToActionResult(items => Ok(new PaginatedResult<Dictionary<string, object?>>(
            items.Select(item => new ResponseDto<TEntity>(item).Data), options)));
    }

    [HttpGet("{id:guid}")]
    public virtual async Task<ActionResult<ResponseDto<TEntity>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetTEntityByIdRequest<TEntity>(id), ct);
        return result.ToActionResult();
    }

    [HttpPost]
    public virtual async Task<ActionResult<ResponseDto<TEntity>>> Create([FromBody] TEntity entity, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateRequest<TEntity>(entity), ct);
        return result.ToActionResult(dto => CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto));
    }

    [HttpPut("{id:guid}")]
    public virtual async Task<ActionResult<ResponseDto<TEntity>>> Update(Guid id, [FromBody] TEntity entity, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateRequest<TEntity>(id, entity), ct);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public virtual async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteRequest<TEntity>(id), ct);
        return result.ToActionResult(NoContent);
    }
}
