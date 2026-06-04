import { api } from './client';
import type { CarCreateDto, CarDto } from '../types';

export const carsApi = {
  getAll: () => api.get<CarDto[]>('/car/getAll'),
  getById: (id: number) => api.get<CarDto>(`/car/${id}`),
  create: (dto: CarCreateDto) => api.post<{ message: string; id: number }>('/car', dto),
  update: (id: number, dto: CarCreateDto) =>
    api.put<{ message: string }>(`/car/${id}`, dto),
  delete: (id: number) => api.delete<{ message: string }>(`/car/${id}`),
};
