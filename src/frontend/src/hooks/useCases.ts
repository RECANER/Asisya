import { useState, useEffect, useCallback } from 'react';
import { AssistanceCase, fetchAllCases, updateCaseStatus } from '../api/caseService';

export const useCases = () => {
  const [cases, setCases] = useState<AssistanceCase[]>([]);
  const [loading, setLoading] = useState<boolean>(false);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);

  const loadCases = useCallback(async () => {
    setLoading(true);
    setErrorMsg(null);
    try {
      const data = await fetchAllCases();
      setCases(data);
    } catch (err: any) {
      setErrorMsg('No se pudieron obtener los casos de asistencia desde PostgreSQL.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadCases();
  }, [loadCases]);

  const advanceStatus = async (caseId: string, nextStatus: string, notes?: string) => {
    try {
      await updateCaseStatus(caseId, nextStatus, notes);
      await loadCases();
    } catch (err: any) {
      let serverMessage = err.response?.data?.Message || err.response?.data?.message;
      
      if (err.response?.status === 404) {
        serverMessage = `⚠️ El caso seleccionado pertenecía a una sesión anterior y no existe en PostgreSQL. Hemos actualizado la lista de casos automáticamente.`;
        await loadCases(); // Refresh list to automatically purge stale cases from UI
      } else if (!serverMessage) {
        if (err.response?.status === 401) {
          serverMessage = '⚠️ Tu sesión JWT ha expirado o la API se reinició. Por favor, haz clic en el botón "Salir" arriba a la derecha e inicia sesión nuevamente.';
        } else {
          serverMessage = `⚠️ Error al actualizar el estado (${err.message}). Verifica que la API esté activa.`;
        }
      }
      
      alert(serverMessage);
      throw err;
    }
  };

  return {
    cases,
    loading,
    errorMsg,
    loadCases,
    advanceStatus
  };
};
