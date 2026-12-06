import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from './core/auth.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <div class="shell">
      <nav>
        <a routerLink="/" class="brand" aria-label="Home">◆ Chirp</a>
        @if (auth.currentUser(); as me) {
          <a routerLink="/" routerLinkActive="active" [routerLinkActiveOptions]="{ exact: true }">Home</a>
          <a [routerLink]="['/u', me.username]" routerLinkActive="active">Profile</a>
          <button type="button" class="link" (click)="auth.logout()">Sign out &#64;{{ me.username }}</button>
        } @else {
          <a routerLink="/login" routerLinkActive="active">Sign in</a>
          <a routerLink="/register" routerLinkActive="active">Sign up</a>
        }
      </nav>
      <main><router-outlet /></main>
    </div>
  `,
  styles: `
    .shell { display: grid; grid-template-columns: 220px minmax(0, 600px); justify-content: center; min-height: 100vh; }
    nav { display: flex; flex-direction: column; gap: 4px; padding: 16px; position: sticky; top: 0; height: 100vh; box-sizing: border-box; }
    nav a, nav .link { padding: 10px 12px; border-radius: 999px; color: inherit; font-size: 1.1rem; text-align: left; }
    nav a:hover, nav .link:hover { background: var(--hover); text-decoration: none; }
    nav a.active { font-weight: 700; }
    .brand { font-weight: 800; color: var(--accent) !important; }
    main { border-left: 1px solid var(--border); border-right: 1px solid var(--border); min-height: 100vh; }
    @media (max-width: 700px) {
      .shell { grid-template-columns: 1fr; }
      nav { flex-direction: row; height: auto; flex-wrap: wrap; border-bottom: 1px solid var(--border); background: var(--bg); z-index: 1; }
      main { border: none; }
    }
  `,
})
export class App {
  protected readonly auth = inject(AuthService);
}
