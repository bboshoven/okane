import { get, post, put, remove } from ".";

export type PoolQueryOptions = {
  includeDeleted?: boolean;
  poolId?: string;
  after?: string;
  includeClosed?: boolean;
};

export type PoolType = "Expense" | "Savings" | "Income";

export type IntervalType = "Days" | "Weeks" | "Months" | "Years";

export type ScaleType = "Even" | "Linear" | "Logarithmic";

export type PoolData = {
  id: string;
  name: string;
  amount: number;
  period: string;
  startsAt: string;
  type: PoolType;
  scaleStartAmount?: number;
  closedAt?: string;
  scaleType?: ScaleType;
  transactionAmount?: number;
  labels: string[];
};

export type Pool = {
  id: string;
  name: string;
  amount: number;
  period: string;
  startsAt: string;
  type: PoolType;
  scaleStartAmount?: number;
  closedAt?: string;
  scaleType?: ScaleType;
  transactionAmount?: number;
  labels: string[];
  interval?: number;
  intervalType?: IntervalType;
};

export type AddPool = {
  name: string;
  amount: number;
  startsAt: string;
  endsAt?: string;
  type: PoolType;
  scaleType: ScaleType;
  scaleStartAmount?: number;
  closed: boolean;
  period?: string;
  labels?: string[];
};

export type UpdatePool = AddPool & {
  id: string;
};

export function periodString(
  interval: number,
  intervalType: IntervalType,
): string | undefined {
  let letter = "";
  switch (intervalType) {
    case "Days": {
      letter = "D";
      break;
    }
    case "Months": {
      letter = "M";
      break;
    }
    case "Weeks": {
      letter = "W";
      break;
    }
    case "Years": {
      letter = "Y";
      break;
    }
  }
  if (!letter) {
    return undefined;
  }
  return `P${interval}${letter}`;
}

export function periodFromString(
  period: string,
): [interval: number, intervalType: IntervalType] {
  const interval = parseInt(period.substring(1, period.length - 1));
  const letter = period.substring(period.length - 1, period.length);
  let intervalType: IntervalType = "Days";
  switch (letter) {
    case "D": {
      intervalType = "Days";
      break;
    }
    case "M": {
      intervalType = "Months";
      break;
    }
    case "W": {
      intervalType = "Weeks";
      break;
    }
    case "Y": {
      intervalType = "Years";
      break;
    }
  }
  return [interval, intervalType];
}

export async function fetchPools(options: PoolQueryOptions): Promise<Pool[]> {
  return (await get<PoolQueryOptions, PoolData[]>("/pool", options)).map(
    (i) => {
      let interval: number | undefined = undefined;
      let intervalType: IntervalType | undefined = undefined;
      const result = i.period ? periodFromString(i.period) : undefined;
      if (result) {
        const [i, it] = result;
        interval = i;
        intervalType = it;
      }
      return {
        ...i,
        interval: interval,
        intervalType: intervalType,
      } as Pool;
    },
  );
}

export async function fetchPool(
  options: PoolQueryOptions,
): Promise<Pool | undefined> {
  return (await get<PoolQueryOptions, PoolData[]>("/pool", options))
    .map((i) => {
      let interval: number | undefined = undefined;
      let intervalType: IntervalType | undefined = undefined;
      const result = i.period ? periodFromString(i.period) : undefined;
      if (result) {
        const [i, it] = result;
        interval = i;
        intervalType = it;
      }

      return {
        ...i,
        interval: interval,
        intervalType: intervalType,
      } as Pool;
    })
    .at(0);
}

export async function addPool(addPool: AddPool): Promise<Pool> {
  const result = await post<AddPool, Pool>("/pool/add", addPool);
  // addPoolToState(result);
  return result;
}

export async function updatePool(updatePool: UpdatePool): Promise<Pool> {
  const result = await put<UpdatePool, Pool>("/pool/update", updatePool);
  // updatePoolInState(result);
  return result;
}

export async function removePool(poolId: string): Promise<void> {
  await remove(`/pool/delete/${poolId}`);
  // removePoolFromState(poolId);
}
