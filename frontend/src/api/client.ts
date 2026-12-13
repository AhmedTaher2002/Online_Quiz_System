import axios from 'axios';

export interface ApiEnvelope<T> {
  data: T;
  isSuccess: boolean;
  isError: number;
  message: string;
}

export class ApiError extends Error {
  constructor(message: string, public code: number) {
    super(message);
    this.name = 'ApiError';
  }
}

export const TOKEN_KEY = 'examination.token';

const client = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? '/api'
});

client.interceptors.request.use((config) => {
  const token = localStorage.getItem(TOKEN_KEY);
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

export async function unwrap<T>(request: Promise<{ data: ApiEnvelope<T> }>): Promise<T> {
  try {
    const response = await request;
    const envelope = response.data;

    if (!envelope.isSuccess) {
      throw new ApiError(envelope.message || 'The server rejected this request.', envelope.isError);
    }

    return envelope.data;
  } catch (error) {
    if (error instanceof ApiError) {
      throw error;
    }

    const failure = error as {
      message?: string;
      response?: { status?: number; data?: { title?: string; message?: string; errors?: Record<string, string[]> } };
    };

    const validation = failure.response?.data?.errors;
    const firstValidation = validation ? Object.values(validation).flat()[0] : undefined;

    throw new ApiError(
      firstValidation ?? failure.response?.data?.title ?? failure.response?.data?.message ?? failure.message ?? 'Something went wrong.',
      failure.response?.status ?? 0
    );
  }
}

/**
 * The API answers "nothing found" with isSuccess = false. For list endpoints that is an
 * empty collection, not a failure, so those specific error codes become an empty array.
 */
const EMPTY_RESULT_CODES = new Set([1200, 1300, 1401, 1501, 1601, 1700]);

export async function unwrapList<T>(request: Promise<{ data: ApiEnvelope<T[]> }>): Promise<T[]> {
  try {
    return await unwrap<T[]>(request);
  } catch (error) {
    if (error instanceof ApiError && EMPTY_RESULT_CODES.has(error.code)) {
      return [];
    }
    throw error;
  }
}

export default client;
