<script lang="ts">
  import { onMount } from "svelte";
  import {
    createTable,
    FlexRender,
    tableFeatures,
    type ColumnDef,
  } from "@tanstack/svelte-table";
  import {
    fetchTransactions,
    removeTransaction,
    type Transaction,
  } from "../../../api/transactions";
  import { Alert, AlertDescription } from "@/components/ui/alert";
  import { Button } from "@/components/ui/button";
  import { Card, CardContent, CardHeader } from "@/components/ui/card";
  import { Input } from "@/components/ui/input";
  import {
    Table,
    TableBody,
    TableCell,
    TableHead,
    TableHeader,
    TableRow,
  } from "@/components/ui/table";
  import SubTitle from "@/components/SubTitle.svelte";
  import Title from "@/components/Title.svelte";
  import TransactionImport from "@/components/TransactionImport.svelte";
  import { LoaderCircle, Pencil, Plus, RefreshCw, Search, Trash2 } from "@lucide/svelte";

  const dateFormatter = new Intl.DateTimeFormat(undefined, {
    day: "2-digit",
    month: "short",
    year: "numeric",
  });
  const amountFormatter = new Intl.NumberFormat(undefined, {
    style: "currency",
    currency: "EUR",
  });

  const formatDate = (value: string) => {
    const date = new Date(value);
    return Number.isNaN(date.getTime()) ? value : dateFormatter.format(date);
  };

  const features = tableFeatures({});

  const columns: ColumnDef<typeof features, Transaction, unknown>[] = [
    {
      accessorKey: "at",
      header: "Date",
      cell: (info) => formatDate(info.getValue() as string),
    },
    {
      accessorKey: "description",
      header: "Description",
      cell: (info) => (info.getValue() as string) || "Untitled transaction",
    },
    {
      id: "from",
      header: "Account",
      accessorFn: (transaction) =>
        transaction.accountName || transaction.accountNumber,
    },
    {
      id: "to",
      header: "Counterparty",
      accessorFn: (transaction) =>
        transaction.destinationAccountName ||
        transaction.destinationAccountNumber ||
        "-",
    },
    {
      id: "labels",
      header: "Labels",
      accessorFn: (transaction) => transaction.labels.join(", "),
    },
    {
      accessorKey: "amount",
      header: "Amount",
      cell: (info) => amountFormatter.format(info.getValue() as number),
    },
    {
      id: "actions",
      header: "",
      cell: () => "",
    },
  ];

  let transactions = $state<Transaction[]>([]);
  let search = $state("");
  let isLoading = $state(true);
  let error = $state<string | null>(null);
  let importMessage = $state("");
  let deleteError = $state<string | null>(null);
  let deletingId = $state<string | null>(null);

  const filteredTransactions = $derived(
    transactions.filter((transaction) => {
      const query = search.trim().toLocaleLowerCase();
      if (!query) return true;

      return [
        transaction.description,
        transaction.accountName,
        transaction.accountNumber,
        transaction.destinationAccountName,
        transaction.destinationAccountNumber,
        ...transaction.labels,
      ].some((value) => value?.toLocaleLowerCase().includes(query));
    }).sort((a, b) => new Date(b.at).getTime() - new Date(a.at).getTime()),
  );

  const table = createTable({
    features,
    columns,
    get data() {
      return filteredTransactions;
    },
  });

  const loadTransactions = async () => {
    isLoading = true;
    error = null;

    try {
      transactions = await fetchTransactions({});
    } catch {
      error = "Transactions could not be loaded. Please try again.";
    } finally {
      isLoading = false;
    }
  };

  const deleteTransaction = async (transaction: Transaction) => {
    if (!window.confirm(`Delete ${transaction.description || "this transaction"}? This cannot be undone.`)) return;

    deletingId = transaction.id;
    deleteError = null;
    try {
      await removeTransaction(transaction.id);
      transactions = transactions.filter((item) => item.id !== transaction.id);
    } catch {
      deleteError = "The transaction could not be deleted. Please try again.";
    } finally {
      deletingId = null;
    }
  };

  onMount(() => {
    void loadTransactions();
  });
</script>

