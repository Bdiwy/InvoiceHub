using Application.Common.Results;
using Application.Interfaces.Queries;
using Application.Localization;
using Domain.Entites;
using MediatR;
using Microsoft.Extensions.Localization;

namespace PortalPanel.Application.Handlers.CommonHandlers;

/// <summary>
/// Soft-deletes an entity: <c>ApplicationDbContext.SaveChangesAsync</c> turns the
/// removal into setting <c>DeletedAt</c>/<c>DeletedById</c>.
/// Fails with a not-found error when no entity with that Id exists.
/// </summary>
public record DeleteRequest<TEntity>(Guid Id) : IRequest<Result>
    where TEntity : BaseDomainEntity;

public class DeleteHandler<TEntity>(ICommonQueries<TEntity> queries, ICommonCommands<TEntity> commands, IStringLocalizer localizer)
    : IRequestHandler<DeleteRequest<TEntity>, Result>
    where TEntity : BaseDomainEntity
{
    public async Task<Result> Handle(DeleteRequest<TEntity> request, CancellationToken cancellationToken)
    {
        var entity = await queries.GetEntityByIdAsync(e => e.Id == request.Id, cancellationToken);
        if (entity is null)
            return localizer.NotFound<TEntity>();

        await commands.DeleteAsync(entity, cancellationToken);
        return Result.Success();
    }
}
