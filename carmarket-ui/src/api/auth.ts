import { api } from './client';
import type { UserAuthDto, UserRegisterDto } from '../types';

export const authApi = {
  login: (dto: UserAuthDto) =>
    api.post<{ token: string; userId: number }>('/session/auth', dto),
  register: (dto: UserRegisterDto) =>
    api.post<{ message: string; userId: number }>('/reg', dto),
  status: () =>
    api.get<{ user: string; role: string; authenticated: boolean }>('/session/status'),
};
