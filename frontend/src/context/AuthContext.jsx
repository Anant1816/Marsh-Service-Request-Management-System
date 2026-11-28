import { createContext, useContext, useMemo, useState } from 'react';
import api from '../api.js';

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(() => {
    try { return JSON.parse(localStorage.getItem('marsh_user') || 'null'); }
    catch { return null; }
  });

  const login = async (userName, password) => {
    const response = await api.post('/Authenticate', { userName, password });
    localStorage.setItem('marsh_token', response.data.token);
    localStorage.setItem('marsh_user', JSON.stringify(response.data.user));
    setUser(response.data.user);
    return response.data.user;
  };

  const logout = () => {
    localStorage.removeItem('marsh_token');
    localStorage.removeItem('marsh_user');
    setUser(null);
  };

  const value = useMemo(() => ({ user, login, logout, isAuthenticated: Boolean(user) }), [user]);
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const value = useContext(AuthContext);
  if (!value) throw new Error('useAuth must be used within AuthProvider');
  return value;
}
