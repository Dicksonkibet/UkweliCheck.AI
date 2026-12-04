import { Component, OnInit, inject, signal } from '@angular/core';
import { SystemService } from '../../core/services/system.service';
import { SystemStatus } from '../../core/models/models';

@Component({
  selector: 'app-home',
  styleUrl: './home.scss',
  templateUrl: './home.html',
})
export class Home implements OnInit {
  private system = inject(SystemService);
  status = signal<SystemStatus | null>(null);
  statusError = signal(false);

  ngOnInit() {
    this.system.status().subscribe({
      next: (s) => this.status.set(s),
      error: () => this.statusError.set(true),
    });
  }
}
