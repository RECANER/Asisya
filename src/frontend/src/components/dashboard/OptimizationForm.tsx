import React, { useState } from 'react';
import { Zap, CheckCircle2 } from 'lucide-react';
import { OptimizationRequestPayload, OptimizationResult } from '../../types';

interface OptimizationFormProps {
  optimizing: boolean;
  isConnected: boolean;
  optimizationResult: OptimizationResult | null;
  onSubmit: (payload: OptimizationRequestPayload) => void;
}

export const OptimizationForm: React.FC<OptimizationFormProps> = ({
  optimizing,
  isConnected,
  optimizationResult,
  onSubmit
}) => {
  const [serviceType, setServiceType] = useState<string>('TowTruck');
  const [clientLat, setClientLat] = useState<number>(4.6500);
  const [clientLon, setClientLon] = useState<number>(-74.0500);
  const [searchRadiusKm, setSearchRadiusKm] = useState<number>(25.0);

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSubmit({
      assistanceRequestId: 'a1b2c3d4-e5f6-7890-abcd-ef1234567890',
      serviceType,
      clientLatitude: clientLat,
      clientLongitude: clientLon,
      searchRadiusKm
    });
  };

  return (
    <div className="bg-slate-900/70 border border-slate-800 rounded-2xl p-6 shadow-xl flex flex-col justify-between">
      <form onSubmit={handleSubmit} className="space-y-4">
        <div className="flex items-center gap-2 mb-2">
          <Zap className="w-5 h-5 text-amber-400" />
          <h2 className="font-bold text-lg text-white">Simulador de Asignación</h2>
        </div>
        <p className="text-xs text-slate-400 mb-4">
          Prueba la selección inteligente enviando una solicitud real a la API .NET 8 y PostgreSQL.
        </p>

        <div className="space-y-4 text-xs">
          <div>
            <label className="block text-slate-300 mb-1 font-semibold">Tipo de Asistencia</label>
            <select
              value={serviceType}
              onChange={(e) => setServiceType(e.target.value)}
              className="w-full bg-slate-950 border border-slate-800 rounded-xl p-2.5 text-slate-200 focus:border-indigo-500 focus:outline-none"
            >
              <option value="TowTruck">Grúa (TowTruck)</option>
              <option value="Locksmith">Cerrajería (Locksmith)</option>
              <option value="BatteryAux">Auxilio Batería (BatteryAux)</option>
            </select>
          </div>

          <div>
            <label className="block text-slate-300 mb-1 font-semibold">Latitud Cliente (GPS)</label>
            <input
              type="number"
              step="0.0001"
              value={clientLat}
              onChange={(e) => setClientLat(parseFloat(e.target.value))}
              className="w-full bg-slate-950 border border-slate-800 rounded-xl p-2.5 text-slate-200"
            />
          </div>

          <div>
            <label className="block text-slate-300 mb-1 font-semibold">Longitud Cliente (GPS)</label>
            <input
              type="number"
              step="0.0001"
              value={clientLon}
              onChange={(e) => setClientLon(parseFloat(e.target.value))}
              className="w-full bg-slate-950 border border-slate-800 rounded-xl p-2.5 text-slate-200"
            />
          </div>

          <div>
            <label className="block text-slate-300 mb-1 font-semibold">Radio de Búsqueda (Km)</label>
            <input
              type="number"
              step="1"
              value={searchRadiusKm}
              onChange={(e) => setSearchRadiusKm(parseFloat(e.target.value))}
              className="w-full bg-slate-950 border border-slate-800 rounded-xl p-2.5 text-slate-200"
            />
          </div>
        </div>

        <div className="pt-2">
          <button
            type="submit"
            disabled={optimizing || !isConnected}
            className="w-full bg-gradient-to-r from-indigo-600 to-violet-600 hover:from-indigo-500 hover:to-violet-500 text-white font-semibold py-3 rounded-xl shadow-lg shadow-indigo-600/30 flex items-center justify-center gap-2 disabled:opacity-50 transition-all"
          >
            {optimizing ? (
              <span>Calculando Algoritmo...</span>
            ) : (
              <>
                <Zap className="w-4 h-4" /> Ejecutar POST /optimize
              </>
            )}
          </button>
        </div>
      </form>

      {/* Optimization Result Card */}
      {optimizationResult && (
        <div className="mt-4 bg-emerald-950/40 border border-emerald-500/30 rounded-xl p-4 text-xs space-y-2 animate-fade-in">
          <div className="flex items-center gap-2 text-emerald-400 font-bold">
            <CheckCircle2 className="w-4 h-4" /> Proveedor Óptimo Asignado en Postgres
          </div>
          <div className="text-slate-200 font-medium text-sm">{optimizationResult.name}</div>
          <div className="grid grid-cols-2 gap-2 text-slate-400">
            <div>Distancia: <span className="text-white font-semibold">{optimizationResult.distanceKm} km</span></div>
            <div>ETA: <span className="text-indigo-400 font-semibold">{optimizationResult.estimatedEtaMinutes} min</span></div>
            <div>Rating: <span className="text-amber-400 font-semibold">{optimizationResult.rating} ★</span></div>
            <div>Score: <span className="text-emerald-400 font-semibold">{optimizationResult.optimizationScore}</span></div>
          </div>
        </div>
      )}
    </div>
  );
};
