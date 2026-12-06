using TwitterClone.Application.Common;
using TwitterClone.Application.Tweets;

namespace TwitterClone.Application.Tests;

public class TweetAndLikeTests
{
    [Fact]
    public async Task Post_stores_tweet_with_author_snapshot()
    {
        var app = new TestApp();
        var alice = await app.RegisterAsync("alice");

        var result = await app.Tweets.PostAsync(alice, new PostTweetRequest("  hello world  "));

        Assert.True(result.IsSuccess);
        Assert.Equal("hello world", result.Value.Content);
        Assert.Equal("alice", result.Value.AuthorUsername);
        Assert.Single(app.Store.Tweets);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Post_rejects_empty_content(string content)
    {
        var app = new TestApp();
        var alice = await app.RegisterAsync("alice");
        var result = await app.Tweets.PostAsync(alice, new PostTweetRequest(content));
        Assert.Equal(ErrorType.Validation, result.Error?.Type);
    }

    [Fact]
    public async Task Post_rejects_content_over_280_characters()
    {
        var app = new TestApp();
        var alice = await app.RegisterAsync("alice");

        Assert.True((await app.Tweets.PostAsync(alice, new(new string('a', 280)))).IsSuccess);
        Assert.Equal(ErrorType.Validation, (await app.Tweets.PostAsync(alice, new(new string('a', 281)))).Error?.Type);
    }

    [Fact]
    public async Task Like_is_idempotent_and_unlike_reverses_it()
    {
        var app = new TestApp();
        var alice = await app.RegisterAsync("alice");
        var bob = await app.RegisterAsync("bob");
        var tweet = (await app.Tweets.PostAsync(bob, new("hi"))).Value;

        await app.Likes.LikeAsync(tweet.Id, alice);
        var again = await app.Likes.LikeAsync(tweet.Id, alice);

        Assert.Equal(1, again.Value.LikeCount);
        Assert.True(again.Value.LikedByMe);
        Assert.Single(app.Store.Likes);

        var unliked = await app.Likes.UnlikeAsync(tweet.Id, alice);
        Assert.Equal(0, unliked.Value.LikeCount);
        Assert.False(unliked.Value.LikedByMe);
        Assert.Empty(app.Store.Likes);
    }

    [Fact]
    public async Task Like_unknown_tweet_is_not_found()
    {
        var app = new TestApp();
        var alice = await app.RegisterAsync("alice");
        var result = await app.Likes.LikeAsync(Guid.NewGuid(), alice);
        Assert.Equal(ErrorType.NotFound, result.Error?.Type);
    }

    [Fact]
    public async Task Only_the_author_can_delete_and_likes_go_with_the_tweet()
    {
        var app = new TestApp();
        var alice = await app.RegisterAsync("alice");
        var bob = await app.RegisterAsync("bob");
        var tweet = (await app.Tweets.PostAsync(bob, new("hi"))).Value;
        await app.Likes.LikeAsync(tweet.Id, alice);

        Assert.Equal(ErrorType.Forbidden, (await app.Tweets.DeleteAsync(tweet.Id, alice)).Error?.Type);
        Assert.True((await app.Tweets.DeleteAsync(tweet.Id, bob)).IsSuccess);
        Assert.Empty(app.Store.Tweets);
        Assert.Empty(app.Store.Likes);
    }
}
