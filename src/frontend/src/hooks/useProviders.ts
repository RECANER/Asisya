import { useState, useEffect, useCallback } from 'react';
import { AvailableProvider, OptimizationRequestPayload, OptimizationResult } from '../types';
import { fetchAvailableProviders, optimizeProvider } from '../api/providerService';

export const useProviders = (initialFilter = 'All') => {
  const [providers, setProviders] = useState<AvailableProvider[]>([]);
  const [filterType, setFilterType] = useState<string>(initialFilter);
  const [loading, setLoading] = useState<boolean>(false);
  const [isConnected, setIsConnected] = useState<boolean>(false);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);

  const [optimizing, setOptimizing] = useState<boolean>(false);
  const [optimizationResult, setOptimizationResult] = useState<OptimizationResult | null>(null);

  const [apiUrl, setApiUrl] = useState<string>(
    localStorage.getItem('asisya_api_url') || 'http://localhost:5000/api/v1'
  );

  const loadProviders = useCallback(async () => {
    setLoading(true);
    setErrorMsg(null);
    try {
      const data = await fetchAvailableProviders(filterType);
      setProviders(data);
      setIsConnected(true);
    } catch (err: any) {
      setIsConnected(false);
      setErrorMsg('No se pudo conectar con la API de PostgreSQL. Verifica que el puerto en Visual Studio sea el correcto (5000 o 60561).');
    } finally {
      setLoading(false);
    }
  }, [filterType, apiUrl]);

  useEffect(() => {
    loadProviders();
  }, [loadProviders]);

  const updateApiUrl = (newUrl: string) => {
    const cleanUrl = newUrl.trim().replace(/\/+$/, '');
    setApiUrl(cleanUrl);
    localStorage.setItem('asisya_api_url', cleanUrl);
    loadProviders();
  };

  const runOptimization = async (payload: OptimizationRequestPayload) => {
    setOptimizing(true);
    setOptimizationResult(null);
    try {
      const result = await optimizeProvider(payload);
      setOptimizationResult(result);
      await loadProviders();
      return result;
    } catch (err: any) {
      let msg = err.response?.data?.Message || err.response?.data?.message;
      if (!msg) {
        if (err.response?.status === 401) {
          msg = '⚠️ Tu sesión JWT caducó o la API se reinició. Haz clic en el botón "Salir" arriba a la derecha e inicia sesión de nuevo.';
        } else if (err.response?.status === 404) {
          msg = '⚠️ No se encontraron proveedores disponibles para el tipo de servicio o radio especificado.';
        } else {
          msg = `⚠️ Error de conexión (${err.message}). Verifica que la API esté corriendo en ${apiUrl}.`;
        }
      }
      alert(msg);
      throw err;
    } finally {
      setOptimizing(false);
    }
  };

  return {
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
  };
};
