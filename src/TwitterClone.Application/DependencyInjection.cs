using Microsoft.Extensions.DependencyInjection;
using TwitterClone.Application.Auth;
using TwitterClone.Application.Timeline;
using TwitterClone.Application.Tweets;
using TwitterClone.Application.Users;

namespace TwitterClone.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IFollowService, FollowService>();
        services.AddScoped<ITweetService, TweetService>();
        services.AddScoped<ILikeService, LikeService>();
        services.AddScoped<ITimelineService, TimelineService>();
        services.AddScoped<ITweetPageAssembler, TweetPageAssembler>();
        return services;
    }
}
