import axios from 'axios';

const getInitialBaseUrl = () => {
  return localStorage.getItem('asisya_api_url') || 'http://localhost:5000/api/v1';
};

export const axiosClient = axios.create({
  baseURL: getInitialBaseUrl(),
  timeout: 5000,
  headers: {
    'Content-Type': 'application/json'
  }
});

// Request Interceptor: Automatically inject JWT Bearer Token if present
axiosClient.interceptors.request.use((config) => {
  const token = localStorage.getItem('asisya_token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  
  // Dynamically update baseURL if changed in localStorage
  const currentBaseUrl = localStorage.getItem('asisya_api_url') || 'http://localhost:5000/api/v1';
  config.baseURL = currentBaseUrl;
  
  return config;
}, (error) => {
  return Promise.reject(error);
});
