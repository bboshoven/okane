import { get } from ".";
import { periodFromString, type Pool } from "./pools";

export type ServerAppState = {
  accounts: Account[];
  pools: Pool[];
};

export type Account = {
  main: boolean;
  name: string;
  number: string;
  total: number;
  changedAt: string;
  createdAt: string;
  deletedAt: string;
  id: string;
};

export async function fetchAppState(): Promise<ServerAppState> {
  const state = await get<{}, ServerAppState>("/dashboard/overview", {});
  return {
    ...state,
    pools: state.pools.map((pool) => {
      if (!pool.period) return pool;
      const [interval, intervalType] = periodFromString(pool.period);
      return { ...pool, interval, intervalType };
    }),
  };
}
