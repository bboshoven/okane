import { post } from "./index.ts";
import { setLoginState } from "../state/userState.svelte.ts";

export type EnvironmentViewModel = {
  purpose: string;
  company?: string;
  id: string;
  createdAt: string;
  changedAt: string;
  deletedAt?: string;
};

export type LoginResult = {
  userId: string;
  userName: string;
  currentEnvironmentId: string;
  accessToken: string;
  environments: EnvironmentViewModel[];
};

export type RegisterResult = {
  userId: string;
};

export type LoginFormData = {
  userName: string;
  password: string;
  rememberMe: boolean;
};

export interface RegisterData {
  userName: string;
  password: string;
  repeatPassword: string;
}

export async function login(data: LoginFormData): Promise<LoginResult> {
  const result = await post<LoginFormData, LoginResult>("/user/signin", data);
  setLoginState(result);
  return result;
}

export async function register(data: RegisterData): Promise<RegisterResult> {
  return await post<RegisterData, RegisterResult>("/user/register", data);
}
