import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CursorPage, Tweet, UserProfile } from './models';

@Injectable({ providedIn: 'root' })
export class TweetApi {
  private readonly http = inject(HttpClient);

  post(content: string): Observable<Tweet> {
    return this.http.post<Tweet>('/api/tweets', { content });
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`/api/tweets/${id}`);
  }

  like(id: string): Observable<Tweet> {
    return this.http.post<Tweet>(`/api/tweets/${id}/like`, null);
  }

  unlike(id: string): Observable<Tweet> {
    return this.http.delete<Tweet>(`/api/tweets/${id}/like`);
  }

  homeTimeline(cursor?: string | null): Observable<CursorPage<Tweet>> {
    return this.http.get<CursorPage<Tweet>>('/api/timeline/home', { params: cursorParams(cursor) });
  }

  userTweets(username: string, cursor?: string | null): Observable<CursorPage<Tweet>> {
    return this.http.get<CursorPage<Tweet>>(`/api/users/${encodeURIComponent(username)}/tweets`, {
      params: cursorParams(cursor),
    });
  }
}

@Injectable({ providedIn: 'root' })
export class UserApi {
  private readonly http = inject(HttpClient);

  profile(username: string): Observable<UserProfile> {
    return this.http.get<UserProfile>(`/api/users/${encodeURIComponent(username)}`);
  }

  follow(username: string): Observable<void> {
    return this.http.post<void>(`/api/users/${encodeURIComponent(username)}/follow`, null);
  }

  unfollow(username: string): Observable<void> {
    return this.http.delete<void>(`/api/users/${encodeURIComponent(username)}/follow`);
  }
}

function cursorParams(cursor?: string | null): HttpParams {
  return cursor ? new HttpParams().set('cursor', cursor) : new HttpParams();
}
