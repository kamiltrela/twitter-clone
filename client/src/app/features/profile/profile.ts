import { DatePipe } from '@angular/common';
import { Component, DestroyRef, effect, inject, input, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { apiErrorMessage } from '../../core/api-error';
import { UserProfile } from '../../core/models';
import { TweetApi, UserApi } from '../../core/tweet-api.service';
import { TweetFeed } from '../../core/tweet-feed';
import { TweetList } from '../../shared/tweet-list';

@Component({
  selector: 'app-profile',
  imports: [DatePipe, TweetList],
  template: `
    @if (profile(); as p) {
      <section class="profile">
        <div class="top">
          <div>
            <h1>{{ p.displayName }}</h1>
            <p class="muted">&#64;{{ p.username }}</p>
          </div>
          @if (!p.isMe) {
            <button type="button" [class.primary]="!p.isFollowedByMe" (click)="toggleFollow(p)" [disabled]="busy()">
              {{ p.isFollowedByMe ? 'Unfollow' : 'Follow' }}
            </button>
          }
        </div>
        @if (p.bio) { <p>{{ p.bio }}</p> }
        <p class="muted">Joined {{ p.createdAt | date: 'MMMM y' }}</p>
        <p><strong>{{ p.followingCount }}</strong> <span class="muted">Following</span>
           &nbsp; <strong>{{ p.followersCount }}</strong> <span class="muted">Followers</span></p>
      </section>
      <app-tweet-list [feed]="feed" />
    } @else if (error(); as e) {
      <p class="error pad">{{ e }}</p>
    } @else {
      <p class="muted pad">Loading…</p>
    }
  `,
  styles: `
    .profile { padding: 16px; border-bottom: 1px solid var(--border); }
    .top { display: flex; justify-content: space-between; align-items: flex-start; }
    h1 { margin: 0; font-size: 1.4rem; }
    .pad { padding: 16px; }
  `,
})
export class Profile {
  private readonly users = inject(UserApi);
  private readonly tweets = inject(TweetApi);
  private readonly destroyRef = inject(DestroyRef);

  /** Bound from the :username route parameter. */
  readonly username = input.required<string>();
  readonly profile = signal<UserProfile | null>(null);
  readonly error = signal<string | null>(null);
  readonly busy = signal(false);
  readonly feed = new TweetFeed((cursor) => this.tweets.userTweets(this.username(), cursor));

  constructor() {
    // Reload whenever the route moves to another user.
    effect(() => this.load(this.username()));
  }

  toggleFollow(p: UserProfile): void {
    this.busy.set(true);
    const request = p.isFollowedByMe ? this.users.unfollow(p.username) : this.users.follow(p.username);
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        const delta = p.isFollowedByMe ? -1 : 1;
        this.profile.set({ ...p, isFollowedByMe: !p.isFollowedByMe, followersCount: p.followersCount + delta });
        this.busy.set(false);
      },
      error: (e) => {
        this.error.set(apiErrorMessage(e));
        this.busy.set(false);
      },
    });
  }

  private load(username: string): void {
    this.profile.set(null);
    this.error.set(null);
    this.users
      .profile(username)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (p) => {
          this.profile.set(p);
          this.feed.reload();
        },
        error: (e) => this.error.set(apiErrorMessage(e)),
      });
  }
}
