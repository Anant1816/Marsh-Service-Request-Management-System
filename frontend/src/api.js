import axios from 'axios';

const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || 'https://localhost:5193/api/ITSRPAPI',
  timeout: 30000,
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('marsh_token');
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

export function getErrorMessage(error, fallback = 'Something went wrong. Please try again.') {
  return error?.response?.data?.message
    || error?.response?.data?.title
    || error?.message
    || fallback;
}

export default api;
