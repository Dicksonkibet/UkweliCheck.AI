import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  styles: [`
    section { max-width: 420px; margin: 4rem auto; padding: 0 1rem; }
    form { background: var(--paper); border: 1px solid var(--rule); border-radius: 6px; padding: 1.5rem; }
  `],
  template: `
    <section>
      <h1>Staff sign in</h1>
      <form [formGroup]="form" (ngSubmit)="submit()">
        <div class="field">
          <label for="email">Email</label>
          <input id="email" type="email" formControlName="email" autocomplete="username">
        </div>
        <div class="field">
          <label for="password">Password</label>
          <input id="password" type="password" formControlName="password" autocomplete="current-password">
        </div>
        @if (error()) { <p class="error" role="alert">{{ error() }}</p> }
        <button class="btn-uk" type="submit" [disabled]="form.invalid || busy()">Sign in</button>
      </form>
    </section>
  `,
})
export class Login {
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);
  private router = inject(Router);

  busy = signal(false);
  error = signal('');
  form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required],
  });

  async submit() {
    this.busy.set(true);
    this.error.set('');
    try {
      const { email, password } = this.form.getRawValue();
      await this.auth.login(email, password);
      await this.router.navigateByUrl('/staff');
    } catch {
      this.error.set('Email or password is incorrect.');
    } finally {
      this.busy.set(false);
    }
  }
}
