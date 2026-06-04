export type UserRole = 'User' | 'Manager' | 'Admin';

export type CarCategory = 'Sedan' | 'SUV' | 'Pickup' | 'Convertible' | 'Hatchback';
export type CarBrand = 'Toyota' | 'BMW' | 'Ford' | 'Mercedes' | 'Honda';

export interface CarDto {
  id: number;
  title: string;
  description: string;
  category: number;
  brand: number;
  price: number;
  year: number;
  mileage: number;
  color: string;
  imagePath1?: string;
  imagePath2?: string;
  imagePath3?: string;
  userId: number;
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface CarCreateDto {
  title: string;
  description: string;
  category: number;
  brand: number;
  price: number;
  year: number;
  mileage: number;
  color: string;
  imagePath1?: string;
  imagePath2?: string;
  imagePath3?: string;
}

export interface UserAuthDto {
  login: string;
  password: string;
}

export interface UserRegisterDto {
  userName: string;
  email: string;
  password: string;
  phone: string;
}

export interface AuthUser {
  userId: number;
  token: string;
  userName: string;
  role: string;
}

export const CAR_CATEGORIES: Record<number, CarCategory> = {
  1: 'Sedan',
  2: 'SUV',
  3: 'Pickup',
  4: 'Convertible',
  5: 'Hatchback',
};

export const CAR_BRANDS: Record<number, CarBrand> = {
  1: 'Toyota',
  2: 'BMW',
  3: 'Ford',
  4: 'Mercedes',
  5: 'Honda',
};