<section class="space-y-6 py-8">
  <div class="flex flex-col justify-between gap-4 lg:flex-row lg:items-end">
    <div class="space-y-1">
      <p class="text-sm font-medium text-slate-500">Activity</p>
      <Title>Transactions</Title>
      <SubTitle>
        Review money moving between your accounts.
      </SubTitle>
    </div>
    <div class="flex flex-wrap gap-2">
      <Button href="/transactions/create"><Plus />New transaction</Button>
      <TransactionImport
        disabled={isLoading}
        onImported={({ imported, skipped }) => {
          importMessage = `${imported} ${imported === 1 ? "transaction" : "transactions"} imported. ${skipped} duplicates skipped.`;
          void loadTransactions();
        }}
      />
      <Button onclick={loadTransactions} disabled={isLoading} variant="outline">
        <RefreshCw class={isLoading ? "animate-spin" : undefined} />
        {isLoading ? "Refreshing..." : "Refresh"}
      </Button>
    </div>
  </div>

  {#if importMessage}
    <p role="status" class="text-sm text-muted-foreground">{importMessage}</p>
  {/if}

  <Card>
    <CardHeader
      class="flex flex-col gap-3 border-b sm:flex-row sm:items-center sm:justify-between"
    >
      <p class="text-sm text-muted-foreground">
        {filteredTransactions.length}
        {filteredTransactions.length === 1 ? "transaction" : "transactions"}
      </p>
      <div class="relative w-full sm:w-72">
        <Search
          class="pointer-events-none absolute left-2.5 top-2 size-4 text-muted-foreground"
        />
        <label class="sr-only" for="transaction-search"
          >Search transactions</label
        >
        <Input
          id="transaction-search"
          class="pl-8"
          type="search"
          placeholder="Search transactions..."
          bind:value={search}
        />
      </div>
    </CardHeader>

    {#if error}
      <CardContent class="space-y-4 pt-6">
        <Alert variant="destructive"
          ><AlertDescription>{error}</AlertDescription></Alert
        >
        <Button variant="outline" onclick={loadTransactions}>Try again</Button>
      </CardContent>
    {:else if isLoading}
      <CardContent class="py-12 text-center text-sm text-muted-foreground"
        >Loading transactions...</CardContent
      >
    {:else}
      {#if deleteError}
        <CardContent class="pb-0"><Alert variant="destructive"><AlertDescription>{deleteError}</AlertDescription></Alert></CardContent>
      {/if}
      <CardContent class="p-0">
        <Table class="min-w-180">
          <TableHeader class="bg-muted/50">
            {#each table.getHeaderGroups() as headerGroup (headerGroup.id)}
              <TableRow>
                {#each headerGroup.headers as header (header.id)}
                  <TableHead class="whitespace-nowrap">
                    {#if !header.isPlaceholder}
                      <FlexRender {header} />
                    {/if}
                  </TableHead>
                {/each}
              </TableRow>
            {/each}
          </TableHeader>
          <TableBody>
            {#each table.getRowModel().rows as row (row.id)}
              <TableRow>
                {#each row.getAllCells() as cell (cell.id)}
                  <TableCell class={`whitespace-nowrap ${cell.column.id === "actions" ? "text-right" : ""}`}>
                    {#if cell.column.id === "actions"}
                      <Button href={`/transactions/${row.original.id}`} variant="outline" size="icon-xs" aria-label={`Edit ${row.original.description || "transaction"}`}><Pencil /></Button>
                      <Button variant="destructive" size="icon-xs" onclick={() => deleteTransaction(row.original)} disabled={deletingId === row.original.id} aria-label={`Delete ${row.original.description || "transaction"}`}>
                        {#if deletingId === row.original.id}<LoaderCircle class="animate-spin" />{:else}<Trash2 />{/if}
                      </Button>
                    {:else}
                      <FlexRender {cell} />
                    {/if}
                  </TableCell>
                {/each}
              </TableRow>
            {:else}
              <TableRow>
                <TableCell
                  class="py-12 text-center text-muted-foreground"
                  colspan={columns.length}
                >
                  No transactions match your search.
                </TableCell>
              </TableRow>
            {/each}
          </TableBody>
        </Table>
      </CardContent>
    {/if}
  </Card>
</section>
