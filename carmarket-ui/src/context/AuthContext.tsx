import { createContext, useContext, useState, useEffect, type ReactNode } from 'react';
import type { AuthUser } from '../types';
import { authApi } from '../api/auth';

interface AuthContextValue {
  user: AuthUser | null;
  login: (token: string, userId: number) => Promise<void>;
  logout: () => void;
  isAdmin: boolean;
  isManager: boolean;
}

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(null);

  useEffect(() => {
    const token = localStorage.getItem('token');
    if (token) {
      authApi.status()
        .then((data) => {
          const userId = Number(localStorage.getItem('userId') ?? '0');
          setUser({ token, userId, userName: data.user, role: data.role });
        })
        .catch(() => {
          localStorage.removeItem('token');
          localStorage.removeItem('userId');
        });
    }
  }, []);

  async function login(token: string, userId: number) {
    localStorage.setItem('token', token);
    localStorage.setItem('userId', String(userId));
    const data = await authApi.status();
    setUser({ token, userId, userName: data.user, role: data.role });
  }

  function logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('userId');
    setUser(null);
  }

  return (
    <AuthContext.Provider
      value={{
        user,
        login,
        logout,
        isAdmin: user?.role === 'Admin',
        isManager: user?.role === 'Admin' || user?.role === 'Manager',
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used inside AuthProvider');
  return ctx;
}
