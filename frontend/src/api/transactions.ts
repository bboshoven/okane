import { get, post, put, remove } from ".";

export type TransactionQueryOptions = {
  includeDeleted?: boolean;
  transactionId?: string;
  poolId?: string;
};

export type AddTransaction = {
  amount: number;
  at: string;
  closePool: boolean;
  description: string;
  accountId?: string;
  accountNumber?: string;
  destinationAccountId?: string;
  destinationAccountNumber?: string;
  labels: string[];
  poolId?: string;
};

export type Transaction = {
  accountId: string;
  accountName: string;
  accountNumber: string;
  accountCategory?: string;
  amount: number;
  at: string;
  changedAt: string;
  createdAt: string;
  deletedAt: string;
  description: string;
  destinationAccountId: string;
  destinationAccountName: string;
  destinationAccountNumber: string;
  destinationAccountCategory?: string;
  id: string;
  labels: string[];
  poolId?: string;
};

export type UpdateTransaction = AddTransaction & {
  id: string;
};

export async function fetchTransactions(
  options: TransactionQueryOptions,
): Promise<Transaction[]> {
  return await get<TransactionQueryOptions, Transaction[]>(
    "/transaction",
    options,
  );
}

export async function fetchTransaction(
  options: TransactionQueryOptions,
): Promise<Transaction> {
  return (
    await get<TransactionQueryOptions, Transaction[]>("/transaction", options)
  )[0];
}

export async function addTransaction(
  addTransaction: AddTransaction,
): Promise<Transaction> {
  const result = await post<AddTransaction, Transaction>(
    "/transaction/add",
    addTransaction,
  );
  // addTransactionToState(result);
  return result;
}

export async function updateTransaction(
  updateTransaction: UpdateTransaction,
): Promise<Transaction> {
  const result = await put<UpdateTransaction, Transaction>(
    "/transaction/update",
    updateTransaction,
  );
  // updateTransactionToState(result);
  return result;
}

export async function removeTransaction(transactionId: string): Promise<void> {
  await remove(`/transaction/delete/${transactionId}`);
  // removeTransactionFromState(transactionId);
}

export type TransactionImportResult = {
  imported: number;
  skipped: number;
};

export async function importTransactions(
  bank: string,
  file: File,
): Promise<TransactionImportResult> {
  const data = new FormData();
  data.append("file", file);
  return post<FormData, TransactionImportResult>(
    `/transaction/import/${encodeURIComponent(bank)}`,
    data,
  );
}
