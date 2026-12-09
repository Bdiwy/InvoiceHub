using Application.Common.Results;
using Application.Interfaces.Queries;
using Application.Localization;
using Application.Requests.DTOs;
using Domain.Entites;
using MediatR;
using Microsoft.Extensions.Localization;

namespace PortalPanel.Application.Handlers.CommonHandlers;

public record GetTEntityByIdRequest<TEntity>(Guid Id) : IRequest<Result<ResponseDto<TEntity>>>
    where TEntity : BaseDomainEntity;

public class GetTEntityByIdHandler<TEntity>(ICommonQueries<TEntity> repo, IStringLocalizer localizer)
    : IRequestHandler<GetTEntityByIdRequest<TEntity>, Result<ResponseDto<TEntity>>>
    where TEntity : BaseDomainEntity
{
    public async Task<Result<ResponseDto<TEntity>>> Handle(
        GetTEntityByIdRequest<TEntity> request,
        CancellationToken cancellationToken)
    {
        var entity = await repo.GetEntityByIdAsync(c => c.Id == request.Id, cancellationToken);
        if (entity is null)
            return localizer.NotFound<TEntity>();

        return new ResponseDto<TEntity>(entity);
    }
}
