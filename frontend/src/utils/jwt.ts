import type { User } from '../types/auth';

interface JwtPayload {
  email?: string;
  role?: string;
  nameid?: string;
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'?: string;
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'?: string;
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'?: string;
}

function safeParsePayload(token: string): JwtPayload | null {
  try {
    const payload = token.split('.')[1];
    if (!payload) return null;
    const normalized = payload.replace(/-/g, '+').replace(/_/g, '/');
    const decoded = atob(normalized);
    return JSON.parse(decoded) as JwtPayload;
  } catch {
    return null;
  }
}

export function mapUserFromToken(token: string): User {
  const payload = safeParsePayload(token) ?? {};

  const idClaim =
    payload.nameid ??
    payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'] ??
    '0';

  const email =
    payload.email ??
    payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'] ??
    '';

  const role =
    payload.role ??
    payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ??
    'Customer';

  return {
    id: Number(idClaim),
    email,
    firstName: email.split('@')[0] || 'User',
    lastName: '',
    role: role === 'Admin' ? 'Admin' : 'Customer',
  };
}
