import React, { useState, useMemo } from 'react';
import { Activity, Clock, CheckCircle2, Navigation, MapPin, Send, RefreshCw, AlertCircle, ShieldCheck, Filter, Calendar, XCircle, ListFilter } from 'lucide-react';
import { AssistanceCase } from '../../api/caseService';

interface CaseTrackingTabProps {
  cases: AssistanceCase[];
  loading: boolean;
  onRefresh: () => void;
  onAdvanceStatus: (caseId: string, nextStatus: string, notes?: string) => Promise<void>;
}

export type FilterStatus = 'today' | 'active' | 'Assigned' | 'EnRoute' | 'Arrived' | 'Completed' | 'Cancelled' | 'all';

export const CaseTrackingTab: React.FC<CaseTrackingTabProps> = ({
  cases,
  loading,
  onRefresh,
  onAdvanceStatus
}) => {
  const [filterMode, setFilterMode] = useState<FilterStatus>('today');

  const handleFilterClick = (mode: FilterStatus) => {
    setFilterMode(mode);
    onRefresh(); // Trigger real-time reload from PostgreSQL
  };

  // Helper to check if a date string is from today
  const isToday = (dateStr: string) => {
    if (!dateStr) return false;
    const date = new Date(dateStr);
    const today = new Date();
    return (
      date.getDate() === today.getDate() &&
      date.getMonth() === today.getMonth() &&
      date.getFullYear() === today.getFullYear()
    );
  };

  // Spanish status translation helper
  const translateStatus = (status: string) => {
    switch (status) {
      case 'Assigned': return 'Asignado';
      case 'EnRoute': return 'En Camino';
      case 'Arrived': return 'En Sitio';
      case 'Completed': return 'Servicio Cerrado';
      case 'Cancelled': return 'Cancelado';
      default: return status;
    }
  };

  // Status Badges
  const getStatusBadge = (status: string) => {
    switch (status) {
      case 'Assigned':
        return (
          <span className="inline-flex items-center gap-1.5 bg-indigo-500/10 text-indigo-400 border border-indigo-500/20 px-3 py-1 rounded-full font-semibold text-xs">
            <Send className="w-3.5 h-3.5" /> 1. Asignado & Notificado
          </span>
        );
      case 'EnRoute':
        return (
          <span className="inline-flex items-center gap-1.5 bg-amber-500/10 text-amber-400 border border-amber-500/20 px-3 py-1 rounded-full font-semibold text-xs animate-pulse">
            <Navigation className="w-3.5 h-3.5" /> 2. En Camino a Cliente
          </span>
        );
      case 'Arrived':
        return (
          <span className="inline-flex items-center gap-1.5 bg-sky-500/10 text-sky-400 border border-sky-500/20 px-3 py-1 rounded-full font-semibold text-xs">
            <MapPin className="w-3.5 h-3.5" /> 3. En Sitio Atendiendo
          </span>
        );
      case 'Completed':
        return (
          <span className="inline-flex items-center gap-1.5 bg-emerald-500/10 text-emerald-400 border border-emerald-500/20 px-3 py-1 rounded-full font-semibold text-xs">
            <CheckCircle2 className="w-3.5 h-3.5 text-emerald-400" /> 4. Servicio Cerrado
          </span>
        );
      case 'Cancelled':
        return (
          <span className="inline-flex items-center gap-1.5 bg-rose-500/10 text-rose-400 border border-rose-500/20 px-3 py-1 rounded-full font-semibold text-xs">
            <XCircle className="w-3.5 h-3.5 text-rose-400" /> Servicio Cancelado
          </span>
        );
      default:
        return (
          <span className="inline-flex items-center gap-1.5 bg-slate-800 text-slate-400 px-3 py-1 rounded-full font-semibold text-xs">
            {status}
          </span>
        );
    }
  };

  // Filter & Sort Cases
  const processedCases = useMemo(() => {
    let list = [...cases];

    if (filterMode === 'active') {
      list = list.filter((c) => c.status !== 'Completed' && c.status !== 'Cancelled');
    } else if (filterMode === 'today') {
      list = list.filter((c) => {
        if (c.status !== 'Completed' && c.status !== 'Cancelled') return true;
        return isToday(c.createdAt) || (c.completedAt && isToday(c.completedAt));
      });
    } else if (filterMode !== 'all') {
      // Filter by specific status (Assigned, EnRoute, Arrived, Completed, Cancelled)
      list = list.filter((c) => c.status === filterMode);
    }

    // Sort: Active cases first, Completed/Cancelled last, most recent on top
    return list.sort((a, b) => {
      const aIsActive = a.status !== 'Completed' && a.status !== 'Cancelled';
      const bIsActive = b.status !== 'Completed' && b.status !== 'Cancelled';

      if (aIsActive && !bIsActive) return -1;
      if (!aIsActive && bIsActive) return 1;

      return new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime();
    });
  }, [cases, filterMode]);

  // Counts for Badges
  const activeCount = cases.filter((c) => c.status !== 'Completed' && c.status !== 'Cancelled').length;
  const assignedCount = cases.filter((c) => c.status === 'Assigned').length;
  const enRouteCount = cases.filter((c) => c.status === 'EnRoute').length;
  const arrivedCount = cases.filter((c) => c.status === 'Arrived').length;
  const completedCount = cases.filter((c) => c.status === 'Completed').length;
  const cancelledCount = cases.filter((c) => c.status === 'Cancelled').length;

  return (
    <div className="space-y-6">
      
      {/* Header Banner */}
      <div className="bg-slate-900/80 border border-slate-800 rounded-3xl p-6 shadow-xl flex flex-col md:flex-row items-center justify-between gap-4">
        <div className="flex items-center gap-3">
          <div className="w-12 h-12 bg-indigo-600/20 border border-indigo-500/30 rounded-2xl flex items-center justify-center text-indigo-400">
            <Activity className="w-6 h-6" />
          </div>
          <div>
            <h1 className="text-xl font-bold text-white">Seguimiento de Casos en Tiempo Real</h1>
            <p className="text-xs text-slate-400">
              Gestión del ciclo de asistencia en PostgreSQL • {activeCount} Casos en Atención Activa
            </p>
          </div>
        </div>

        <button
          onClick={onRefresh}
          className="p-3 bg-slate-800 hover:bg-slate-700 text-slate-300 rounded-2xl transition-colors flex items-center gap-2 text-xs font-semibold"
          title="Refrescar Estado desde PostgreSQL"
        >
          <RefreshCw className={`w-4 h-4 ${loading ? 'animate-spin' : ''}`} /> Refrescar Estado
        </button>
      </div>

      {/* Interactive Status Filters Bar (100% Spanish) */}
      <div className="bg-slate-900/70 border border-slate-800 rounded-3xl p-3 shadow-lg flex items-center gap-2 overflow-x-auto text-xs">
        <div className="flex items-center gap-1.5 px-3 py-1.5 text-slate-400 font-semibold border-r border-slate-800 shrink-0">
          <ListFilter className="w-4 h-4 text-indigo-400" /> Filtrar Estado:
        </div>

        <button
          onClick={() => handleFilterClick('today')}
          className={`px-3.5 py-2 rounded-xl font-semibold transition-all whitespace-nowrap flex items-center gap-1.5 ${
            filterMode === 'today'
              ? 'bg-indigo-600 text-white shadow-md shadow-indigo-600/30'
              : 'text-slate-400 hover:bg-slate-800 hover:text-slate-200'
          }`}
        >
          <Calendar className="w-3.5 h-3.5" /> Casos de Hoy
        </button>

        <button
          onClick={() => handleFilterClick('active')}
          className={`px-3.5 py-2 rounded-xl font-semibold transition-all whitespace-nowrap flex items-center gap-1.5 ${
            filterMode === 'active'
              ? 'bg-amber-600 text-white shadow-md shadow-amber-600/30'
              : 'text-slate-400 hover:bg-slate-800 hover:text-slate-200'
          }`}
        >
          <Filter className="w-3.5 h-3.5" /> Sólo Activos ({activeCount})
        </button>

        <button
          onClick={() => handleFilterClick('Assigned')}
          className={`px-3.5 py-2 rounded-xl font-semibold transition-all whitespace-nowrap flex items-center gap-1.5 ${
            filterMode === 'Assigned'
              ? 'bg-indigo-600 text-white shadow-md shadow-indigo-600/30'
              : 'text-slate-400 hover:bg-slate-800 hover:text-slate-200'
          }`}
        >
          <Send className="w-3.5 h-3.5" /> 1. Asignados ({assignedCount})
        </button>

        <button
          onClick={() => handleFilterClick('EnRoute')}
          className={`px-3.5 py-2 rounded-xl font-semibold transition-all whitespace-nowrap flex items-center gap-1.5 ${
            filterMode === 'EnRoute'
              ? 'bg-amber-600 text-white shadow-md shadow-amber-600/30'
              : 'text-slate-400 hover:bg-slate-800 hover:text-slate-200'
          }`}
        >
          <Navigation className="w-3.5 h-3.5" /> 2. En Camino ({enRouteCount})
        </button>

        <button
          onClick={() => handleFilterClick('Arrived')}
          className={`px-3.5 py-2 rounded-xl font-semibold transition-all whitespace-nowrap flex items-center gap-1.5 ${
            filterMode === 'Arrived'
              ? 'bg-sky-600 text-white shadow-md shadow-sky-600/30'
              : 'text-slate-400 hover:bg-slate-800 hover:text-slate-200'
          }`}
        >
          <MapPin className="w-3.5 h-3.5" /> 3. En Sitio ({arrivedCount})
        </button>

        <button
          onClick={() => handleFilterClick('Completed')}
          className={`px-3.5 py-2 rounded-xl font-semibold transition-all whitespace-nowrap flex items-center gap-1.5 ${
            filterMode === 'Completed'
              ? 'bg-emerald-600 text-white shadow-md shadow-emerald-600/30'
              : 'text-slate-400 hover:bg-slate-800 hover:text-slate-200'
          }`}
        >
          <CheckCircle2 className="w-3.5 h-3.5" /> 4. Cerrados ({completedCount})
        </button>

        {cancelledCount > 0 && (
          <button
            onClick={() => handleFilterClick('Cancelled')}
            className={`px-3.5 py-2 rounded-xl font-semibold transition-all whitespace-nowrap flex items-center gap-1.5 ${
              filterMode === 'Cancelled'
                ? 'bg-rose-600 text-white shadow-md shadow-rose-600/30'
                : 'text-slate-400 hover:bg-slate-800 hover:text-slate-200'
            }`}
          >
            <XCircle className="w-3.5 h-3.5" /> Cancelados ({cancelledCount})
          </button>
        )}

        <button
          onClick={() => handleFilterClick('all')}
          className={`px-3.5 py-2 rounded-xl font-semibold transition-all whitespace-nowrap ${
            filterMode === 'all'
              ? 'bg-indigo-600 text-white shadow-md shadow-indigo-600/30'
              : 'text-slate-400 hover:bg-slate-800 hover:text-slate-200'
          }`}
        >
          Histórico Completo
        </button>
      </div>

      {/* Cases List Grid */}
      {processedCases.length === 0 ? (
        <div className="bg-slate-900/60 border border-slate-800 rounded-3xl p-12 text-center space-y-3">
          <AlertCircle className="w-10 h-10 text-slate-600 mx-auto" />
          <h3 className="text-base font-semibold text-slate-300">
            No se encontraron casos para la vista seleccionada ({translateStatus(filterMode)})
          </h3>
          <p className="text-xs text-slate-500 max-w-md mx-auto">
            Ejecuta una solicitud en la pestaña <strong>"Simulador y Vivo"</strong> para asignar al mejor proveedor y registrar un nuevo caso en PostgreSQL.
          </p>
        </div>
      ) : (
        <div className="space-y-6">
          {processedCases.map((c) => {
            const isCompleted = c.status === 'Completed' || c.status === 'Cancelled';
            return (
              <div
                key={c.caseId}
                className={`border rounded-3xl p-6 shadow-xl space-y-5 transition-all ${
                  isCompleted
                    ? 'bg-slate-950/40 border-slate-900 opacity-75 hover:opacity-100'
                    : 'bg-slate-900/80 border-slate-800 hover:border-slate-700'
                }`}
              >
                
                {/* Top Case Bar */}
                <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 border-b border-slate-800/80 pb-4">
                  <div className="space-y-1">
                    <div className="flex items-center gap-3">
                      <span className={`font-mono text-sm font-bold ${isCompleted ? 'text-slate-400' : 'text-indigo-400'}`}>
                        {c.caseNumber}
                      </span>
                      {getStatusBadge(c.status)}
                    </div>
                    <p className="text-xs text-slate-400">
                      Solicitud ID: <span className="font-mono text-slate-300">{c.assistanceRequestId}</span> • Creado: {new Date(c.createdAt).toLocaleTimeString()}
                    </p>
                  </div>

                  {/* Dispatch Notification Alert */}
                  <div className="bg-emerald-950/40 border border-emerald-500/30 rounded-2xl px-4 py-2 text-xs flex items-center gap-2 text-emerald-300">
                    <Send className="w-4 h-4 text-emerald-400 shrink-0" />
                    <div>
                      <div className="font-semibold text-[11px]">Notificación a Proveedor Entregada</div>
                      <div className="text-[10px] text-slate-400 font-mono">SMS / Webhook ➔ {c.providerPhone}</div>
                    </div>
                  </div>
                </div>

                {/* Middle Section: Provider & Service Info */}
                <div className="grid grid-cols-1 md:grid-cols-4 gap-4 text-xs">
                  <div className="bg-slate-950/60 border border-slate-800/80 rounded-2xl p-4 space-y-1">
                    <div className="text-slate-400 font-semibold uppercase text-[10px] tracking-wider">Proveedor Asignado</div>
                    <div className="font-bold text-white text-sm">{c.providerName}</div>
                    <div className="text-indigo-400 font-mono text-[11px]">{c.providerPhone}</div>
                  </div>

                  <div className="bg-slate-950/60 border border-slate-800/80 rounded-2xl p-4 space-y-1">
                    <div className="text-slate-400 font-semibold uppercase text-[10px] tracking-wider">Tipo de Asistencia</div>
                    <div className="font-bold text-white text-sm">{c.serviceType}</div>
                    <div className="text-slate-400 text-[11px]">Distancia GPS: {c.distanceKm} km</div>
                  </div>

                  <div className="bg-slate-950/60 border border-slate-800/80 rounded-2xl p-4 space-y-1">
                    <div className="text-slate-400 font-semibold uppercase text-[10px] tracking-wider">ETA Estimado</div>
                    <div className="font-bold text-indigo-400 text-lg flex items-center gap-1">
                      <Clock className="w-4 h-4" /> {c.estimatedEtaMinutes} min
                    </div>
                    <div className="text-slate-400 text-[11px]">Optimizado por Algoritmo</div>
                  </div>

                  <div className="bg-slate-950/60 border border-slate-800/80 rounded-2xl p-4 space-y-1">
                    <div className="text-slate-400 font-semibold uppercase text-[10px] tracking-wider">Coordenadas Cliente</div>
                    <div className="font-mono text-slate-300 text-[11px] flex items-center gap-1">
                      <MapPin className="w-3.5 h-3.5 text-rose-400" /> {c.clientLatitude.toFixed(4)}, {c.clientLongitude.toFixed(4)}
                    </div>
                    <div className="text-emerald-400 text-[10px] font-semibold flex items-center gap-1">
                      <ShieldCheck className="w-3 h-3" /> Registrado en PostgreSQL
                    </div>
                  </div>
                </div>

                {/* Status Timeline Bar & Actions */}
                <div className="bg-slate-950/40 border border-slate-800/60 rounded-2xl p-4 space-y-4">
                  <div className="flex items-center justify-between">
                    <h4 className="font-semibold text-xs text-slate-300 uppercase tracking-wider">Línea de Tiempo del Servicio</h4>
                    
                    {/* Status Action Buttons */}
                    <div className="flex items-center gap-2">
                      {c.status === 'Assigned' && (
                        <button
                          onClick={() => onAdvanceStatus(c.caseId, 'EnRoute', 'Unidad en trayecto hacia el cliente')}
                          className="bg-amber-600 hover:bg-amber-500 text-white text-xs font-semibold px-4 py-2 rounded-xl flex items-center gap-1.5 shadow-lg shadow-amber-600/20 transition-all"
                        >
                          <Navigation className="w-3.5 h-3.5" /> Marcar En Camino
                        </button>
                      )}

                      {c.status === 'EnRoute' && (
                        <button
                          onClick={() => onAdvanceStatus(c.caseId, 'Arrived', 'Unidad en sitio con el cliente')}
                          className="bg-sky-600 hover:bg-sky-500 text-white text-xs font-semibold px-4 py-2 rounded-xl flex items-center gap-1.5 shadow-lg shadow-sky-600/20 transition-all"
                        >
                          <MapPin className="w-3.5 h-3.5" /> Marcar En Sitio
                        </button>
                      )}

                      {c.status === 'Arrived' && (
                        <button
                          onClick={() => onAdvanceStatus(c.caseId, 'Completed', 'Servicio finalizado exitosamente')}
                          className="bg-emerald-600 hover:bg-emerald-500 text-white text-xs font-semibold px-4 py-2 rounded-xl flex items-center gap-1.5 shadow-lg shadow-emerald-600/20 transition-all"
                        >
                          <CheckCircle2 className="w-3.5 h-3.5" /> Cerrar Servicio
                        </button>
                      )}

                      {c.status === 'Completed' && (
                        <span className="text-emerald-400 text-xs font-bold flex items-center gap-1 bg-emerald-500/10 border border-emerald-500/20 px-3 py-1.5 rounded-xl">
                          <CheckCircle2 className="w-4 h-4" /> Servicio Finalizado
                        </span>
                      )}
                    </div>
                  </div>

                  {/* Historical Audit Logs in Spanish */}
                  <div className="space-y-1.5">
                    {c.statusLogs?.map((log) => (
                      <div key={log.id} className="text-[11px] text-slate-400 flex items-center justify-between bg-slate-900/60 px-3 py-1.5 rounded-lg">
                        <span className="font-semibold text-slate-300">
                          {translateStatus(log.status)}: <span className="font-normal text-slate-400">{log.notes}</span>
                        </span>
                        <span className="font-mono text-[10px] text-slate-500">{new Date(log.timestamp).toLocaleTimeString()}</span>
                      </div>
                    ))}
                  </div>

                </div>

              </div>
            );
          })}
        </div>
      )}

    </div>
  );
};
