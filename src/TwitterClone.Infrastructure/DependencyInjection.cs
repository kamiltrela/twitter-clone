using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using TwitterClone.Application.Abstractions.Persistence;
using TwitterClone.Application.Abstractions.Security;
using TwitterClone.Infrastructure.Persistence;
using TwitterClone.Infrastructure.Persistence.Mongo;
using TwitterClone.Infrastructure.Persistence.Repositories;
using TwitterClone.Infrastructure.Persistence.Sqlite;
using TwitterClone.Infrastructure.Security;

namespace TwitterClone.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var sqlite = configuration.GetConnectionString("Sqlite")
            ?? throw new InvalidOperationException("ConnectionStrings:Sqlite is missing.");
        var mongo = configuration.GetConnectionString("Mongo")
            ?? throw new InvalidOperationException("ConnectionStrings:Mongo is missing.");
        var mongoDatabase = configuration["Mongo:Database"] ?? "twitter_clone";

        RegisterGuidSerializer();

        services.AddDbContext<SocialGraphDbContext>(o => o.UseSqlite(sqlite));
        services.AddDbContext<TweetsDbContext>(o => o.UseMongoDB(mongo, mongoDatabase));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IFollowRepository, FollowRepository>();
        services.AddScoped<ITweetRepository, TweetRepository>();
        services.AddScoped<ILikeRepository, LikeRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(o => Encoding.UTF8.GetByteCount(o.SigningKey) >= 32, "Jwt:SigningKey must be at least 32 bytes.")
            .ValidateOnStart();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        return services;
    }

    /// <summary>Applies SQLite migrations and creates MongoDB collections and indexes.</summary>
    public static async Task InitializeDatabasesAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<SocialGraphDbContext>().Database.MigrateAsync(ct);
        await scope.ServiceProvider.GetRequiredService<TweetsDbContext>().Database.EnsureCreatedAsync(ct);
    }

    private static int _guidSerializerRegistered;

    // Store Guids as standard UUID binary (subtype 4) in MongoDB.
    private static void RegisterGuidSerializer()
    {
        if (Interlocked.Exchange(ref _guidSerializerRegistered, 1) == 0)
            BsonSerializer.TryRegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
    }
}
