import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { API_BASE_URL } from '../config/api-base-url.token';
import { Claim, Paged } from '../models/models';

@Injectable({ providedIn: 'root' })
export class ClaimsService {
  private http = inject(HttpClient);
  private api = inject(API_BASE_URL);
  list(page = 1) { return this.http.get<Paged<Claim>>(`${this.api}/claims`, { params: { page } }); }
  create(claimText: string) { return this.http.post<Claim>(`${this.api}/claims`, { claimText }); }
}
