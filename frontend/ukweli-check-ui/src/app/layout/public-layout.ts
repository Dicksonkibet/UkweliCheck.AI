import { Component, inject } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { AuthService } from '../core/auth/auth.service';

@Component({
  selector: 'app-public-layout',
  imports: [RouterOutlet, RouterLink],
  styles: [`
    header { display: flex; justify-content: space-between; align-items: center; padding: 1rem clamp(1rem, 5vw, 4rem); border-bottom: 1px solid var(--rule); background: var(--paper); }
    .brand { font-family: var(--font-display); font-weight: 700; font-size: 1.35rem; text-decoration: none; }
    nav a { margin-left: 1.25rem; font-weight: 500; }
    footer { padding: 2rem clamp(1rem, 5vw, 4rem); color: var(--dust); font-size: .9rem; }
  `],
  template: `
    <header>
      <a class="brand" routerLink="/">UkweliCheck AI</a>
      <nav>
        @if (auth.isLoggedIn()) {
          <a routerLink="/staff">Research workspace</a>
          <a href="#" (click)="$event.preventDefault(); auth.logout()">Sign out</a>
        } @else {
          <a routerLink="/login">Staff sign in</a>
        }
      </nav>
    </header>
    <router-outlet />
    <footer>Independent, AI-assisted verification for Kenya. AI helps find evidence; people decide verdicts.</footer>
  `,
})
export class PublicLayout {
  auth = inject(AuthService);
}
