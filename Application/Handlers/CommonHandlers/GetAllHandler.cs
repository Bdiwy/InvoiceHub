using Application.Common.Results;
using Application.Interfaces.Queries;
using Domain.Entites;
using MediatR;

namespace PortalPanel.Application.Handlers.CommonHandlers;

public record GetAll<TEntity>() : IRequest<Result<List<TEntity>>>
    where TEntity : BaseDomainEntity;

public class GetAllHandler<TEntity>(ICommonQueries<TEntity> repo)
    : IRequestHandler<GetAll<TEntity>, Result<List<TEntity>>>
    where TEntity : BaseDomainEntity
{
    /// <summary>Fails with a validation error when the query string asks for a search, filter or sort the entity does not allow.</summary>
    public Task<Result<List<TEntity>>> Handle(GetAll<TEntity> request, CancellationToken cancellationToken)
        => repo.GetAllByQueryEngineAsync(cancellationToken);
}
