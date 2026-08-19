import React, { useState, useEffect } from 'react';
import { Plus, Edit2, Trash2, Shield, RefreshCw, MapPin, CheckCircle2, AlertTriangle } from 'lucide-react';
import { Navbar } from '../components/common/Navbar';
import { ProviderModal } from '../components/admin/ProviderModal';
import { ProviderDetail, CreateProviderPayload, UpdateProviderPayload } from '../types';
import { fetchAllProviders, createProvider, updateProvider, deleteProvider } from '../api/providerService';

interface AdminPageProps {
  username: string;
  activeTab: 'control' | 'cases' | 'admin';
  onTabChange: (tab: 'control' | 'cases' | 'admin') => void;
  onLogout: () => void;
}

export const AdminPage: React.FC<AdminPageProps> = ({
  username,
  activeTab,
  onTabChange,
  onLogout
}) => {
  const [providers, setProviders] = useState<ProviderDetail[]>([]);
  const [loading, setLoading] = useState(false);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);
  const [isConnected, setIsConnected] = useState(false);

  const [modalOpen, setModalOpen] = useState(false);
  const [editingProvider, setEditingProvider] = useState<ProviderDetail | null>(null);

  const [apiUrl, setApiUrl] = useState<string>(
    localStorage.getItem('asisya_api_url') || 'http://localhost:5000/api/v1'
  );

  const loadData = async () => {
    setLoading(true);
    setErrorMsg(null);
    try {
      const data = await fetchAllProviders();
      setProviders(data);
      setIsConnected(true);
    } catch (err: any) {
      setIsConnected(false);
      setErrorMsg('No se pudo conectar a la API de PostgreSQL o no tienes permisos de Administrador.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, [apiUrl]);

  const handleApiUrlChange = (newUrl: string) => {
    const cleanUrl = newUrl.trim().replace(/\/+$/, '');
    setApiUrl(cleanUrl);
    localStorage.setItem('asisya_api_url', cleanUrl);
  };

  const handleCreate = async (payload: CreateProviderPayload) => {
    await createProvider(payload);
    setSuccessMsg('Proveedor creado exitosamente en PostgreSQL.');
    setTimeout(() => setSuccessMsg(null), 4000);
    loadData();
  };

  const handleUpdate = async (id: string, payload: UpdateProviderPayload) => {
    await updateProvider(id, payload);
    setSuccessMsg('Proveedor actualizado correctamente en PostgreSQL.');
    setTimeout(() => setSuccessMsg(null), 4000);
    loadData();
  };

  const handleDelete = async (id: string, name: string) => {
    if (!window.confirm(`¿Estás seguro de que deseas eliminar al proveedor "${name}" de PostgreSQL?`)) {
      return;
    }
    try {
      await deleteProvider(id);
      setSuccessMsg(`Proveedor "${name}" eliminado correctamente de la base de datos.`);
      setTimeout(() => setSuccessMsg(null), 4000);
      loadData();
    } catch (err: any) {
      alert(err.response?.data?.message || 'Error al eliminar el proveedor.');
    }
  };

  const openCreateModal = () => {
    setEditingProvider(null);
    setModalOpen(true);
  };

  const openEditModal = (p: ProviderDetail) => {
    setEditingProvider(p);
    setModalOpen(true);
  };

  return (
    <div className="min-h-screen bg-slate-950 text-slate-100 flex flex-col font-sans">
      <Navbar
        username={username}
        role="Admin"
        activeTab={activeTab}
        onTabChange={onTabChange}
        isConnected={isConnected}
        providerCount={providers.length}
        apiUrl={apiUrl}
        onApiUrlChange={handleApiUrlChange}
        onLogout={onLogout}
      />

      <main className="flex-1 max-w-7xl w-full mx-auto p-6 space-y-6">
        
        {/* Banner Alert Messages */}
        {successMsg && (
          <div className="bg-emerald-950/60 border border-emerald-500/40 rounded-2xl p-4 text-xs text-emerald-300 flex items-center gap-2 animate-fade-in">
            <CheckCircle2 className="w-5 h-5 text-emerald-400 shrink-0" />
            <span>{successMsg}</span>
          </div>
        )}

        {errorMsg && (
          <div className="bg-rose-950/60 border border-rose-500/40 rounded-2xl p-4 text-xs text-rose-300 flex items-center gap-2">
            <AlertTriangle className="w-5 h-5 text-rose-400 shrink-0" />
            <span>{errorMsg}</span>
          </div>
        )}

        {/* Section Header */}
        <div className="bg-slate-900/80 border border-slate-800 rounded-3xl p-6 shadow-xl flex flex-col md:flex-row items-center justify-between gap-4">
          <div className="flex items-center gap-3">
            <div className="w-12 h-12 bg-indigo-600/20 border border-indigo-500/30 rounded-2xl flex items-center justify-center text-indigo-400">
              <Shield className="w-6 h-6" />
            </div>
            <div>
              <h1 className="text-xl font-bold text-white">Administración de Proveedores (CRUD)</h1>
              <p className="text-xs text-slate-400">Gestión directa de la tabla `providers` en PostgreSQL (Requiere JWT de Administrador)</p>
            </div>
          </div>

          <div className="flex items-center gap-3">
            <button
              onClick={loadData}
              className="p-3 bg-slate-800 hover:bg-slate-700 text-slate-300 rounded-2xl transition-colors"
              title="Refrescar desde PostgreSQL"
            >
              <RefreshCw className={`w-4 h-4 ${loading ? 'animate-spin' : ''}`} />
            </button>
            <button
              onClick={openCreateModal}
              className="bg-gradient-to-r from-emerald-600 to-teal-600 hover:from-emerald-500 hover:to-teal-500 text-white text-xs font-semibold px-5 py-3 rounded-2xl shadow-lg shadow-emerald-600/30 flex items-center gap-2 transition-all"
            >
              <Plus className="w-4 h-4" /> Crear Proveedor
            </button>
          </div>
        </div>

        {/* Admin Data Table */}
        <div className="bg-slate-900/70 border border-slate-800 rounded-3xl p-6 shadow-xl overflow-hidden">
          <div className="overflow-x-auto">
            <table className="w-full text-left border-collapse text-xs">
              <thead>
                <tr className="border-b border-slate-800 text-slate-400 uppercase tracking-wider">
                  <th className="py-3 px-4">Proveedor</th>
                  <th className="py-3 px-4">Servicio</th>
                  <th className="py-3 px-4">Ubicación GPS</th>
                  <th className="py-3 px-4">Rating</th>
                  <th className="py-3 px-4">Estado DB</th>
                  <th className="py-3 px-4 text-right">Acciones Admin</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-800/50 text-slate-300">
                {providers.length === 0 ? (
                  <tr>
                    <td colSpan={6} className="py-12 text-center text-slate-500">
                      {loading ? 'Cargando proveedores desde PostgreSQL...' : 'No hay proveedores registrados.'}
                    </td>
                  </tr>
                ) : (
                  providers.map((p) => (
                    <tr key={p.providerId} className="hover:bg-slate-800/40 transition-colors">
                      <td className="py-4 px-4 font-semibold text-white">
                        {p.name}
                        <div className="text-[11px] text-slate-500 font-mono">{p.phone}</div>
                      </td>
                      <td className="py-4 px-4">
                        <span className="bg-indigo-500/10 text-indigo-400 border border-indigo-500/20 px-2.5 py-1 rounded-full text-[10px] font-semibold">
                          {p.serviceType}
                        </span>
                      </td>
                      <td className="py-4 px-4 font-mono text-[11px]">
                        <div className="flex items-center gap-1 text-slate-400">
                          <MapPin className="w-3.5 h-3.5 text-rose-400" /> {p.latitude.toFixed(4)}, {p.longitude.toFixed(4)}
                        </div>
                      </td>
                      <td className="py-4 px-4 font-bold text-amber-400 text-sm">
                        {p.rating} ★
                      </td>
                      <td className="py-4 px-4">
                        {p.isAvailable ? (
                          <span className="inline-flex items-center gap-1.5 bg-emerald-500/10 text-emerald-400 border border-emerald-500/20 px-3 py-1 rounded-full font-semibold text-[11px]">
                            <span className="w-1.5 h-1.5 rounded-full bg-emerald-400"></span> Disponible
                          </span>
                        ) : (
                          <span className="inline-flex items-center gap-1.5 bg-amber-500/10 text-amber-400 border border-amber-500/20 px-3 py-1 rounded-full font-semibold text-[11px]">
                            En Asistencia
                          </span>
                        )}
                      </td>
                      <td className="py-4 px-4 text-right">
                        <div className="flex items-center justify-end gap-2">
                          <button
                            onClick={() => openEditModal(p)}
                            className="p-2 bg-indigo-500/10 hover:bg-indigo-500/20 text-indigo-400 border border-indigo-500/20 rounded-xl transition-all"
                            title="Editar Proveedor"
                          >
                            <Edit2 className="w-4 h-4" />
                          </button>
                          <button
                            onClick={() => handleDelete(p.providerId, p.name)}
                            className="p-2 bg-rose-500/10 hover:bg-rose-500/20 text-rose-400 border border-rose-500/20 rounded-xl transition-all"
                            title="Eliminar Proveedor"
                          >
                            <Trash2 className="w-4 h-4" />
                          </button>
                        </div>
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>
        </div>

        <ProviderModal
          isOpen={modalOpen}
          providerToEdit={editingProvider}
          onClose={() => setModalOpen(false)}
          onSaveCreate={handleCreate}
          onSaveUpdate={handleUpdate}
        />

      </main>
    </div>
  );
};
