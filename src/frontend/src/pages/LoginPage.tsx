import React from 'react';
import { LoginForm } from '../components/auth/LoginForm';

interface LoginPageProps {
  loading: boolean;
  error: string | null;
  onLogin: (email: string, pass: string) => void;
}

export const LoginPage: React.FC<LoginPageProps> = ({ loading, error, onLogin }) => {
  return <LoginForm loading={loading} error={error} onSubmit={onLogin} />;
};
