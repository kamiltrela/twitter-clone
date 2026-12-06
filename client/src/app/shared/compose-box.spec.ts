import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Tweet } from '../core/models';
import { ComposeBox } from './compose-box';

describe('ComposeBox', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [ComposeBox],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
  });

  it('counts down from 280 and blocks empty or over-long tweets', () => {
    const box = TestBed.createComponent(ComposeBox).componentInstance;
    expect(box.remaining()).toBe(280);
    expect(box.canPost()).toBe(false);

    box.content.set('hello');
    expect(box.remaining()).toBe(275);
    expect(box.canPost()).toBe(true);

    box.content.set('x'.repeat(281));
    expect(box.canPost()).toBe(false);
  });

  it('posts, clears the box and emits the new tweet', () => {
    const fixture = TestBed.createComponent(ComposeBox);
    const box = fixture.componentInstance;
    const http = TestBed.inject(HttpTestingController);
    let emitted: Tweet | undefined;
    box.posted.subscribe((t) => (emitted = t));

    box.content.set('hello');
    box.submit();
    const req = http.expectOne('/api/tweets');
    expect(req.request.body).toEqual({ content: 'hello' });
    req.flush({ id: '1', content: 'hello' } as Tweet);

    expect(emitted?.id).toBe('1');
    expect(box.content()).toBe('');
    http.verify();
  });
});
