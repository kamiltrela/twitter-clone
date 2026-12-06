import { Component, inject, input } from '@angular/core';
import { AuthService } from '../core/auth.service';
import { TweetFeed } from '../core/tweet-feed';
import { TweetCard } from './tweet-card';

@Component({
  selector: 'app-tweet-list',
  imports: [TweetCard],
  template: `
    @let f = feed();
    @if (f.error(); as e) { <p class="error pad">{{ e }}</p> }
    @for (t of f.tweets(); track t.id) {
      <app-tweet-card [tweet]="t" [canDelete]="t.authorId === auth.currentUser()?.id"
                      (likeToggled)="f.toggleLike($event)" (deleted)="f.remove($event)" />
    } @empty {
      @if (!f.loading()) { <p class="muted pad">{{ emptyText() }}</p> }
    }
    @if (f.loading()) { <p class="muted pad">Loading…</p> }
    @if (f.hasMore() && !f.loading()) {
      <button type="button" class="more" (click)="f.loadMore()">Show more</button>
    }
  `,
  styles: `
    .pad { padding: 16px; }
    .more { width: 100%; padding: 16px; background: none; border: none; color: var(--accent); cursor: pointer; font: inherit; }
  `,
})
export class TweetList {
  protected readonly auth = inject(AuthService);
  readonly feed = input.required<TweetFeed>();
  readonly emptyText = input('No tweets yet.');
}
