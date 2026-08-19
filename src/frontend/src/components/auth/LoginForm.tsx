import React, { useState } from 'react';
import { Truck, Key, Mail, Lock, ShieldCheck, AlertCircle, UserCheck, Shield } from 'lucide-react';

interface LoginFormProps {
  loading: boolean;
  error: string | null;
  onSubmit: (email: string, pass: string) => void;
}

export const LoginForm: React.FC<LoginFormProps> = ({ loading, error, onSubmit }) => {
  const [email, setEmail] = useState('admin@asisya.com');
  const [password, setPassword] = useState('admin123');

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSubmit(email, password);
  };

  const setDemoAccount = (demoEmail: string) => {
    setEmail(demoEmail);
    setPassword('admin123');
  };

  return (
    <div className="min-h-screen bg-slate-950 text-slate-100 flex items-center justify-center p-4">
      <div className="w-full max-w-md bg-slate-900/80 border border-slate-800 rounded-3xl p-8 shadow-2xl backdrop-blur-xl space-y-6">
        
        {/* Header */}
        <div className="text-center space-y-2">
          <div className="w-14 h-14 bg-indigo-600 rounded-2xl mx-auto flex items-center justify-center shadow-xl shadow-indigo-500/30">
            <Truck className="w-8 h-8 text-white" />
          </div>
          <h1 className="text-2xl font-bold tracking-tight bg-gradient-to-r from-white via-slate-200 to-indigo-300 bg-clip-text text-transparent">
            ASISYA Optimizer
          </h1>
          <p className="text-xs text-slate-400">
            Ingreso al Centro de Control de Asignación Inteligente
          </p>
        </div>

        {/* Quick Demo Credentials */}
        <div className="bg-slate-950 border border-slate-800 rounded-2xl p-3 text-xs space-y-2">
          <p className="text-[11px] font-semibold text-slate-400">Seleccionar Usuario de Prueba:</p>
          <div className="grid grid-cols-2 gap-2">
            <button
              type="button"
              onClick={() => setDemoAccount('admin@asisya.com')}
              className={`p-2 rounded-xl border text-left transition-all ${
                email.startsWith('admin')
                  ? 'bg-indigo-600/20 border-indigo-500 text-indigo-300 font-semibold'
                  : 'bg-slate-900 border-slate-800 text-slate-400 hover:border-slate-700'
              }`}
            >
              <div className="flex items-center gap-1 font-bold text-white">
                <Shield className="w-3.5 h-3.5 text-indigo-400" /> Admin
              </div>
              <div className="text-[10px] text-slate-400">admin@asisya.com</div>
            </button>

            <button
              type="button"
              onClick={() => setDemoAccount('operador.asisya@asisya.com')}
              className={`p-2 rounded-xl border text-left transition-all ${
                !email.startsWith('admin')
                  ? 'bg-emerald-600/20 border-emerald-500 text-emerald-300 font-semibold'
                  : 'bg-slate-900 border-slate-800 text-slate-400 hover:border-slate-700'
              }`}
            >
              <div className="flex items-center gap-1 font-bold text-white">
                <UserCheck className="w-3.5 h-3.5 text-emerald-400" /> Operador
              </div>
              <div className="text-[10px] text-slate-400">operador@asisya.com</div>
            </button>
          </div>
        </div>

        {error && (
          <div className="bg-rose-950/60 border border-rose-500/40 rounded-2xl p-3 text-xs text-rose-300 flex items-center gap-2">
            <AlertCircle className="w-4 h-4 text-rose-400 shrink-0" />
            <span>{error}</span>
          </div>
        )}

        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label className="block text-xs font-semibold text-slate-300 mb-1">Correo Electrónico</label>
            <div className="relative">
              <Mail className="w-4 h-4 text-slate-500 absolute left-3 top-3" />
              <input
                type="email"
                required
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                className="w-full bg-slate-950 border border-slate-800 rounded-xl py-2.5 pl-9 pr-3 text-xs text-slate-200 focus:border-indigo-500 focus:outline-none"
                placeholder="usuario@asisya.com"
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-300 mb-1">Contraseña JWT</label>
            <div className="relative">
              <Lock className="w-4 h-4 text-slate-500 absolute left-3 top-3" />
              <input
                type="password"
                required
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                className="w-full bg-slate-950 border border-slate-800 rounded-xl py-2.5 pl-9 pr-3 text-xs text-slate-200 focus:border-indigo-500 focus:outline-none"
                placeholder="••••••••"
              />
            </div>
          </div>

          <button
            type="submit"
            disabled={loading}
            className="w-full bg-indigo-600 hover:bg-indigo-500 text-white font-semibold py-3 rounded-xl shadow-lg shadow-indigo-600/30 flex items-center justify-center gap-2 text-xs transition-all disabled:opacity-50"
          >
            {loading ? (
              <span>Generando JWT Token...</span>
            ) : (
              <>
                <Key className="w-4 h-4" /> Iniciar Sesión como {email.startsWith('admin') ? 'Administrador' : 'Operador'}
              </>
            )}
          </button>
        </form>

        <div className="pt-4 border-t border-slate-800 text-center text-[11px] text-slate-500 flex items-center justify-center gap-1">
          <ShieldCheck className="w-3.5 h-3.5 text-emerald-400" />
          <span>Firma JWT HMAC-SHA256 con RBAC</span>
        </div>

      </div>
    </div>
  );
};
