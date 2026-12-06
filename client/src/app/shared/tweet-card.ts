import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Tweet } from '../core/models';
import { RelativeTimePipe } from './relative-time.pipe';

@Component({
  selector: 'app-tweet-card',
  imports: [RouterLink, RelativeTimePipe],
  template: `
    @let t = tweet();
    <article class="tweet">
      <div class="avatar" aria-hidden="true">{{ t.authorDisplayName.charAt(0).toUpperCase() }}</div>
      <div class="body">
        <header>
          <a [routerLink]="['/u', t.authorUsername]" class="name">{{ t.authorDisplayName }}</a>
          <span class="muted">&#64;{{ t.authorUsername }} · <time [attr.datetime]="t.createdAt" [title]="t.createdAt">{{ t.createdAt | relativeTime }}</time></span>
        </header>
        <p class="content">{{ t.content }}</p>
        <footer>
          <button type="button" class="like" [class.liked]="t.likedByMe" (click)="likeToggled.emit(t)"
                  [attr.aria-pressed]="t.likedByMe" [attr.aria-label]="t.likedByMe ? 'Unlike' : 'Like'">
            <span aria-hidden="true">{{ t.likedByMe ? '♥' : '♡' }}</span> {{ t.likeCount }}
          </button>
          @if (canDelete()) {
            <button type="button" class="link danger" (click)="deleted.emit(t)">Delete</button>
          }
        </footer>
      </div>
    </article>
  `,
  styles: `
    .tweet { display: flex; gap: 12px; padding: 12px 16px; border-bottom: 1px solid var(--border); }
    .avatar { flex: none; width: 40px; height: 40px; border-radius: 50%; background: var(--accent); color: #fff;
              display: grid; place-items: center; font-weight: 700; }
    .body { flex: 1; min-width: 0; }
    header { display: flex; gap: 6px; flex-wrap: wrap; align-items: baseline; }
    .name { font-weight: 700; color: inherit; }
    .content { margin: 4px 0 8px; white-space: pre-wrap; overflow-wrap: anywhere; }
    footer { display: flex; gap: 16px; }
    .like { background: none; border: none; color: var(--muted); cursor: pointer; padding: 0; font: inherit; }
    .like.liked { color: var(--like); }
  `,
})
export class TweetCard {
  readonly tweet = input.required<Tweet>();
  readonly canDelete = input(false);
  readonly likeToggled = output<Tweet>();
  readonly deleted = output<Tweet>();
}
