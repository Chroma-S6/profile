using Common;
using Profile.Data.DbContext;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Profile.Data.Extensions;

public static class IServiceCollectionExtension
{
    public static IServiceCollection AddData(this IServiceCollection collection, IConfiguration configuration, bool isDevelopment)
    {
        // collection.AddTransient<IPostRepository, PostRepository>();
        collection.Configure<PostgresOptions>(configuration.GetSection(PostgresOptions.Key));

        collection.AddMassTransit(x =>
        {
            // x.AddConsumer<PostCreatedConsumer>();
            x.UsingRabbitMq((context, cfg) => cfg.ConfigureEndpoints(context));
        });

        return collection.AddDbContext<ApplicationDbContext>();
    }
}