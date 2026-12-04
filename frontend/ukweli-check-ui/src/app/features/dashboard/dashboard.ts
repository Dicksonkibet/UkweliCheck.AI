import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { AuthService } from '../../core/auth/auth.service';
import { ClaimsService } from '../../core/services/claims.service';
import { Claim } from '../../core/models/models';

@Component({
  selector: 'app-dashboard',
  imports: [ReactiveFormsModule, DatePipe],
  styles: [`
    .panel { background: var(--paper); border: 1px solid var(--rule); border-radius: 4px; padding: 1.25rem; margin-bottom: 1.5rem; max-width: 52rem; }
    li { padding: .6rem 0; border-bottom: 1px solid var(--rule); list-style: none; }
    ul { padding: 0; margin: 0; }
  `],
  template: `
    <h1>Claims</h1>
    @if (auth.me(); as me) {
      <p class="muted">Signed in as {{ me.name || me.email }} ({{ me.roles.join(', ') || 'no role' }})</p>
    }

    @if (auth.can('Claims.Create')) {
      <form class="panel" [formGroup]="form" (ngSubmit)="add()">
        <div class="field">
          <label for="claim">Add a claim to review</label>
          <textarea id="claim" rows="3" formControlName="claimText"></textarea>
        </div>
        <button class="btn-uk" type="submit" [disabled]="form.invalid">Save claim</button>
      </form>
    }

    @if (auth.can('Claims.View')) {
      <div class="panel">
        @if (claims().length === 0) {
          <p class="muted">No claims yet. Add one above, or wait for article collection in Milestone 03.</p>
        } @else {
          <ul>
            @for (c of claims(); track c.id) {
              <li><strong>{{ c.status }}</strong> · {{ c.claimText }}
                <div class="muted">{{ c.languageCode }} · {{ c.createdAt | date: 'medium' }}</div></li>
            }
          </ul>
        }
      </div>
    } @else {
      <p class="muted">Your role cannot view claims.</p>
    }
  `,
})
export class Dashboard implements OnInit {
  auth = inject(AuthService);
  private svc = inject(ClaimsService);
  private fb = inject(FormBuilder);

  claims = signal<Claim[]>([]);
  form = this.fb.nonNullable.group({ claimText: ['', [Validators.required, Validators.maxLength(2000)]] });

  ngOnInit() { this.load(); }

  load() {
    if (this.auth.can('Claims.View')) this.svc.list().subscribe((p) => this.claims.set(p.items));
  }

  add() {
    this.svc.create(this.form.getRawValue().claimText).subscribe(() => {
      this.form.reset();
      this.load();
    });
  }
}
