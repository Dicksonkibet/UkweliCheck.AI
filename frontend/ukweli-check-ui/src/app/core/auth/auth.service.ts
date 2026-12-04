import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { API_BASE_URL } from '../config/api-base-url.token';
import { Me } from '../models/models';

const TOKEN_KEY = 'uk_token';

/**
 * STUB: the access token lives in sessionStorage for convenience.
 * Hardening task (Milestone 02): move to an HttpOnly, SameSite cookie + refresh rotation.
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private api = inject(API_BASE_URL);
  private router = inject(Router);

  readonly token = signal<string | null>(sessionStorage.getItem(TOKEN_KEY));
  readonly me = signal<Me | null>(null);
  readonly isLoggedIn = computed(() => !!this.token());

  async login(email: string, password: string): Promise<void> {
    const res = await firstValueFrom(
      this.http.post<{ accessToken: string }>(`${this.api}/auth/login`, { email, password }),
    );
    sessionStorage.setItem(TOKEN_KEY, res.accessToken);
    this.token.set(res.accessToken);
    await this.loadMe();
  }

  async loadMe(): Promise<void> {
    if (!this.token()) return;
    try {
      this.me.set(await firstValueFrom(this.http.get<Me>(`${this.api}/auth/me`)));
    } catch {
      this.logout(false);
    }
  }

  can(permission: string): boolean {
    return !!this.me()?.permissions.includes(permission);
  }

  logout(navigate = true): void {
    sessionStorage.removeItem(TOKEN_KEY);
    this.token.set(null);
    this.me.set(null);
    if (navigate) this.router.navigateByUrl('/');
  }
}
