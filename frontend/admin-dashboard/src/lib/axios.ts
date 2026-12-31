import axios from "axios";
import { env } from "process";


export const api = axios.create({
  baseURL: process.env.NEXT_PUBLIC_API_UR, //for example "https://jsonplaceholder.typicode.com",
  headers: {
    "Content-Type": "application/json",
  },
  timeout: 5000,
  withCredentials: true,

});


let refreshPromise : Promise<void> | null = null;

api.interceptors.response.use(
  (response) => response,

  async(error) => {
     const originalRequest = error.config;

     if (
       error.response?.status !== 401 ||
       !originalRequest ||
       originalRequest._retry ||
       originalRequest.url?.startsWith("/auth/")
     ) {
       return Promise.reject(error);
     }

      originalRequest._retry = true;
      
      try {
        if (!refreshPromise) {
          refreshPromise = axios
            .post("/api/auth/refresh", null, {
              withCredentials: true,
              timeout: 15_000,
            })
            .then(() => undefined)
            .finally(() => {
              refreshPromise = null;
            });
        }

        await refreshPromise;

        // Next.js now has the refreshed access-token cookie.
        return api(originalRequest);
      } catch (refreshError) {
        return Promise.reject(refreshError);
      };
  }
)

declare module "axios" {
  export interface AxiosRequestConfig {
    _retry?: boolean;
  }
}