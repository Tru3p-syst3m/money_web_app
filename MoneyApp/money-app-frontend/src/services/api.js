import axios from 'axios';

const API_BASE_URL = 'http://localhost:5210/api';

const api = axios.create({
  baseURL: API_BASE_URL,
});

api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

export const register = async (userData) => {
  try {
    const response = await api.post('/auth/register', userData);
    if (response.data.Token) {
      localStorage.setItem('token', response.data.Token);
    }
    return response.data;
  } catch (error) {
    console.error('Registration error:', error);
    throw error;
  }
};

export const login = async (userData) => {
  try {
    const response = await api.post('/auth/login', userData);
    if (response.data.Token) {
      localStorage.setItem('token', response.data.Token);
    } else if (response.data.token) {
      localStorage.setItem('token', response.data.token);
    }
    return response.data;
  } catch (error) {
    console.error('Login error:', error);
    throw error;
  }
};

export const logout = () => {
  localStorage.removeItem('token');
};

export const getCurrentUser = () => {
  const token = localStorage.getItem('token');
  if (!token) return null;

  try {
    const payloadBase64 = token.split('.')[1];
    if (!payloadBase64) return null;
    const payload = JSON.parse(atob(payloadBase64));
    return payload;
  } catch (error) {
    console.error('Token decoding error:', error);
    return null;
  }
};

export const getUserProfile = async () => {
  try {
    const response = await api.get('/user/profile');
    return response.data;
  } catch (error) {
    console.error('Get user profile error:', error);
    throw error;
  }
};

export const getUserBalance = async () => {
  try {
    const response = await api.get('/user/balance');
    return response.data;
  } catch (error) {
    console.error('Get balance error:', error);
    throw error;
  }
};

export const getTransactions = async () => {
  try {
    const response = await api.get('/transactions');
    return response.data;
  } catch (error) {
    console.error('Get transactions error:', error);
    throw error;
  }
};

export const getTransactionById = async (id) => {
  try {
    const response = await api.get(`/transactions/${id}`);
    return response.data;
  } catch (error) {
    console.error('Get transaction error:', error);
    throw error;
  }
};

export const addTransaction = async (transactionData) => {
  try {
    const response = await api.post('/transactions', transactionData);
    return response.data;
  } catch (error) {
    console.error('Add transaction error:', error);
    throw error;
  }
};

export const deleteTransaction = async (id) => {
  try {
    const response = await api.delete(`/transactions/${id}`);
    return response.data;
  } catch (error) {
    console.error('Delete transaction error:', error);
    throw error;
  }
};

export const getTransactionsByPeriod = async (startDate, endDate) => {
  try {
    const response = await api.get('/transactions/period', {
      params: { startDate, endDate }
    });
    return response.data;
  } catch (error) {
    console.error('Get transactions by period error:', error);
    throw error;
  }
};