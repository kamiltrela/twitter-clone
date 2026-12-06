# Chirp: a Twitter clone in .NET and Angular

ASP.NET Core (.NET 10 LTS) API built with Clean Architecture, and an Angular 22 client.
EF Core talks to two stores: **SQLite** for users and the follow graph, **MongoDB** for tweets and likes.

![Home timeline](docs/home.png)

## Features (v1)

- Sign up and sign in (JWT bearer tokens, PBKDF2 password hashing)
- Post tweets (up to 280 characters) and delete your own
- Follow and unfollow people; profiles show follower and following counts
- Home timeline: your tweets plus those of people you follow, newest first, with cursor paging
- Like and unlike tweets

## Solution layout

```
src/
  TwitterClone.Domain          Entities and invariants (User, Follow, Tweet, Like). No dependencies.
  TwitterClone.Application     Use cases (AuthService, TweetService, LikeService, FollowService,
                               UserService, TimelineService), DTOs, Result type, and the ports
                               they need (repositories, unit of work, password hasher, tokens).
  TwitterClone.Infrastructure  EF Core implementations of those ports:
                               SocialGraphDbContext (SQLite) and TweetsDbContext (MongoDB provider),
                               repositories, migrations, JWT and password hashing.
  TwitterClone.Api             ASP.NET Core controllers, JWT auth, CORS, ProblemDetails.
tests/
  TwitterClone.Application.Tests  xUnit tests of the use cases against in-memory fakes.
client/                        Angular app (standalone components, signals, lazy routes).
```

Dependencies point inward only: Api → Infrastructure → Application → Domain.
Application owns the interfaces; Infrastructure implements them (dependency inversion),
so either store can be swapped without touching the use cases.

### Why two databases

| Data            | Store   | Reason                                                        |
|-----------------|---------|---------------------------------------------------------------|
| Users, follows  | SQLite  | Relational: unique usernames and emails, foreign keys, counts |
| Tweets, likes   | MongoDB | Append-heavy documents, queried by author and time            |

Tweets store a snapshot of the author's username and display name, since MongoDB can't join to
SQLite. The home timeline is built on read: follow IDs come from SQLite, then one MongoDB
query fetches tweets by those authors.

The two stores can't share a transaction. `IUnitOfWork` saves each store's changes separately;
no current use case writes to both at once.

## Running locally

Prerequisites: .NET 10 SDK, Node 22+, and MongoDB (Docker is easiest).

```bash
# 1. MongoDB
docker compose up -d

# 2. API on http://localhost:5000 (applies SQLite migrations and creates Mongo indexes on startup)
dotnet run --project src/TwitterClone.Api --launch-profile http

# 3. Client on http://localhost:4200 (proxies /api to the API)
cd client
npm install
npm start
```

The MongoDB EF Core provider normally wraps `SaveChanges` in a transaction, which needs a replica
set. `TweetsDbContext` turns that off so a plain standalone `mongod` works.

### Configuration

`src/TwitterClone.Api/appsettings.json`:

- `ConnectionStrings:Sqlite`, `ConnectionStrings:Mongo`, `Mongo:Database`
- `Jwt:SigningKey`: at least 32 bytes. Development has a placeholder in
  `appsettings.Development.json`; set a real one through an environment variable
  (`Jwt__SigningKey`) or user secrets anywhere else.
- `Cors:Origins`: allowed client origins.

## Tests

```bash
dotnet test                      # backend use-case tests
cd client && npx ng test --watch=false   # client tests (Vitest)
```

## API

| Method | Route                              | Auth | Description                    |
|--------|------------------------------------|------|--------------------------------|
| POST   | /api/auth/register                 |      | Create account, returns token  |
| POST   | /api/auth/login                    |      | Sign in, returns token         |
| GET    | /api/me                            | yes  | Your profile                   |
| PUT    | /api/me                            | yes  | Update display name and bio    |
| GET    | /api/timeline/home?cursor=         | yes  | Home timeline                  |
| POST   | /api/tweets                        | yes  | Post a tweet                   |
| GET    | /api/tweets/{id}                   |      | One tweet                      |
| DELETE | /api/tweets/{id}                   | yes  | Delete your tweet              |
| POST   | /api/tweets/{id}/like              | yes  | Like                           |
| DELETE | /api/tweets/{id}/like              | yes  | Unlike                         |
| GET    | /api/users/{username}              |      | Profile                        |
| GET    | /api/users/{username}/tweets       |      | A user's tweets                |
| POST   | /api/users/{username}/follow       | yes  | Follow                         |
| DELETE | /api/users/{username}/follow       | yes  | Unfollow                       |

Errors come back as RFC 7807 problem details.

## Next steps

Replies and threads, retweets and quotes, image uploads, search and hashtags,
notifications, and integration tests against real SQLite and MongoDB (Testcontainers).
