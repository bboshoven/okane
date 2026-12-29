<script lang="ts">
  import { onMount } from "svelte";
  import { format } from "date-fns";
  import { get } from "svelte/store";
  import { settings } from "@/state/settings";
  import { currentPeriodStart, validStartDay } from "@/lib/period";
  import { Tabs } from "bits-ui";
  import { fetchAppState } from "../../api/app";
  import { fetchTransactions, type Transaction } from "../../api/transactions";
  import type { Pool } from "../../api/pools";
  import { Alert, AlertDescription } from "@/components/ui/alert";
  import { Button } from "@/components/ui/button";
  import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
  import SubTitle from "@/components/SubTitle.svelte";
  import Title from "@/components/Title.svelte";
  import PeriodOverview from "@/components/PeriodOverview.svelte";
  import { PiggyBank, TrendingDown, TrendingUp, WalletCards } from "@lucide/svelte";

  type Projection = {
    date: Date;
    balance: number;
    change: number;
    savings: number;
    savingsChange: number;
  };
  type SavingsMode = "separate" | "expense";

  const amountFormatter = new Intl.NumberFormat(undefined, {
    style: "currency",
    currency: "EUR",
  });
  const monthFormatter = new Intl.DateTimeFormat(undefined, {
    month: "long",
    year: "numeric",
  });

  let allBudgets = $state<Pool[]>([]);
  const budgets = $derived(allBudgets.filter((budget) => !budget.closedAt));
  let transactions = $state<Transaction[]>([]);
  let transactionsLoading = $state(true);
  let transactionsError = $state<string | null>(null);
  let activeTab = $state("prediction");
  const savedStartDay = get(settings).overviewStartDay;
  const defaultStartDay = validStartDay(savedStartDay) ? savedStartDay : 1;
  let startDate = $state(format(currentPeriodStart(new Date(), defaultStartDay), "yyyy-MM-dd"));
  let currentBalance = $state(0);
  let savingsBalance = $state(0);
  let savingsMode = $state<SavingsMode>("separate");
  let selectedMonth = $state(0);
  let isLoading = $state(true);
  let error = $state<string | null>(null);

  const startOfDay = (date: Date) => new Date(date.getFullYear(), date.getMonth(), date.getDate());

  const parseDate = (value: string) => {
    const [year, month, day] = value.slice(0, 10).split("-").map(Number);
    return Number.isFinite(year) && Number.isFinite(month) && Number.isFinite(day)
      ? new Date(year, month - 1, day)
      : new Date(value);
  };

  const addInterval = (date: Date, budget: Pool) => {
    const next = new Date(date);
    switch (budget.intervalType) {
      case "Days":
        next.setDate(next.getDate() + (budget.interval ?? 0));
        break;
      case "Weeks":
        next.setDate(next.getDate() + (budget.interval ?? 0) * 7);
        break;
      case "Months":
        next.setMonth(next.getMonth() + (budget.interval ?? 0));
        break;
      case "Years":
        next.setFullYear(next.getFullYear() + (budget.interval ?? 0));
        break;
    }
    return next;
  };

  const budgetChangeBetween = (from: Date, through: Date, types: Pool["type"][], savingsAsExpense = false) => {
    let change = 0;

    for (const budget of budgets) {
      if (!types.includes(budget.type)) continue;

      let occurrence = startOfDay(parseDate(budget.startsAt));
      const closedAt = budget.closedAt ? startOfDay(parseDate(budget.closedAt)) : undefined;
      const sign = budget.type === "Expense" || (savingsAsExpense && budget.type === "Savings") ? -1 : 1;

      while (occurrence <= through && (!closedAt || occurrence <= closedAt)) {
        if (occurrence > from) change += sign * budget.amount;
        if (!budget.interval || !budget.intervalType) break;
        occurrence = addInterval(occurrence, budget);
      }
    }

    return change;
  };

  const projections = $derived.by(() => {
    const today = startOfDay(new Date());
    let balance = currentBalance;
    let savings = savingsBalance;
    let previousMonthEnd = today;

    return Array.from({ length: 13 }, (_, index) => {
      const monthEnd = new Date(today.getFullYear(), today.getMonth() + index + 1, 0);
      const change = budgetChangeBetween(
        previousMonthEnd,
        monthEnd,
        savingsMode === "expense" ? ["Expense", "Income", "Savings"] : ["Expense", "Income"],
        savingsMode === "expense",
      );
      const savingsChange = budgetChangeBetween(previousMonthEnd, monthEnd, ["Savings"]);
      balance += change;
      savings += savingsChange;
      previousMonthEnd = monthEnd;
      return { date: monthEnd, balance, change, savings, savingsChange };
    });
  });

  const selectedProjection = $derived(projections[selectedMonth]);

  const loadOverview = async () => {
    isLoading = true;
    error = null;
    try {
      const overview = await fetchAppState();
      allBudgets = overview.pools;
      savingsBalance = overview.pools
        .filter((budget) => budget.type === "Savings")
        .reduce((total, budget) => total + (budget.transactionAmount ?? 0), 0);
      currentBalance = overview.accounts.reduce((total, account) => total + account.total, 0) - savingsBalance;
    } catch {
      error = "Your overview could not be loaded. Please try again.";
    } finally {
      isLoading = false;
    }
  };

  const loadTransactions = async () => {
    transactionsLoading = true;
    transactionsError = null;
    try {
      transactions = await fetchTransactions({ includeDeleted: false });
    } catch {
      transactionsError = "Transactions could not be loaded. Please try again.";
    } finally {
      transactionsLoading = false;
    }
  };

  onMount(() => {
    void loadOverview();
    void loadTransactions();
  });
