import { Component, computed, inject, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { apiErrorMessage } from '../core/api-error';
import { TWEET_MAX_LENGTH, Tweet } from '../core/models';
import { TweetApi } from '../core/tweet-api.service';

@Component({
  selector: 'app-compose-box',
  imports: [FormsModule],
  template: `
    <form class="compose" (ngSubmit)="submit()">
      <textarea name="content" [ngModel]="content()" (ngModelChange)="content.set($event)"
                placeholder="What's happening?" rows="3" aria-label="Tweet text"></textarea>
      <div class="row">
        @if (error(); as e) { <span class="error">{{ e }}</span> }
        <span class="count" [class.over]="remaining() < 0">{{ remaining() }}</span>
        <button type="submit" class="primary" [disabled]="!canPost()">Post</button>
      </div>
    </form>
  `,
  styles: `
    .compose { padding: 12px 16px; border-bottom: 1px solid var(--border); }
    textarea { width: 100%; resize: vertical; border: none; font: inherit; font-size: 1.1rem; background: transparent; color: inherit; outline: none; }
    .row { display: flex; align-items: center; justify-content: flex-end; gap: 12px; }
    .count { color: var(--muted); }
    .count.over { color: var(--like); font-weight: 700; }
    .error { color: var(--like); margin-right: auto; }
  `,
})
export class ComposeBox {
  private readonly api = inject(TweetApi);

  readonly posted = output<Tweet>();
  readonly content = signal('');
  readonly posting = signal(false);
  readonly error = signal<string | null>(null);
  readonly remaining = computed(() => TWEET_MAX_LENGTH - this.content().length);
  readonly canPost = computed(() => !this.posting() && this.content().trim().length > 0 && this.remaining() >= 0);

  submit(): void {
    if (!this.canPost()) return;
    this.posting.set(true);
    this.error.set(null);
    this.api.post(this.content()).subscribe({
      next: (tweet) => {
        this.content.set('');
        this.posting.set(false);
        this.posted.emit(tweet);
      },
      error: (e) => {
        this.error.set(apiErrorMessage(e));
        this.posting.set(false);
      },
    });
  }
}
