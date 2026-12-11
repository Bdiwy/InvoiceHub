using Application.Common.Results;
using Application.Interfaces.Queries;
using Application.Localization;
using Application.Requests.DTOs;
using Domain.Entites;
using Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Localization;

namespace PortalPanel.Application.Handlers.CommonHandlers;

public record UpdateRequest<TEntity>(Guid Id, TEntity Entity) : IRequest<Result<ResponseDto<TEntity>>>
    where TEntity : BaseDomainEntity;

public class UpdateHandler<TEntity>(ICommonQueries<TEntity> queries, ICommonCommands<TEntity> commands, IStringLocalizer localizer)
    : IRequestHandler<UpdateRequest<TEntity>, Result<ResponseDto<TEntity>>>
    where TEntity : BaseDomainEntity
{
    public async Task<Result<ResponseDto<TEntity>>> Handle(
        UpdateRequest<TEntity> request,
        CancellationToken cancellationToken)
    {
        // Tenant and soft-delete query filters apply here, so entities from another
        // tenant or already deleted are reported as not found.
        var existing = await queries.GetEntityByIdAsync(e => e.Id == request.Id, cancellationToken);
        if (existing is null)
            return localizer.NotFound<TEntity>();

        // Shared rows (e.g. the platform owner roles) are visible to every tenant, but no tenant may change them.
        if (existing is ISharedTenantEntity { IsShared: true })
            return localizer.SharedReadOnly<TEntity>();

        var entity = request.Entity;

        // The client must not change identity, ownership or audit fields.
        EntityWriteGuard.PrepareForUpdate(entity, existing);

        var saved = await commands.UpdateAsync(entity, request.Id, cancellationToken);
        if (saved.IsFailure)
            return saved.Error!;

        return new ResponseDto<TEntity>(entity);
    }
}
