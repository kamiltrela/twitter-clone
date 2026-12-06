using TwitterClone.Application.Common;

namespace TwitterClone.Application.Tests;

public class FollowAndTimelineTests
{
    [Fact]
    public async Task Cannot_follow_yourself()
    {
        var app = new TestApp();
        var alice = await app.RegisterAsync("alice");
        var result = await app.Follows.FollowAsync(alice, "alice");
        Assert.Equal(ErrorType.Validation, result.Error?.Type);
    }

    [Fact]
    public async Task Follow_is_idempotent_and_updates_profile_counts()
    {
        var app = new TestApp();
        var alice = await app.RegisterAsync("alice");
        await app.RegisterAsync("bob");

        await app.Follows.FollowAsync(alice, "bob");
        await app.Follows.FollowAsync(alice, "bob");

        var bob = (await app.Users.GetProfileAsync("bob", alice)).Value;
        Assert.Equal(1, bob.FollowersCount);
        Assert.True(bob.IsFollowedByMe);

        await app.Follows.UnfollowAsync(alice, "bob");
        bob = (await app.Users.GetProfileAsync("bob", alice)).Value;
        Assert.Equal(0, bob.FollowersCount);
        Assert.False(bob.IsFollowedByMe);
    }

    [Fact]
    public async Task Follow_unknown_user_is_not_found()
    {
        var app = new TestApp();
        var alice = await app.RegisterAsync("alice");
        Assert.Equal(ErrorType.NotFound, (await app.Follows.FollowAsync(alice, "ghost")).Error?.Type);
    }

    [Fact]
    public async Task Home_timeline_has_own_and_followed_tweets_newest_first()
    {
        var app = new TestApp();
        var alice = await app.RegisterAsync("alice");
        var bob = await app.RegisterAsync("bob");
        var carol = await app.RegisterAsync("carol");
        await app.Follows.FollowAsync(alice, "bob");

        await app.Tweets.PostAsync(bob, new("bob 1"));
        await app.Tweets.PostAsync(carol, new("carol 1")); // not followed
        await app.Tweets.PostAsync(alice, new("alice 1"));
        await app.Tweets.PostAsync(bob, new("bob 2"));

        var page = (await app.Timeline.GetHomeAsync(alice, null, null)).Value;

        Assert.Equal(["bob 2", "alice 1", "bob 1"], page.Items.Select(t => t.Content));
        Assert.Null(page.NextCursor);
    }

    [Fact]
    public async Task Home_timeline_pages_with_a_cursor()
    {
        var app = new TestApp();
        var alice = await app.RegisterAsync("alice");
        for (var i = 1; i <= 5; i++) await app.Tweets.PostAsync(alice, new($"t{i}"));

        var first = (await app.Timeline.GetHomeAsync(alice, null, 2)).Value;
        var second = (await app.Timeline.GetHomeAsync(alice, first.NextCursor, 2)).Value;
        var third = (await app.Timeline.GetHomeAsync(alice, second.NextCursor, 2)).Value;

        Assert.Equal(["t5", "t4"], first.Items.Select(t => t.Content));
        Assert.Equal(["t3", "t2"], second.Items.Select(t => t.Content));
        Assert.Equal(["t1"], third.Items.Select(t => t.Content));
        Assert.Null(third.NextCursor);
    }
}
