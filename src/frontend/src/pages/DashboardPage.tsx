import React from 'react';
import { Shield } from 'lucide-react';
import { Navbar } from '../components/common/Navbar';
import { StatCard } from '../components/common/StatCard';
import { OptimizationForm } from '../components/dashboard/OptimizationForm';
import { ProviderTable } from '../components/dashboard/ProviderTable';
import { useProviders } from '../hooks/useProviders';

interface DashboardPageProps {
  username: string;
  role: string;
  activeTab: 'control' | 'cases' | 'admin';
  onTabChange: (tab: 'control' | 'cases' | 'admin') => void;
  onLogout: () => void;
}

export const DashboardPage: React.FC<DashboardPageProps> = ({
  username,
  role,
  activeTab,
  onTabChange,
  onLogout
}) => {
  const {
    providers,
    loading,
    isConnected,
    errorMsg,
    filterType,
    setFilterType,
    apiUrl,
    updateApiUrl,
    loadProviders,
    optimizing,
    optimizationResult,
    runOptimization
  } = useProviders();

  const availableCount = providers.filter((p) => p.isAvailable).length;
  const avgRating = providers.length > 0 
    ? (providers.reduce((acc, curr) => acc + curr.rating, 0) / providers.length).toFixed(2)
    : '0.00';

  return (
    <div className="min-h-screen bg-slate-950 text-slate-100 flex flex-col font-sans">
      <Navbar
        username={username}
        role={role}
        activeTab={activeTab}
        onTabChange={onTabChange}
        isConnected={isConnected}
        providerCount={providers.length}
        apiUrl={apiUrl}
        onApiUrlChange={updateApiUrl}
        onLogout={onLogout}
      />

      <main className="flex-1 max-w-7xl w-full mx-auto p-6 space-y-6">
        {errorMsg && (
          <div className="bg-rose-950/60 border border-rose-500/40 rounded-2xl p-4 text-xs text-rose-300 flex items-center justify-between">
            <span>{errorMsg}</span>
          </div>
        )}

        {/* Top Metric Cards */}
        <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
          <StatCard
            title="Proveedores en Postgres"
            value={providers.length}
            subtitle="Base de Datos Relacional"
            valueColorClass="text-white"
            icon={<Shield className="w-3.5 h-3.5 text-emerald-400" />}
          />
          <StatCard
            title="Disponibles Ahora"
            value={availableCount}
            subtitle="Listos para despacho"
            valueColorClass="text-emerald-400"
          />
          <StatCard
            title="ETA Promedio"
            value="12.5 min"
            subtitle="Optimizado por Algoritmo .NET"
            valueColorClass="text-indigo-400"
          />
          <StatCard
            title="Rating Promedio"
            value={`${avgRating} ★`}
            subtitle="Calificación PostgreSQL"
            valueColorClass="text-amber-400"
          />
        </div>

        {/* Modular Grid: Optimization Form + Live Provider Table */}
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          <OptimizationForm
            optimizing={optimizing}
            isConnected={isConnected}
            optimizationResult={optimizationResult}
            onSubmit={runOptimization}
          />
          
          <ProviderTable
            providers={providers}
            loading={loading}
            filterType={filterType}
            onFilterChange={setFilterType}
            onRefresh={loadProviders}
          />
        </div>
      </main>
    </div>
  );
};
