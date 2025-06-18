using Common;
using Common.Authentication;
using Common.Messaging;
using Profile.Data.DbContext;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Profile.Data.Consumers;
using Profile.Data.Repositories;
using Profile.Domain.Repositories.Interfaces;

namespace Profile.Data.Extensions;

public static class IServiceCollectionExtension
{
    public static IServiceCollection AddData(this IServiceCollection collection, IConfiguration configuration, bool isDevelopment)
    {
        collection.Configure<PostgresOptions>(configuration.GetSection(PostgresOptions.Key));
        collection.Configure<AuthenticationOptions>(configuration.GetSection(AuthenticationOptions.Key));

        collection.AddMessaging(configuration, x =>
        {
            x.AddConfigureEndpointsCallback((_, _, cfg) => { cfg.UseMessageRetry(r => r.Immediate(5)); });
            x.AddConsumer<ProfileUserConsumer>();
        });

        collection.AddTransient<IUserRepository, UserRepository>();

        return collection.AddDbContext<ApplicationDbContext>();
    }
}