</script>

<section class="space-y-6 py-8">
  <div class="flex flex-col gap-4 sm:flex-row sm:items-end sm:justify-between">
    <div class="space-y-1">
      <p class="text-sm font-medium text-muted-foreground">Overview</p>
      <Title>Your money at a glance</Title>
      <SubTitle>Explore your forecast, monthly budgets, and spending by label.</SubTitle>
    </div>
    {#if activeTab === "prediction"}<Button variant="outline" onclick={() => (savingsMode = savingsMode === "separate" ? "expense" : "separate")} aria-pressed={savingsMode === "expense"}>
      {savingsMode === "separate" ? "Treat savings as expenses" : "Keep savings separate"}
    </Button>{/if}
  </div>

  {#if error}
    <Alert variant="destructive"><AlertDescription>{error}</AlertDescription></Alert>
    <Button variant="outline" onclick={loadOverview}>Try again</Button>
  {:else if isLoading}
    <Card><CardContent class="py-12 text-center text-sm text-muted-foreground">Loading your overview...</CardContent></Card>
  {:else}
    <Tabs.Root bind:value={activeTab} class="space-y-6">
      <Tabs.List aria-label="Overview views" class="flex w-fit max-w-full gap-1 overflow-x-auto rounded-lg bg-muted p-1">
        {#each [{ value: "prediction", label: "Prediction" }, { value: "budgets", label: "Budgets" }, { value: "labels", label: "Spending by label" }] as tab}
          <Tabs.Trigger value={tab.value} class="whitespace-nowrap rounded-md px-4 py-2 text-sm font-medium text-muted-foreground transition-colors focus-visible:outline-2 focus-visible:outline-ring data-[state=active]:bg-background data-[state=active]:text-foreground data-[state=active]:shadow-sm">{tab.label}</Tabs.Trigger>
        {/each}
      </Tabs.List>
      <Tabs.Content value="prediction" class="space-y-6">
    <div class="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
      <Card>
        <CardHeader class="pb-3"><CardDescription>Current balance</CardDescription><CardTitle class="text-3xl">{amountFormatter.format(currentBalance)}</CardTitle></CardHeader>
        <CardContent class="flex items-center gap-2 text-sm text-muted-foreground"><WalletCards class="size-4" />Excluding savings</CardContent>
      </Card>
      <Card>
        <CardHeader class="pb-3"><CardDescription>Savings at the end of {monthFormatter.format(selectedProjection.date)}</CardDescription><CardTitle class="text-3xl">{amountFormatter.format(selectedProjection.savings)}</CardTitle></CardHeader>
        <CardContent class="flex items-center gap-2 text-sm text-muted-foreground"><PiggyBank class="size-4" />+{amountFormatter.format(selectedProjection.savingsChange)} from savings budgets</CardContent>
      </Card>
      <Card>
        <CardHeader class="pb-3"><CardDescription>Forecast at the end of {monthFormatter.format(selectedProjection.date)}</CardDescription><CardTitle class="text-3xl">{amountFormatter.format(selectedProjection.balance)}</CardTitle></CardHeader>
        <CardContent class="flex items-center gap-2 text-sm text-muted-foreground">
          {#if selectedProjection.change >= 0}<TrendingUp class="size-4 text-emerald-600" />{:else}<TrendingDown class="size-4 text-destructive" />{/if}
          {selectedProjection.change >= 0 ? "+" : ""}{amountFormatter.format(selectedProjection.change)} from budgets
        </CardContent>
      </Card>
    </div>

    <Card>
      <CardHeader>
        <CardTitle>Future balance</CardTitle>
        <CardDescription>
          Move through each month to view the projected month-end balance. Income adds to the forecast; expenses reduce it.
          {savingsMode === "separate" ? " Savings are tracked separately." : " Savings are included as expenses."}
        </CardDescription>
      </CardHeader>
      <CardContent class="space-y-6">
        <div class="rounded-xl bg-muted/50 p-5 text-center">
          <p class="text-sm font-medium text-muted-foreground">{monthFormatter.format(selectedProjection.date)}</p>
          <p class="mt-1 text-4xl font-semibold tracking-tight">{amountFormatter.format(selectedProjection.balance)}</p>
        </div>

        <div class="space-y-3">
          <label class="sr-only" for="forecast-month">Select forecast month</label>
          <input id="forecast-month" class="h-2 w-full cursor-pointer appearance-none rounded-full bg-muted accent-primary" type="range" min="0" max={projections.length - 1} step="1" bind:value={selectedMonth} />
          <div class="flex justify-between text-xs text-muted-foreground"><span>{monthFormatter.format(projections[0].date)}</span><span>{monthFormatter.format(projections.at(-1)!.date)}</span></div>
        </div>

        <div class="grid gap-2 sm:grid-cols-3 lg:grid-cols-4">
          {#each projections as projection, index (projection.date.toISOString())}
            <button type="button" class={`rounded-lg border p-3 text-left transition-colors hover:bg-accent ${selectedMonth === index ? "border-primary bg-accent" : ""}`} onclick={() => (selectedMonth = index)} aria-pressed={selectedMonth === index}>
              <p class="text-xs text-muted-foreground">{monthFormatter.format(projection.date)}</p>
              <p class="mt-1 font-semibold">{amountFormatter.format(projection.balance)}</p>
              <p class="mt-1 text-xs text-muted-foreground">Savings: {amountFormatter.format(projection.savings)}</p>
            </button>
          {/each}
        </div>
      </CardContent>
    </Card>
      </Tabs.Content>
      <Tabs.Content value="budgets">
        <PeriodOverview mode="budgets" budgets={allBudgets} {transactions} isLoading={transactionsLoading} error={transactionsError} onretry={loadTransactions} {defaultStartDay} bind:startDate />
      </Tabs.Content>
      <Tabs.Content value="labels">
        <PeriodOverview mode="labels" budgets={allBudgets} {transactions} isLoading={transactionsLoading} error={transactionsError} onretry={loadTransactions} {defaultStartDay} bind:startDate />
      </Tabs.Content>
    </Tabs.Root>
  {/if}
</section>
