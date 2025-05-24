using Common.Validation;
using FluentValidation;
using Profile.UseCases.Common;
using Microsoft.Extensions.DependencyInjection;
using Profile.UseCases.Features.GetInteractionById;

namespace Profile.UseCases.Extensions;

public static class IServiceCollectionExtension
{
    public static IServiceCollection AddLogic(this IServiceCollection collection)
    {
        collection.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssemblyContaining<GetProfileByIdHandler>();
            configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        collection.AddValidatorsFromAssemblyContaining<GetProfileResponse>();
        return collection;
    }
}