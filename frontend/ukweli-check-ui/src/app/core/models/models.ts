export interface SystemStatus { api: string; ai: string; aiVersion?: string | null; timeUtc: string; }
export interface Me { id: string; name: string; email: string; roles: string[]; permissions: string[]; }
export interface Claim { id: string; claimText: string; languageCode: string; status: string; detectionMethod: string; createdAt: string; }
export interface Paged<T> { items: T[]; page: number; pageSize: number; totalCount: number; }
