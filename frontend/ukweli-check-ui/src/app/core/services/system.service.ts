import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { API_BASE_URL } from '../config/api-base-url.token';
import { SystemStatus } from '../models/models';

@Injectable({ providedIn: 'root' })
export class SystemService {
  private http = inject(HttpClient);
  private api = inject(API_BASE_URL);
  status() { return this.http.get<SystemStatus>(`${this.api}/system/status`); }
}
