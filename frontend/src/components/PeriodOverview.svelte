<script lang="ts">
  import { addDays, format } from "date-fns";
  import { periodBoundary } from "@/lib/period";
  import type { Pool } from "../api/pools";
  import type { Transaction } from "../api/transactions";
  import { budgetRows, labelRows, parseDate, transactionsBetween } from "@/lib/overview";
  import { Alert, AlertDescription } from "@/components/ui/alert";
  import { Button } from "@/components/ui/button";
  import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
  import { Input } from "@/components/ui/input";
  import { Label } from "@/components/ui/label";
  import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";

  let { mode, budgets, transactions, isLoading, error, onretry, defaultStartDay, startDate = $bindable() }: {
    mode: "budgets" | "labels";
    budgets: Pool[];
    transactions: Transaction[];
    isLoading: boolean;
    error: string | null;
    onretry: () => void;
    startDate: string;
    defaultStartDay: number;
  } = $props();

  const money = new Intl.NumberFormat(undefined, { style: "currency", currency: "EUR" });
  const dates = new Intl.DateTimeFormat(undefined, { day: "numeric", month: "short", year: "numeric" });
  const from = $derived(parseDate(startDate));
  const validDate = $derived(!Number.isNaN(from.getTime()));
  const periodDay = $derived(from.getDate() === periodBoundary(from, defaultStartDay).getDate() ? defaultStartDay : from.getDate());
  const until = $derived(periodBoundary(from, periodDay, 1));
  const rows = $derived(validDate ? budgetRows(budgets, transactions, from, until) : []);
  const labels = $derived(validDate ? labelRows(transactions, from, until) : []);
  const spending = $derived(validDate ? transactionsBetween(transactions, from, until)
    .filter((transaction) => transaction.amount < 0 && !transaction.destinationAccountId)
    .reduce((total, transaction) => total - transaction.amount, 0) : 0);

  const moveMonth = (direction: number) => {
    if (validDate) startDate = format(periodBoundary(from, periodDay, direction), "yyyy-MM-dd");
  };
</script>

<div class="space-y-4">
  <div class="flex flex-wrap items-end gap-3 rounded-xl border bg-card p-4">
    <div class="w-44 space-y-2">
      <Label for={`period-start-${mode}`}>Month starting</Label>
      <Input id={`period-start-${mode}`} type="date" bind:value={startDate} />
    </div>
    <Button variant="outline" onclick={() => moveMonth(-1)} disabled={!validDate}>Previous month</Button>
    <Button variant="outline" onclick={() => moveMonth(1)} disabled={!validDate}>Next month</Button>
    <p class="w-full text-sm text-muted-foreground" aria-live="polite">
      {#if validDate}{dates.format(from)} – {dates.format(addDays(until, -1))} (inclusive){:else}Choose a start date to view a month.{/if}
    </p>
  </div>

  {#if error}
    <Alert variant="destructive"><AlertDescription>{error}</AlertDescription></Alert>
    <Button variant="outline" onclick={onretry}>Try again</Button>
  {:else if isLoading}
    <Card><CardContent class="py-12 text-center text-sm text-muted-foreground">Loading transactions...</CardContent></Card>
  {:else if validDate}
    {#if mode === "budgets"}
      <Card>
        <CardHeader>
          <CardTitle>Budgets for this month</CardTitle>
          <CardDescription>Monthly budgets contribute their full monthly share whenever active during this month, including when they start or close. Other recurring targets are allocated by the days each budget period overlaps this month. One-off budgets show their full target while active. Actual amounts count only transactions in the selected month; unused amounts from earlier months are not carried forward.</CardDescription>
        </CardHeader>
        <CardContent class="p-0">
          <Table class="min-w-200">
            <TableHeader class="bg-muted/50"><TableRow><TableHead>Budget</TableHead><TableHead>Period / full target</TableHead><TableHead class="text-right">Month target</TableHead><TableHead class="text-right">Actual</TableHead><TableHead class="text-right">Remaining / to goal</TableHead><TableHead>Progress</TableHead></TableRow></TableHeader>
            <TableBody>
              {#each rows as row (row.budget.id)}
                <TableRow>
                  <TableCell><a class="font-medium hover:underline" href={`/budgets/${row.budget.id}`}>{row.budget.name}</a><p class="text-xs text-muted-foreground">{row.budget.type}{row.budget.closedAt ? " · Closed" : ""}</p></TableCell>
                  <TableCell><p>{row.recurring ? `Every ${row.budget.interval} ${row.budget.interval === 1 ? row.budget.intervalType?.toLowerCase().slice(0, -1) : row.budget.intervalType?.toLowerCase()}` : "One-off"}</p><p class="text-xs text-muted-foreground">{money.format(row.budget.amount)}</p></TableCell>
                  <TableCell class="text-right tabular-nums">{money.format(row.target)}</TableCell>
                  <TableCell class="text-right tabular-nums">{money.format(row.actual)}</TableCell>
                  <TableCell class={`text-right tabular-nums ${row.budget.type === "Expense" && row.remaining < -0.005 ? "text-destructive" : ""}`}>{money.format(row.remaining)}</TableCell>
                  <TableCell class="min-w-36">
                    {#if row.target > 0}
                      <progress class="h-2 w-full accent-primary" max={row.target} value={Math.max(0, Math.min(row.actual, row.target))} aria-label={`${row.budget.name} progress`}></progress>
                      <p class="text-xs text-muted-foreground">{Math.round(row.actual / row.target * 100)}%{row.budget.type === "Expense" && row.remaining < -0.005 ? " · Over budget" : row.budget.type !== "Expense" && row.remaining <= 0 ? " · Goal met" : ""}</p>
                    {:else}<span class="text-xs text-muted-foreground">No target this month</span>{/if}
                  </TableCell>
                </TableRow>
              {:else}<TableRow><TableCell colspan={6} class="py-12 text-center text-muted-foreground">No budgets overlap this month and no budget activity was recorded.</TableCell></TableRow>{/each}
            </TableBody>
          </Table>
        </CardContent>
      </Card>
    {:else}
      <Card>
        <CardHeader>
          <CardTitle>Spending by label</CardTitle>
          <CardDescription>Outgoing transactions only, excluding transfers between your accounts. Income and refunds are excluded. A transaction with multiple labels counts in each label, so rows may add up to more than total spending.</CardDescription>
          <p class="pt-2 text-sm">Total spending: <span class="font-semibold tabular-nums">{money.format(spending)}</span></p>
        </CardHeader>
        <CardContent class="p-0">
          <Table>
            <TableHeader class="bg-muted/50"><TableRow><TableHead>Label</TableHead><TableHead class="text-right">Transactions</TableHead><TableHead class="text-right">Spent</TableHead><TableHead class="text-right">Share of spending</TableHead></TableRow></TableHeader>
            <TableBody>
              {#each labels as row (row.label)}
                <TableRow><TableCell class="font-medium">{row.label ?? "Unlabelled"}</TableCell><TableCell class="text-right tabular-nums">{row.count}</TableCell><TableCell class="text-right tabular-nums">{money.format(row.amount)}</TableCell><TableCell class="text-right tabular-nums">{spending ? Math.round(row.amount / spending * 100) : 0}%</TableCell></TableRow>
              {:else}<TableRow><TableCell colspan={4} class="py-12 text-center text-muted-foreground">No spending was recorded in this month.</TableCell></TableRow>{/each}
            </TableBody>
          </Table>
        </CardContent>
      </Card>
    {/if}
  {/if}
</div>
