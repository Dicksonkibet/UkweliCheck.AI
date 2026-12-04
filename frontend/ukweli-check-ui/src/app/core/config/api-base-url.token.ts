import { InjectionToken } from '@angular/core';

/** Base URL of the ASP.NET Core API. Provided once in app.config.ts. */
export const API_BASE_URL = new InjectionToken<string>('API_BASE_URL');
