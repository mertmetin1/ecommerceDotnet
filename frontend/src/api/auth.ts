import api from './axiosInstance';
import type { AuthResponse, LoginRequest, RegisterRequest } from '../types/auth';

export const login = (data: LoginRequest) =>
  api.post<AuthResponse>('/auth/login', data).then((response) => response.data);

export const register = (data: RegisterRequest) =>
  api.post('/auth/register', data);

export const logout = () =>
  api.post('/auth/logout');
