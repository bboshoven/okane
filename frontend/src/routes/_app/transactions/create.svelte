<script lang="ts">
  import { onMount } from "svelte";
  import { format } from "date-fns";
  import { createForm, Field, Form, type SubmitEventHandler } from "@formisch/svelte";
  import * as v from "valibot";
  import { navigate } from "sv-router/generated";
  import { fetchAccounts, type Account } from "../../../api/accounts";
  import { fetchPools, type Pool } from "../../../api/pools";
  import { addTransaction } from "../../../api/transactions";
  import { Alert, AlertDescription } from "@/components/ui/alert";
  import { Button } from "@/components/ui/button";
  import { Card, CardContent, CardDescription, CardFooter, CardHeader, CardTitle } from "@/components/ui/card";
  import { Input } from "@/components/ui/input";
  import { Label } from "@/components/ui/label";
  import SubTitle from "@/components/SubTitle.svelte";
  import Title from "@/components/Title.svelte";
  import { ArrowLeft, Save } from "@lucide/svelte";

  const CreateTransactionSchema = v.object({
    amount: v.pipe(
      v.string(),
      v.nonEmpty("Enter an amount."),
      v.check((value) => Number.isFinite(Number(value)) && Number(value) !== 0, "Enter a non-zero amount."),
    ),
    at: v.pipe(v.string(), v.nonEmpty("Choose the transaction date and time.")),
    description: v.pipe(v.string(), v.nonEmpty("Enter a description.")),
    accountId: v.pipe(v.string(), v.nonEmpty("Choose the source account.")),
    destinationAccountId: v.optional(v.string()),
    labels: v.optional(v.string()),
  });

  const form = createForm({
    schema: CreateTransactionSchema,
    initialInput: { at: format(new Date(), "yyyy-MM-dd") },
  });
  let accounts = $state<Account[]>([]);
  let budgets = $state<Pool[]>([]);
  let accountsError = $state<string | null>(null);
  let budgetsError = $state<string | null>(null);
  let submitError = $state<string | null>(null);
  let isSubmitting = $state(false);
  let budgetSearch = $state("");
  let selectedBudgetId = $state<string | undefined>();
  let showBudgetOptions = $state(false);

  const matchingBudgets = $derived(
    budgets.filter((budget) =>
      budget.name.toLocaleLowerCase().includes(budgetSearch.trim().toLocaleLowerCase()),
    ),
  );

  const loadAccounts = async () => {
    try {
      accounts = await fetchAccounts();
    } catch {
      accountsError = "Accounts could not be loaded. Refresh the page and try again.";
    }
  };

  const loadBudgets = async () => {
    try {
      budgets = await fetchPools({ includeClosed: false });
    } catch {
      budgetsError = "Budgets could not be loaded. Refresh the page and try again.";
    }
  };

  const selectBudget = (budget: Pool) => {
    selectedBudgetId = budget.id;
    budgetSearch = budget.name;
    showBudgetOptions = false;
  };

  const clearBudget = () => {
    selectedBudgetId = undefined;
    budgetSearch = "";
    showBudgetOptions = false;
  };

  const handleSubmit: SubmitEventHandler<typeof CreateTransactionSchema> = async (output) => {
    isSubmitting = true;
    submitError = null;

    try {
      await addTransaction({
        amount: Number(output.amount),
        at: output.at,
        closePool: false,
        description: output.description,
        accountId: output.accountId,
        destinationAccountId: output.destinationAccountId || undefined,
        labels: output.labels
          ?.split(",")
          .map((label) => label.trim())
          .filter(Boolean) ?? [],
        poolId: selectedBudgetId,
      });
      navigate("/transactions");
    } catch {
      submitError = "The transaction could not be created. Please try again.";
    } finally {
      isSubmitting = false;
    }
  };

  onMount(() => {
    void loadAccounts();
    void loadBudgets();
  });
</script>

