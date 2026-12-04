import { Component, inject } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { AuthService } from '../core/auth/auth.service';

@Component({
  selector: 'app-staff-layout',
  imports: [RouterOutlet, RouterLink],
  styles: [`
    :host { display: grid; grid-template-columns: 220px 1fr; min-height: 100vh; }
    aside { background: var(--rift); color: #fff; padding: 1.25rem; }
    aside a { color: #fff; display: block; padding: .4rem 0; text-decoration: none; }
    aside .brand { font-family: var(--font-display); font-size: 1.3rem; font-weight: 700; margin-bottom: 1.5rem; display: block; }
    main { padding: 1.5rem clamp(1rem, 4vw, 3rem); }
    @media (max-width: 760px) { :host { grid-template-columns: 1fr; } }
  `],
  template: `
    <aside>
      <a class="brand" routerLink="/">UkweliCheck AI</a>
      <a routerLink="/staff">Claims</a>
      <a href="#" (click)="$event.preventDefault(); auth.logout()">Sign out</a>
    </aside>
    <main><router-outlet /></main>
  `,
})
export class StaffLayout {
  auth = inject(AuthService);
}
