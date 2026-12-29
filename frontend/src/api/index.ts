import axios, { type RawAxiosRequestHeaders } from "axios";
import { userState } from "../state/userState.svelte";
import { get as getStore } from "svelte/store";

const getFullUrl = (url: string) => {
  return `${import.meta.env.VITE_API}${url}`;
};

export async function get<T = any, R = any>(url: string, data?: T): Promise<R> {
  const headers: RawAxiosRequestHeaders = {
    Accept: "application/json",
    "Content-Type": "application/json",
  };
  const accessToken = getStore(userState).accessToken;
  if (accessToken) {
    headers["Authorization"] = `Bearer ${accessToken}`;
  }
  const queryString = data
    ? Object.keys(data)
        .map(
          (i, index) =>
            `${index === 0 ? "?" : "&"}${i}=${encodeURIComponent(
              (data as any)[i],
            )}`,
        )
        .join()
    : undefined;
  const response = await axios.get(getFullUrl(url) + queryString, {
    headers: headers,
  });
  return response.data as R;
}

export async function post<T = any, R = any>(
  url: string,
  data?: T,
): Promise<R> {
  const headers: RawAxiosRequestHeaders = {
    Accept: "application/json",
    ...(data instanceof FormData ? {} : { "Content-Type": "application/json" }),
  };
  const accessToken = getStore(userState).accessToken;
  if (accessToken) {
    headers["Authorization"] = `Bearer ${accessToken}`;
  }
  const response = await axios.post(getFullUrl(url), data, {
    headers: headers,
  });
  return response.data as R;
}

export async function put<T = any, R = any>(url: string, data?: T): Promise<R> {
  const headers: RawAxiosRequestHeaders = {
    Accept: "application/json",
    "Content-Type": "application/json",
  };
  const accessToken = getStore(userState).accessToken;
  if (accessToken) {
    headers["Authorization"] = `Bearer ${accessToken}`;
  }
  const response = await axios.put(getFullUrl(url), data, {
    headers: headers,
  });
  return response.data as R;
}

export async function remove<R = any>(url: string): Promise<R | null> {
  const headers: RawAxiosRequestHeaders = {};
  const accessToken = getStore(userState).accessToken;
  if (accessToken) {
    headers["Authorization"] = `Bearer ${accessToken}`;
  }
  const response = await axios.delete(getFullUrl(url), {
    headers: headers,
  });
  if (response.data) {
    return response.data as R;
  }
  return null;
}
