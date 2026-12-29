import { get, post, put, remove } from ".";

export type AccountQueryOptions = {
  includeDeleted?: boolean;
  accountId?: string;
};

export type AddAccount = {
  name: string;
  number: string;
  main: boolean;
  category?: string;
};

export type Account = {
  id: string;
  name: string;
  number: string;
  main: boolean;
  category?: string;
  changedAt: string;
  createdAt: string;
  deletedAt: string;
};

export type UpdateAccount = AddAccount & {
  id: string;
};

export async function fetchAccounts(
  options?: AccountQueryOptions,
): Promise<Account[]> {
  return await get<AccountQueryOptions, Account[]>("/account", options ?? {});
}

export async function fetchAccount(
  options: AccountQueryOptions,
): Promise<Account> {
  return (await get<AccountQueryOptions, Account[]>("/account", options))[0];
}

export async function addAccount(addAccount: AddAccount): Promise<Account> {
  return await post<AddAccount, Account>("/account/add", addAccount);
}

export async function updateAccount(
  updateAccount: UpdateAccount,
): Promise<Account> {
  return await put<UpdateAccount, Account>("/account/update", updateAccount);
}

export async function removeAccount(accountId: string): Promise<void> {
  await remove(`/account/delete/${accountId}`);
}
