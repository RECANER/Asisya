import React from 'react';
import { RefreshCw, MapPin, Clock } from 'lucide-react';
import { AvailableProvider } from '../../types';

interface ProviderTableProps {
  providers: AvailableProvider[];
  loading: boolean;
  filterType: string;
  onFilterChange: (newFilter: string) => void;
  onRefresh: () => void;
}

export const ProviderTable: React.FC<ProviderTableProps> = ({
  providers,
  loading,
  filterType,
  onFilterChange,
  onRefresh
}) => {
  return (
    <div className="lg:col-span-2 bg-slate-900/70 border border-slate-800 rounded-2xl p-6 shadow-xl flex flex-col">
      <div className="flex items-center justify-between mb-4">
        <div>
          <h2 className="font-bold text-lg text-white">Estado de Proveedores en PostgreSQL</h2>
          <p className="text-xs text-slate-400">Consulta directa de la tabla `providers` ({providers.length} registros cargados)</p>
        </div>

        <div className="flex items-center gap-2">
          <select
            value={filterType}
            onChange={(e) => onFilterChange(e.target.value)}
            className="bg-slate-950 border border-slate-800 rounded-xl px-3 py-1.5 text-xs text-slate-200"
          >
            <option value="All">Todos los servicios</option>
            <option value="TowTruck">Grúas</option>
            <option value="Locksmith">Cerrajería</option>
            <option value="BatteryAux">Batería</option>
          </select>

          <button
            onClick={onRefresh}
            className="p-2 bg-slate-800 hover:bg-slate-700 rounded-xl text-slate-300 transition-colors"
            title="Refrescar desde PostgreSQL"
          >
            <RefreshCw className={`w-4 h-4 ${loading ? 'animate-spin' : ''}`} />
          </button>
        </div>
      </div>

      <div className="overflow-x-auto flex-1">
        <table className="w-full text-left border-collapse text-xs">
          <thead>
            <tr className="border-b border-slate-800 text-slate-400 uppercase tracking-wider">
              <th className="py-3 px-3">Proveedor</th>
              <th className="py-3 px-3">Servicio</th>
              <th className="py-3 px-3">Ubicación GPS</th>
              <th className="py-3 px-3">Rating</th>
              <th className="py-3 px-3">Estado DB</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-800/50 text-slate-300">
            {providers.length === 0 ? (
              <tr>
                <td colSpan={5} className="py-8 text-center text-slate-500">
                  {loading ? 'Cargando datos desde PostgreSQL...' : 'No hay proveedores cargados. Revisa la conexión a la API.'}
                </td>
              </tr>
            ) : (
              providers.map((p) => (
                <tr key={p.providerId} className="hover:bg-slate-800/30 transition-colors">
                  <td className="py-3 px-3 font-semibold text-white">
                    {p.name}
                    <div className="text-[10px] text-slate-500 font-mono">{p.phone}</div>
                  </td>
                  <td className="py-3 px-3">
                    <span className="bg-indigo-500/10 text-indigo-400 border border-indigo-500/20 px-2 py-0.5 rounded-full text-[10px] font-semibold">
                      {p.serviceType}
                    </span>
                  </td>
                  <td className="py-3 px-3 font-mono text-[11px]">
                    <div className="flex items-center gap-1 text-slate-400">
                      <MapPin className="w-3 h-3 text-rose-400" /> {p.latitude.toFixed(4)}, {p.longitude.toFixed(4)}
                    </div>
                  </td>
                  <td className="py-3 px-3 font-bold text-amber-400">
                    {p.rating} ★
                  </td>
                  <td className="py-3 px-3">
                    {p.isAvailable ? (
                      <span className="inline-flex items-center gap-1 bg-emerald-500/10 text-emerald-400 border border-emerald-500/20 px-2.5 py-1 rounded-full font-semibold">
                        <span className="w-1.5 h-1.5 rounded-full bg-emerald-400"></span> Disponible
                      </span>
                    ) : (
                      <span className="inline-flex items-center gap-1 bg-amber-500/10 text-amber-400 border border-amber-500/20 px-2.5 py-1 rounded-full font-semibold">
                        <Clock className="w-3 h-3" /> En Asistencia
                      </span>
                    )}
                  </td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
};
