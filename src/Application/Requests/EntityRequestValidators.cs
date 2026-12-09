using Application.Localization;
using Domain.Entites;
using FluentValidation;
using Microsoft.Extensions.Localization;
using PortalPanel.Application.Handlers.CommonHandlers;

namespace PortalPanel.Application.Requests;

/// <summary>
/// Write one <c>AbstractValidator&lt;X&gt;</c> for an entity and it runs for both
/// <see cref="CreateRequest{TEntity}"/> and <see cref="UpdateRequest{TEntity}"/>.
/// The entity validator's failures keep their own property names ("Name", not "Entity.Name"),
/// so the response's <c>errors</c> are keyed by field.
/// Closed for every entity in <c>Application/DependencyInjection.cs</c>.
/// </summary>
public abstract class EntityRequestValidator<TRequest, TEntity> : AbstractValidator<TRequest>
    where TEntity : BaseDomainEntity
{
    protected EntityRequestValidator(
        Func<TRequest, TEntity?> getEntity,
        IEnumerable<IValidator<TEntity>> entityValidators,
        IStringLocalizer localizer)
    {
        var validators = entityValidators.ToArray();

        RuleFor(request => getEntity(request))
            .NotNull()
            .OverridePropertyName("Body")
            .WithMessage(_ => localizer[MessageKeys.Common.InvalidRequest]);

        if (validators.Length == 0)
            return;

        RuleFor(request => getEntity(request))
            // Needed because the rule targets a lambda, not a property; the failures added below keep their own names.
            .Configure(rule => rule.PropertyName = "Body")
            .CustomAsync(async (entity, context, ct) =>
            {
                if (entity is null)
                    return; // reported by the NotNull rule above

                foreach (var validator in validators)
                {
                    var result = await validator.ValidateAsync(entity, ct);
                    foreach (var failure in result.Errors)
                        context.AddFailure(failure);
                }
            });
    }
}

public sealed class CreateRequestValidator<TEntity>(
    IEnumerable<IValidator<TEntity>> entityValidators,
    IStringLocalizer localizer)
    : EntityRequestValidator<CreateRequest<TEntity>, TEntity>(r => r.Entity, entityValidators, localizer)
    where TEntity : BaseDomainEntity;

public sealed class UpdateRequestValidator<TEntity>(
    IEnumerable<IValidator<TEntity>> entityValidators,
    IStringLocalizer localizer)
    : EntityRequestValidator<UpdateRequest<TEntity>, TEntity>(r => r.Entity, entityValidators, localizer)
    where TEntity : BaseDomainEntity;
