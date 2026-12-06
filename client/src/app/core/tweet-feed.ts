import { DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable } from 'rxjs';
import { apiErrorMessage } from './api-error';
import { CursorPage, Tweet } from './models';
import { TweetApi } from './tweet-api.service';

/**
 * State for a paged list of tweets (home timeline or a profile), shared by the pages that show one.
 * Create it in a component's injection context.
 */
export class TweetFeed {
  private readonly api = inject(TweetApi);
  private readonly destroyRef = inject(DestroyRef);
  private cursor: string | null = null;

  readonly tweets = signal<Tweet[]>([]);
  readonly loading = signal(false);
  readonly hasMore = signal(false);
  readonly error = signal<string | null>(null);

  constructor(private readonly fetchPage: (cursor: string | null) => Observable<CursorPage<Tweet>>) {}

  reload(): void {
    this.cursor = null;
    this.tweets.set([]);
    this.loadMore();
  }

  loadMore(): void {
    if (this.loading()) return;
    this.loading.set(true);
    this.error.set(null);
    this.fetchPage(this.cursor)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (page) => {
          this.tweets.update((t) => [...t, ...page.items]);
          this.cursor = page.nextCursor;
          this.hasMore.set(page.nextCursor !== null);
          this.loading.set(false);
        },
        error: (e) => {
          this.error.set(apiErrorMessage(e));
          this.loading.set(false);
        },
      });
  }

  prepend(tweet: Tweet): void {
    this.tweets.update((t) => [tweet, ...t]);
  }

  replace(tweet: Tweet): void {
    this.tweets.update((t) => t.map((x) => (x.id === tweet.id ? tweet : x)));
  }

  toggleLike(tweet: Tweet): void {
    const request = tweet.likedByMe ? this.api.unlike(tweet.id) : this.api.like(tweet.id);
    // Optimistic update; the server's answer then replaces it.
    this.replace({ ...tweet, likedByMe: !tweet.likedByMe, likeCount: tweet.likeCount + (tweet.likedByMe ? -1 : 1) });
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (t) => this.replace(t),
      error: (e) => {
        this.replace(tweet);
        this.error.set(apiErrorMessage(e));
      },
    });
  }

  remove(tweet: Tweet): void {
    this.api
      .delete(tweet.id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.tweets.update((t) => t.filter((x) => x.id !== tweet.id)),
        error: (e) => this.error.set(apiErrorMessage(e)),
      });
  }
}
