export interface AvailableProvider {
  providerId: string;
  name: string;
  phone: string;
  serviceType: string;
  latitude: number;
  longitude: number;
  isAvailable: boolean;
  rating: number;
}

export interface ProviderDetail {
  providerId: string;
  name: string;
  phone: string;
  serviceType: string;
  latitude: number;
  longitude: number;
  isAvailable: boolean;
  rating: number;
  createdAt: string;
  lastAssignedAt?: string;
}

export interface CreateProviderPayload {
  name: string;
  phone: string;
  serviceType: string;
  latitude: number;
  longitude: number;
  rating: number;
}

export interface UpdateProviderPayload {
  name: string;
  phone: string;
  serviceType: string;
  latitude: number;
  longitude: number;
  rating: number;
  isAvailable: boolean;
}

export interface OptimizationRequestPayload {
  assistanceRequestId: string;
  serviceType: string;
  clientLatitude: number;
  clientLongitude: number;
  searchRadiusKm: number;
}

export interface OptimizationResult {
  providerId: string;
  name: string;
  phone: string;
  serviceType: string;
  distanceKm: number;
  estimatedEtaMinutes: number;
  rating: number;
  optimizationScore: number;
  assignedAt: string;
}

export interface AuthResponse {
  token: string;
  email: string;
  role: string;
  expiresAt: string;
}
