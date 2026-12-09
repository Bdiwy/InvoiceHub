using Application.Common.Results;
using Application.Interfaces.Queries;
using Domain.Entites;
using MediatR;
using Application.Requests.DTOs;

namespace PortalPanel.Application.Handlers.CommonHandlers;

public record CreateRequest<TEntity>(TEntity Entity) : IRequest<Result<ResponseDto<TEntity>>>
    where TEntity : BaseDomainEntity;

public class CreateHandler<TEntity>(ICommonCommands<TEntity> entityRepo)
    : IRequestHandler<CreateRequest<TEntity>, Result<ResponseDto<TEntity>>>
    where TEntity : BaseDomainEntity
{
    public async Task<Result<ResponseDto<TEntity>>> Handle(
        CreateRequest<TEntity> request,
        CancellationToken cancellationToken)
    {
        // The client must not choose the Id, tenant, audit or soft-delete fields.
        EntityWriteGuard.PrepareForCreate(request.Entity);

        var saved = await entityRepo.SaveMeAsync(request.Entity, cancellationToken);
        if (saved.IsFailure)
            return saved.Error!;

        return new ResponseDto<TEntity>(request.Entity);
    }
}
