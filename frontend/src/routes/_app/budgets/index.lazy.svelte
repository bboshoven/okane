<script lang="ts">
  import { onMount } from "svelte";
  import { fetchPools, removePool, type Pool } from "../../../api/pools";
  import { Alert, AlertDescription } from "@/components/ui/alert";
  import { Badge } from "@/components/ui/badge";
  import { Button } from "@/components/ui/button";
  import { Card, CardContent, CardHeader } from "@/components/ui/card";
  import { Input } from "@/components/ui/input";
  import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
  import SubTitle from "@/components/SubTitle.svelte";
  import Title from "@/components/Title.svelte";
  import { LoaderCircle, Pencil, Plus, RefreshCw, Search, Trash2 } from "@lucide/svelte";

  const amountFormatter = new Intl.NumberFormat(undefined, { style: "currency", currency: "EUR" });
  const dateFormatter = new Intl.DateTimeFormat(undefined, { day: "2-digit", month: "short", year: "numeric" });
  let budgets = $state<Pool[]>([]);
  let search = $state("");
  let isLoading = $state(true);
  let error = $state<string | null>(null);
  let deleteError = $state<string | null>(null);
  let deletingId = $state<string | null>(null);

  const filteredBudgets = $derived(budgets.filter((budget) =>
    [budget.name, budget.type, budget.intervalType, ...(budget.labels ?? [])].some((value) => value?.toLocaleLowerCase().includes(search.trim().toLocaleLowerCase())),
  ));

  const loadBudgets = async () => {
    isLoading = true;
    error = null;
    try {
      budgets = await fetchPools({ includeClosed: true });
    } catch {
      error = "Budgets could not be loaded. Please try again.";
    } finally {
      isLoading = false;
    }
  };

  const deleteBudget = async (budget: Pool) => {
    if (!window.confirm(`Delete ${budget.name}? This cannot be undone.`)) return;

    deletingId = budget.id;
    deleteError = null;
    try {
      await removePool(budget.id);
      budgets = budgets.filter((item) => item.id !== budget.id);
    } catch {
      deleteError = "The budget could not be deleted. Please try again.";
    } finally {
      deletingId = null;
    }
  };

  onMount(() => void loadBudgets());
</script>

<section class="space-y-6 py-8">
  <div class="flex flex-col justify-between gap-4 sm:flex-row sm:items-end">
    <div class="space-y-1">
      <p class="text-sm font-medium text-muted-foreground">Planning</p>
      <Title>Budgets</Title>
      <SubTitle>Track spending, savings, and income targets.</SubTitle>
    </div>
    <div class="flex gap-2">
      <Button href="/budgets/create"><Plus />New budget</Button>
      <Button variant="outline" onclick={loadBudgets} disabled={isLoading}><RefreshCw class={isLoading ? "animate-spin" : undefined} />{isLoading ? "Refreshing..." : "Refresh"}</Button>
    </div>
  </div>

  <Card>
    <CardHeader class="flex flex-col gap-3 border-b sm:flex-row sm:items-center sm:justify-between">
      <p class="text-sm text-muted-foreground">{filteredBudgets.length} {filteredBudgets.length === 1 ? "budget" : "budgets"}</p>
      <div class="relative w-full sm:w-72">
        <Search class="pointer-events-none absolute left-2.5 top-2 size-4 text-muted-foreground" />
        <label class="sr-only" for="budget-search">Search budgets</label>
        <Input id="budget-search" class="pl-8" type="search" placeholder="Search budgets or labels..." bind:value={search} />
      </div>
    </CardHeader>

    {#if error}
      <CardContent class="space-y-4 pt-6"><Alert variant="destructive"><AlertDescription>{error}</AlertDescription></Alert><Button variant="outline" onclick={loadBudgets}>Try again</Button></CardContent>
    {:else if isLoading}
      <CardContent class="py-12 text-center text-sm text-muted-foreground">Loading budgets...</CardContent>
    {:else}
      {#if deleteError}
        <CardContent class="pb-0"><Alert variant="destructive"><AlertDescription>{deleteError}</AlertDescription></Alert></CardContent>
      {/if}
      <CardContent class="p-0">
        <Table class="min-w-[680px]">
          <TableHeader class="bg-muted/50"><TableRow><TableHead>Name</TableHead><TableHead>Type</TableHead><TableHead>Period</TableHead><TableHead>Starts</TableHead><TableHead>Amount</TableHead><TableHead>Status</TableHead><TableHead><span class="sr-only">Actions</span></TableHead></TableRow></TableHeader>
          <TableBody>
            {#each filteredBudgets as budget (budget.id)}
              <TableRow>
                <TableCell>
                  <div class="space-y-1.5">
                    <span class="font-medium">{budget.name}</span>
                    {#if budget.labels?.length}
                      <div class="flex flex-wrap gap-1" aria-label="Labels">
                        {#each budget.labels as label}
                          <Badge variant="secondary">{label}</Badge>
                        {/each}
                      </div>
                    {/if}
                  </div>
                </TableCell>
                <TableCell>{budget.type}</TableCell>
                <TableCell>{budget.interval ? `Every ${budget.interval} ${budget.intervalType?.toLocaleLowerCase()}` : "One-time"}</TableCell>
                <TableCell>{dateFormatter.format(new Date(budget.startsAt))}</TableCell>
                <TableCell>{amountFormatter.format(budget.amount)}</TableCell>
                <TableCell><Badge variant={budget.closedAt ? "secondary" : "default"}>{budget.closedAt ? "Closed" : "Active"}</Badge></TableCell>
                <TableCell class="text-right"><Button href={`/budgets/${budget.id}`} variant="outline" size="icon-xs" aria-label={`Edit ${budget.name}`}><Pencil /></Button><Button variant="destructive" size="icon-xs" onclick={() => deleteBudget(budget)} disabled={deletingId === budget.id} aria-label={`Delete ${budget.name}`} class="ml-2">{#if deletingId === budget.id}<LoaderCircle class="animate-spin" />{:else}<Trash2 />{/if}</Button></TableCell>
              </TableRow>
            {:else}
              <TableRow><TableCell colspan={7} class="py-12 text-center text-muted-foreground">No budgets match your search.</TableCell></TableRow>
            {/each}
          </TableBody>
        </Table>
      </CardContent>
    {/if}
  </Card>
</section>
