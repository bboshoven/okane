import { isAfter } from "date-fns/isAfter";
import { isBefore } from "date-fns/isBefore";
import type { LoginResult } from "../api/user.ts";
import { persisted } from "svelte-persisted-store";
import { get } from "svelte/store";

export type Theme = "light" | "dark";

export type Environment = {
  id: string;
  name: string;
};

export type UserState = {
  theme?: Theme;
  environment?: string;
  accessToken?: string;
  userId?: string;
  userName?: string;
  environments?: Environment[];
};

const systemTheme = (): Theme =>
  typeof window !== "undefined" && window.matchMedia("(prefers-color-scheme: dark)").matches
    ? "dark"
    : "light";

const initialState: UserState = { theme: systemTheme() };

const parseJwt = (token: string): { exp: number } => {
  var base64Url = token.split(".")[1];
  var base64 = base64Url.replace(/-/g, "+").replace(/_/g, "/");
  var jsonPayload = decodeURIComponent(
    window
      .atob(base64)
      .split("")
      .map(function (c) {
        return "%" + ("00" + c.charCodeAt(0).toString(16)).slice(-2);
      })
      .join("")
  );

  return JSON.parse(jsonPayload);
};

export function signoutState(): void {
  const theme = get(userState).theme;
  userState.reset();
  if (theme) {
    setTheme(theme);
  }
}

export function validateToken(): boolean {
  const state = get(userState);
  if (state.accessToken) {
    const exp = new Date(parseJwt(state.accessToken).exp * 1000);
    if (isAfter(exp, new Date())) {
      return true;
    }
    if (isBefore(exp, new Date())) {
      signoutState();
      return false;
    }
  }
  return false;
}

export function setLoginState(state: LoginResult) {
  userState.update((value) => {
    value.accessToken = state.accessToken;
    value.environment = state.currentEnvironmentId;
    value.userId = state.userId;
    value.userName = state.userName;
    return value;
  })
}

export function setAccessToken(accessToken: string): void {
  userState.update((value) => {
    value.accessToken = accessToken;
    return value;
  })
}

export function setTheme(theme: Theme): void {
  userState.update((value) => {
    value.theme = theme;
    return value;
  })
}

export function setEnvironment(environment: string): void {
  userState.update((value) => {
    value.environment = environment;
    return value;
  })
}

// export const userState = $state(initialState)

export const userState = persisted('userState', initialState)
