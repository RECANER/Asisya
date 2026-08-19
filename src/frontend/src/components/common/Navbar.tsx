import React from 'react';
import { Truck, AlertTriangle, Link2, LogOut, Settings, Activity, Radio } from 'lucide-react';

interface NavbarProps {
  username: string;
  role: string;
  activeTab: 'control' | 'cases' | 'admin';
  onTabChange: (tab: 'control' | 'cases' | 'admin') => void;
  isConnected: boolean;
  providerCount: number;
  apiUrl: string;
  onApiUrlChange: (newUrl: string) => void;
  onLogout: () => void;
}

export const Navbar: React.FC<NavbarProps> = ({
  username,
  role,
  activeTab,
  onTabChange,
  isConnected,
  providerCount,
  apiUrl,
  onApiUrlChange,
  onLogout
}) => {
  const isAdmin = role === 'Admin';

  return (
    <header className="bg-slate-900/90 border-b border-slate-800 backdrop-blur-md px-6 py-4 flex flex-col md:flex-row items-center justify-between gap-4 sticky top-0 z-50">
      
      {/* Brand & Tabs */}
      <div className="flex items-center gap-6">
        <div className="flex items-center gap-3">
          <div className="w-10 h-10 bg-indigo-600 rounded-xl flex items-center justify-center shadow-lg shadow-indigo-500/30">
            <Truck className="w-6 h-6 text-white" />
          </div>
          <div>
            <h1 className="font-bold text-lg leading-tight bg-gradient-to-r from-white via-slate-200 to-indigo-300 bg-clip-text text-transparent">
              ASISYA — Centro de Control
            </h1>
            <p className="text-xs text-slate-400">
              Usuario: <span className="text-slate-200 font-semibold">{username}</span> ({role})
            </p>
          </div>
        </div>

        {/* Navigation Tabs */}
        <div className="flex items-center gap-1 bg-slate-950 border border-slate-800 p-1 rounded-2xl text-xs">
          <button
            onClick={() => onTabChange('control')}
            className={`flex items-center gap-2 px-4 py-2 rounded-xl font-semibold transition-all ${
              activeTab === 'control'
                ? 'bg-indigo-600 text-white shadow-md shadow-indigo-600/30'
                : 'text-slate-400 hover:text-slate-200'
            }`}
          >
            <Activity className="w-4 h-4" /> Simulador y Vivo
          </button>

          <button
            onClick={() => onTabChange('cases')}
            className={`flex items-center gap-2 px-4 py-2 rounded-xl font-semibold transition-all ${
              activeTab === 'cases'
                ? 'bg-indigo-600 text-white shadow-md shadow-indigo-600/30'
                : 'text-slate-400 hover:text-slate-200'
            }`}
          >
            <Radio className="w-4 h-4 text-emerald-400" /> Seguimiento de Casos 📡
          </button>

          {isAdmin && (
            <button
              onClick={() => onTabChange('admin')}
              className={`flex items-center gap-2 px-4 py-2 rounded-xl font-semibold transition-all ${
                activeTab === 'admin'
                  ? 'bg-indigo-600 text-white shadow-md shadow-indigo-600/30'
                  : 'text-slate-400 hover:text-slate-200'
              }`}
            >
              <Settings className="w-4 h-4" /> Gestión Admin (CRUD)
            </button>
          )}
        </div>
      </div>

      {/* Connection Settings & User Menu */}
      <div className="flex items-center gap-4 text-xs">
        <div className="hidden lg:flex items-center gap-2 bg-slate-950 border border-slate-800 rounded-xl px-3 py-1.5">
          <Link2 className="w-4 h-4 text-indigo-400" />
          <span className="text-slate-400 font-medium">URL Backend:</span>
          <input
            type="text"
            value={apiUrl}
            onChange={(e) => onApiUrlChange(e.target.value)}
            className="bg-slate-900 text-indigo-300 border border-slate-700 rounded px-2 py-0.5 font-mono text-[11px] focus:outline-none focus:border-indigo-500 w-56"
            placeholder="http://localhost:5000/api/v1"
          />
        </div>

        {isConnected ? (
          <span className="flex items-center gap-1.5 bg-emerald-500/10 text-emerald-400 border border-emerald-500/20 px-3 py-1.5 rounded-full font-semibold">
            <span className="w-2 h-2 rounded-full bg-emerald-400 animate-ping"></span> PostgreSQL Conectado ({providerCount} registros)
          </span>
        ) : (
          <span className="flex items-center gap-1.5 bg-rose-500/10 text-rose-400 border border-rose-500/20 px-3 py-1.5 rounded-full font-semibold">
            <AlertTriangle className="w-3.5 h-3.5" /> API Desconectada
          </span>
        )}

        <button
          onClick={onLogout}
          className="flex items-center gap-1.5 bg-rose-500/10 text-rose-400 hover:bg-rose-500/20 border border-rose-500/20 px-3 py-1.5 rounded-lg transition-all"
        >
          <LogOut className="w-4 h-4" /> Salir
        </button>
      </div>

    </header>
  );
};
