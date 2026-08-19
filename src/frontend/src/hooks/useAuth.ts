import { useState } from 'react';
import { loginUser } from '../api/providerService';

export const useAuth = () => {
  const [token, setToken] = useState<string | null>(localStorage.getItem('asisya_token'));
  const [username, setUsername] = useState<string>(
    localStorage.getItem('asisya_username') || 'operador.asisya@asisya.com'
  );
  const [role, setRole] = useState<string>(
    localStorage.getItem('asisya_role') || 'Operator'
  );
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const login = async (email: string, password: string) => {
    setLoading(true);
    setError(null);
    try {
      const data = await loginUser(email, password);
      localStorage.setItem('asisya_token', data.token);
      localStorage.setItem('asisya_username', data.email);
      localStorage.setItem('asisya_role', data.role);
      
      setToken(data.token);
      setUsername(data.email);
      setRole(data.role);
      return true;
    } catch (err: any) {
      setError(err.response?.data?.message || 'Error de autenticación. Verifica tus credenciales.');
      return false;
    } finally {
      setLoading(false);
    }
  };

  const logout = () => {
    localStorage.removeItem('asisya_token');
    localStorage.removeItem('asisya_username');
    localStorage.removeItem('asisya_role');
    setToken(null);
    setRole('Operator');
  };

  return {
    token,
    username,
    role,
    isAdmin: role === 'Admin',
    loading,
    error,
    login,
    logout
  };
};
