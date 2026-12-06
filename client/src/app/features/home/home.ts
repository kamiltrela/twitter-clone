import { Component, OnInit, inject } from '@angular/core';
import { TweetApi } from '../../core/tweet-api.service';
import { TweetFeed } from '../../core/tweet-feed';
import { ComposeBox } from '../../shared/compose-box';
import { TweetList } from '../../shared/tweet-list';

@Component({
  selector: 'app-home',
  imports: [ComposeBox, TweetList],
  template: `
    <h1 class="page-title">Home</h1>
    <app-compose-box (posted)="feed.prepend($event)" />
    <app-tweet-list [feed]="feed" emptyText="Your timeline is empty. Post something, or follow people to see their tweets." />
  `,
})
export class Home implements OnInit {
  private readonly api = inject(TweetApi);
  readonly feed = new TweetFeed((cursor) => this.api.homeTimeline(cursor));

  ngOnInit(): void {
    this.feed.reload();
  }
}
