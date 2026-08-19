import React, { useState, useEffect } from 'react';
import { X, Save, PlusCircle, Check } from 'lucide-react';
import { ProviderDetail, CreateProviderPayload, UpdateProviderPayload } from '../../types';

interface ProviderModalProps {
  isOpen: boolean;
  providerToEdit: ProviderDetail | null;
  onClose: () => void;
  onSaveCreate: (payload: CreateProviderPayload) => Promise<void>;
  onSaveUpdate: (id: string, payload: UpdateProviderPayload) => Promise<void>;
}

export const ProviderModal: React.FC<ProviderModalProps> = ({
  isOpen,
  providerToEdit,
  onClose,
  onSaveCreate,
  onSaveUpdate
}) => {
  const [name, setName] = useState('');
  const [phone, setPhone] = useState('');
  const [serviceType, setServiceType] = useState('TowTruck');
  const [latitude, setLatitude] = useState(4.6500);
  const [longitude, setLongitude] = useState(-74.0500);
  const [rating, setRating] = useState(5.0);
  const [isAvailable, setIsAvailable] = useState(true);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    if (providerToEdit) {
      setName(providerToEdit.name);
      setPhone(providerToEdit.phone);
      setServiceType(providerToEdit.serviceType);
      setLatitude(providerToEdit.latitude);
      setLongitude(providerToEdit.longitude);
      setRating(providerToEdit.rating);
      setIsAvailable(providerToEdit.isAvailable);
    } else {
      setName('');
      setPhone('+57300');
      setServiceType('TowTruck');
      setLatitude(4.6500);
      setLongitude(-74.0500);
      setRating(5.0);
      setIsAvailable(true);
    }
  }, [providerToEdit, isOpen]);

  if (!isOpen) return null;

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    try {
      if (providerToEdit) {
        await onSaveUpdate(providerToEdit.providerId, {
          name,
          phone,
          serviceType,
          latitude,
          longitude,
          rating,
          isAvailable
        });
      } else {
        await onSaveCreate({
          name,
          phone,
          serviceType,
          latitude,
          longitude,
          rating
        });
      }
      onClose();
    } catch (err: any) {
      alert(err.response?.data?.message || 'Error al guardar el proveedor.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-slate-950/80 backdrop-blur-sm animate-fade-in">
      <div className="bg-slate-900 border border-slate-800 rounded-3xl p-6 w-full max-w-lg shadow-2xl space-y-5">
        
        {/* Header */}
        <div className="flex items-center justify-between border-b border-slate-800 pb-4">
          <div className="flex items-center gap-2">
            {providerToEdit ? <Save className="w-5 h-5 text-indigo-400" /> : <PlusCircle className="w-5 h-5 text-emerald-400" />}
            <h2 className="font-bold text-lg text-white">
              {providerToEdit ? 'Editar Proveedor' : 'Nuevo Proveedor de Asistencia'}
            </h2>
          </div>
          <button
            onClick={onClose}
            className="p-1 rounded-lg text-slate-400 hover:text-white hover:bg-slate-800 transition-colors"
          >
            <X className="w-5 h-5" />
          </button>
        </div>

        {/* Form */}
        <form onSubmit={handleSubmit} className="space-y-4 text-xs">
          <div>
            <label className="block text-slate-300 mb-1 font-semibold">Nombre del Proveedor / Empresa</label>
            <input
              type="text"
              required
              value={name}
              onChange={(e) => setName(e.target.value)}
              className="w-full bg-slate-950 border border-slate-800 rounded-xl p-2.5 text-slate-200 focus:border-indigo-500 focus:outline-none"
              placeholder="Ej: Grúas Express Chapinero"
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-slate-300 mb-1 font-semibold">Teléfono de Contacto</label>
              <input
                type="text"
                required
                value={phone}
                onChange={(e) => setPhone(e.target.value)}
                className="w-full bg-slate-950 border border-slate-800 rounded-xl p-2.5 text-slate-200 focus:border-indigo-500 focus:outline-none font-mono"
                placeholder="+573001234567"
              />
            </div>

            <div>
              <label className="block text-slate-300 mb-1 font-semibold">Tipo de Servicio</label>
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
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-slate-300 mb-1 font-semibold">Latitud (GPS)</label>
              <input
                type="number"
                step="0.0001"
                required
                value={latitude}
                onChange={(e) => setLatitude(parseFloat(e.target.value))}
                className="w-full bg-slate-950 border border-slate-800 rounded-xl p-2.5 text-slate-200 font-mono"
              />
            </div>

            <div>
              <label className="block text-slate-300 mb-1 font-semibold">Longitud (GPS)</label>
              <input
                type="number"
                step="0.0001"
                required
                value={longitude}
                onChange={(e) => setLongitude(parseFloat(e.target.value))}
                className="w-full bg-slate-950 border border-slate-800 rounded-xl p-2.5 text-slate-200 font-mono"
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-slate-300 mb-1 font-semibold">Rating (1.0 - 5.0)</label>
              <input
                type="number"
                step="0.1"
                min="1.0"
                max="5.0"
                required
                value={rating}
                onChange={(e) => setRating(parseFloat(e.target.value))}
                className="w-full bg-slate-950 border border-slate-800 rounded-xl p-2.5 text-amber-400 font-bold"
              />
            </div>

            {providerToEdit && (
              <div>
                <label className="block text-slate-300 mb-1 font-semibold">Estado de Disponibilidad</label>
                <button
                  type="button"
                  onClick={() => setIsAvailable(!isAvailable)}
                  className={`w-full py-2.5 px-3 rounded-xl font-semibold flex items-center justify-center gap-2 border transition-all ${
                    isAvailable
                      ? 'bg-emerald-500/10 text-emerald-400 border-emerald-500/30'
                      : 'bg-amber-500/10 text-amber-400 border-amber-500/30'
                  }`}
                >
                  <Check className={`w-4 h-4 ${isAvailable ? 'opacity-100' : 'opacity-0'}`} />
                  {isAvailable ? 'Disponible' : 'En Asistencia'}
                </button>
              </div>
            )}
          </div>

          <div className="pt-4 border-t border-slate-800 flex items-center justify-end gap-3">
            <button
              type="button"
              onClick={onClose}
              className="px-4 py-2.5 rounded-xl border border-slate-700 text-slate-300 hover:bg-slate-800 transition-colors"
            >
              Cancelar
            </button>
            <button
              type="submit"
              disabled={submitting}
              className="px-5 py-2.5 rounded-xl bg-indigo-600 hover:bg-indigo-500 text-white font-semibold shadow-lg shadow-indigo-600/30 transition-all disabled:opacity-50"
            >
              {submitting ? 'Guardando...' : providerToEdit ? 'Guardar Cambios' : 'Crear Proveedor'}
            </button>
          </div>
        </form>

      </div>
    </div>
  );
};
