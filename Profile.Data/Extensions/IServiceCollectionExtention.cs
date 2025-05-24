using Common;
using Common.Authentication;
using Profile.Data.DbContext;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Profile.Data.Repositories;
using Profile.Domain.Repositories.Interfaces;

namespace Profile.Data.Extensions;

public static class IServiceCollectionExtension
{
    public static IServiceCollection AddData(this IServiceCollection collection, IConfiguration configuration, bool isDevelopment)
    {
        // collection.AddTransient<IPostRepository, PostRepository>();
        collection.Configure<PostgresOptions>(configuration.GetSection(PostgresOptions.Key));
        collection.Configure<AuthenticationOptions>(configuration.GetSection(AuthenticationOptions.Key));

        collection.AddMassTransit(x =>
        {
            // x.AddConsumer<PostCreatedConsumer>();
            x.UsingRabbitMq((context, cfg) => cfg.ConfigureEndpoints(context));
        });

        collection.AddTransient<IUserRepository, UserRepository>();

        return collection.AddDbContext<ApplicationDbContext>();
    }
}