<section class="mx-auto max-w-2xl space-y-6 py-8">
  <div class="space-y-3">
    <Button href="/transactions" variant="ghost" size="sm" class="-ml-2"><ArrowLeft />Back to transactions</Button>
    <div class="space-y-1">
       <Title>New transaction</Title>
       <SubTitle>Record money moving between your accounts.</SubTitle>
    </div>
  </div>

  <Card>
    <CardHeader>
      <CardTitle>Transaction details</CardTitle>
      <CardDescription>Fields marked required must be completed before saving.</CardDescription>
    </CardHeader>
    <Form of={form} onsubmit={handleSubmit}>
      <CardContent class="space-y-5">
        {#if accountsError}
          <Alert variant="destructive"><AlertDescription>{accountsError}</AlertDescription></Alert>
        {/if}
        {#if budgetsError}
          <Alert variant="destructive"><AlertDescription>{budgetsError}</AlertDescription></Alert>
        {/if}
        {#if submitError}
          <Alert variant="destructive"><AlertDescription>{submitError}</AlertDescription></Alert>
        {/if}

        <div class="grid gap-5 sm:grid-cols-2">
          <Field of={form} path={["amount"]}>
            {#snippet children(field)}
              <div class="space-y-2">
                <Label for="amount">Amount</Label>
                <Input {...field.props} value={field.input} id="amount" type="number" step="0.01" placeholder="0.00" />
                {#if field.errors}<p class="text-sm text-destructive">{field.errors[0]}</p>{/if}
              </div>
            {/snippet}
          </Field>

          <Field of={form} path={["at"]}>
            {#snippet children(field)}
              <div class="space-y-2">
                <Label for="at">Date</Label>
                <Input {...field.props} value={field.input} id="at" type="date" />
                {#if field.errors}<p class="text-sm text-destructive">{field.errors[0]}</p>{/if}
              </div>
            {/snippet}
          </Field>
        </div>

        <Field of={form} path={["description"]}>
          {#snippet children(field)}
            <div class="space-y-2">
              <Label for="description">Description</Label>
              <Input {...field.props} value={field.input} id="description" placeholder="e.g. Weekly groceries" />
              {#if field.errors}<p class="text-sm text-destructive">{field.errors[0]}</p>{/if}
            </div>
          {/snippet}
        </Field>

        <div class="grid gap-5 sm:grid-cols-2">
          <Field of={form} path={["accountId"]}>
            {#snippet children(field)}
              <div class="space-y-2">
                <Label for="accountId">From account</Label>
                <select {...field.props} value={field.input} id="accountId" class="h-8 w-full rounded-lg border border-input bg-transparent px-2.5 text-sm outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50" disabled={accounts.length === 0}>
                  <option value="">Select an account</option>
                  {#each accounts as account (account.id)}
                    <option value={account.id}>{account.name} ({account.number})</option>
                  {/each}
                </select>
                {#if field.errors}<p class="text-sm text-destructive">{field.errors[0]}</p>{/if}
              </div>
            {/snippet}
          </Field>

          <Field of={form} path={["destinationAccountId"]}>
            {#snippet children(field)}
              <div class="space-y-2">
                <Label for="destinationAccountId">To account <span class="text-muted-foreground">(optional)</span></Label>
                <select {...field.props} value={field.input} id="destinationAccountId" class="h-8 w-full rounded-lg border border-input bg-transparent px-2.5 text-sm outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50" disabled={accounts.length === 0}>
                  <option value="">External or not applicable</option>
                  {#each accounts as account (account.id)}
                    <option value={account.id}>{account.name} ({account.number})</option>
                  {/each}
                </select>
              </div>
            {/snippet}
          </Field>
        </div>

        <div class="space-y-2">
          <Label for="budget-search">Budget <span class="text-muted-foreground">(optional)</span></Label>
          <div class="relative">
            <Input
              id="budget-search"
              type="search"
              placeholder="Search budgets..."
              autocomplete="off"
              bind:value={budgetSearch}
              onfocus={() => (showBudgetOptions = true)}
              oninput={() => {
                selectedBudgetId = undefined;
                showBudgetOptions = true;
              }}
            />
            {#if showBudgetOptions}
              <div class="absolute z-10 mt-1 max-h-48 w-full overflow-y-auto rounded-lg border border-border bg-popover p-1 text-sm shadow-md">
                <button
                  type="button"
                  class="w-full rounded-md px-2.5 py-2 text-left text-muted-foreground hover:bg-accent hover:text-accent-foreground"
                  onclick={clearBudget}
                >No budget</button>
                {#if matchingBudgets.length}
                  {#each matchingBudgets as budget (budget.id)}
                    <button
                      type="button"
                      class="w-full rounded-md px-2.5 py-2 text-left hover:bg-accent hover:text-accent-foreground"
                      onclick={() => selectBudget(budget)}
                    >{budget.name}</button>
                  {/each}
                {:else}
                  <p class="px-2.5 py-2 text-muted-foreground">No budgets found.</p>
                {/if}
              </div>
            {/if}
          </div>
        </div>

        <Field of={form} path={["labels"]}>
          {#snippet children(field)}
            <div class="space-y-2">
              <Label for="labels">Labels <span class="text-muted-foreground">(optional)</span></Label>
              <Input {...field.props} value={field.input} id="labels" placeholder="groceries, household" />
              <p class="text-xs text-muted-foreground">Separate labels with commas.</p>
            </div>
          {/snippet}
        </Field>
      </CardContent>
      <CardFooter class="justify-end gap-2 border-t">
        <Button href="/transactions" variant="outline" disabled={isSubmitting}>Cancel</Button>
        <Button type="submit" disabled={isSubmitting || accounts.length === 0}><Save />{isSubmitting ? "Saving..." : "Create transaction"}</Button>
      </CardFooter>
    </Form>
  </Card>
</section>
