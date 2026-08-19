import { axiosClient } from './axiosClient';
import {
  AvailableProvider,
  ProviderDetail,
  CreateProviderPayload,
  UpdateProviderPayload,
  OptimizationRequestPayload,
  OptimizationResult,
  AuthResponse
} from '../types';

export const loginUser = async (email: string, password: string): Promise<AuthResponse> => {
  const response = await axiosClient.post<AuthResponse>('/auth/login', { email, password });
  return response.data;
};

export const fetchAvailableProviders = async (serviceType?: string): Promise<AvailableProvider[]> => {
  const endpoint = serviceType && serviceType !== 'All' 
    ? `/provideroptimizer/providers/available?serviceType=${serviceType}`
    : '/provideroptimizer/providers/available';
    
  const response = await axiosClient.get<AvailableProvider[]>(endpoint);
  return response.data;
};

export const fetchAllProviders = async (): Promise<ProviderDetail[]> => {
  const response = await axiosClient.get<ProviderDetail[]>('/providers');
  return response.data;
};

export const createProvider = async (payload: CreateProviderPayload): Promise<ProviderDetail> => {
  const response = await axiosClient.post<ProviderDetail>('/providers', payload);
  return response.data;
};

export const updateProvider = async (id: string, payload: UpdateProviderPayload): Promise<ProviderDetail> => {
  const response = await axiosClient.put<ProviderDetail>(`/providers/${id}`, payload);
  return response.data;
};

export const deleteProvider = async (id: string): Promise<void> => {
  await axiosClient.delete(`/providers/${id}`);
};

export const optimizeProvider = async (payload: OptimizationRequestPayload): Promise<OptimizationResult> => {
  const response = await axiosClient.post<OptimizationResult>('/provideroptimizer/optimize', payload);
  return response.data;
};
