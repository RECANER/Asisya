import { axiosClient } from './axiosClient';

export interface CaseStatusLog {
  id: string;
  status: string;
  notes?: string;
  timestamp: string;
}

export interface AssistanceCase {
  caseId: string;
  caseNumber: string;
  assistanceRequestId: string;
  providerId: string;
  providerName: string;
  providerPhone: string;
  serviceType: string;
  clientLatitude: number;
  clientLongitude: number;
  distanceKm: number;
  estimatedEtaMinutes: number;
  status: 'Assigned' | 'EnRoute' | 'Arrived' | 'Completed' | 'Cancelled';
  notificationSent: boolean;
  notificationSentAt: string;
  createdAt: string;
  updatedAt?: string;
  completedAt?: string;
  statusLogs: CaseStatusLog[];
}

export const fetchAllCases = async (): Promise<AssistanceCase[]> => {
  const response = await axiosClient.get<AssistanceCase[]>('/assistancecases');
  return response.data;
};

export const updateCaseStatus = async (caseId: string, status: string, notes?: string): Promise<AssistanceCase> => {
  const response = await axiosClient.put<AssistanceCase>(`/assistancecases/${caseId}/status`, {
    status,
    notes
  });
  return response.data;
};
