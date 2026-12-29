<script lang="ts">
  import { onMount } from "svelte";
  import { createForm, Field, Form, type SubmitEventHandler } from "@formisch/svelte";
  import * as v from "valibot";
  import { navigate, route } from "sv-router/generated";
  import { fetchPool, periodString, updatePool, type IntervalType, type Pool, type PoolType, type ScaleType } from "../../../api/pools";
  import { Alert, AlertDescription } from "@/components/ui/alert";
  import { Button } from "@/components/ui/button";
  import { Card, CardContent, CardDescription, CardFooter, CardHeader, CardTitle } from "@/components/ui/card";
  import { Input } from "@/components/ui/input";
  import { Label } from "@/components/ui/label";
  import SubTitle from "@/components/SubTitle.svelte";
  import Title from "@/components/Title.svelte";
  import { ArrowLeft, Save } from "@lucide/svelte";

  const schema = v.object({ name: v.pipe(v.string(), v.nonEmpty("Enter a budget name.")), amount: v.pipe(v.string(), v.nonEmpty("Enter an amount."), v.check((value) => Number(value) > 0, "Enter an amount greater than zero.")), startsAt: v.pipe(v.string(), v.nonEmpty("Choose a start date.")), type: v.pipe(v.string(), v.nonEmpty("Choose a budget type.")), scaleType: v.pipe(v.string(), v.nonEmpty("Choose a scale type.")), interval: v.optional(v.string()), intervalType: v.optional(v.string()), labels: v.optional(v.string()) });
  let budget = $state<Pool | null>(null);
  let error = $state<string | null>(null);
  let isSubmitting = $state(false);
  const budgetId = route.params.id;

  onMount(async () => {
    if (!budgetId) { error = "Choose a budget to edit."; return; }
    try { budget = await fetchPool({ poolId: budgetId }) ?? null; if (!budget) error = "This budget could not be found."; }
    catch { error = "The budget could not be loaded. Please try again."; }
  });
</script>

<section class="mx-auto max-w-2xl space-y-6 py-8">
  <div class="space-y-3"><Button href="/budgets" variant="ghost" size="sm" class="-ml-2"><ArrowLeft />Back to budgets</Button><div class="space-y-1"><Title>Edit budget</Title><SubTitle>Update this budget's target and schedule.</SubTitle></div></div>
  {#if error}
    <Card><CardContent class="space-y-4 pt-6"><Alert variant="destructive"><AlertDescription>{error}</AlertDescription></Alert><Button href="/budgets" variant="outline">Back to budgets</Button></CardContent></Card>
  {:else if budget}
    {@render BudgetForm(budget)}
  {:else}
    <Card><CardContent class="py-12 text-center text-sm text-muted-foreground">Loading budget...</CardContent></Card>
  {/if}
</section>

{#snippet BudgetForm(budget: Pool)}
  {@const form = createForm({ schema, initialInput: { name: budget.name, amount: String(budget.amount), startsAt: budget.startsAt.slice(0, 10), type: budget.type, scaleType: budget.scaleType ?? "", interval: budget.interval ? String(budget.interval) : "", intervalType: budget.intervalType ?? "", labels: (budget.labels ?? []).join(", ") } })}
  {@const handleSubmit: SubmitEventHandler<typeof schema> = async (output) => { isSubmitting = true; error = null; try { const interval = Number(output.interval); await updatePool({ id: budget.id, name: output.name, amount: Number(output.amount), startsAt: output.startsAt, type: output.type as PoolType, scaleType: output.scaleType as ScaleType, closed: Boolean(budget.closedAt), labels: output.labels?.split(",").map((label) => label.trim()).filter(Boolean) ?? [], period: interval > 0 && output.intervalType ? periodString(interval, output.intervalType as IntervalType) : undefined }); navigate("/budgets"); } catch { error = "The budget could not be updated. Please try again."; } finally { isSubmitting = false; } }}
  <Card><CardHeader><CardTitle>Budget details</CardTitle><CardDescription>Changes take effect when you save them.</CardDescription></CardHeader><Form of={form} onsubmit={handleSubmit}><CardContent class="space-y-5">
    {#if error}<Alert variant="destructive"><AlertDescription>{error}</AlertDescription></Alert>{/if}
    <Field of={form} path={["name"]}>{#snippet children(field)}<div class="space-y-2"><Label for="name">Name</Label><Input {...field.props} value={field.input} id="name" />{#if field.errors}<p class="text-sm text-destructive">{field.errors[0]}</p>{/if}</div>{/snippet}</Field>
    <div class="grid gap-5 sm:grid-cols-2"><Field of={form} path={["amount"]}>{#snippet children(field)}<div class="space-y-2"><Label for="amount">Target amount</Label><Input {...field.props} value={field.input} id="amount" type="number" min="0" step="0.01" />{#if field.errors}<p class="text-sm text-destructive">{field.errors[0]}</p>{/if}</div>{/snippet}</Field><Field of={form} path={["startsAt"]}>{#snippet children(field)}<div class="space-y-2"><Label for="startsAt">Start date</Label><Input {...field.props} value={field.input} id="startsAt" type="date" />{#if field.errors}<p class="text-sm text-destructive">{field.errors[0]}</p>{/if}</div>{/snippet}</Field></div>
    <div class="grid gap-5 sm:grid-cols-2"><Field of={form} path={["type"]}>{#snippet children(field)}<div class="space-y-2"><Label for="type">Budget type</Label><select {...field.props} value={field.input} id="type" class="h-8 w-full rounded-lg border border-input bg-transparent px-2.5 text-sm"><option value="">Select a type</option><option value="Expense">Expense</option><option value="Savings">Savings</option><option value="Income">Income</option></select>{#if field.errors}<p class="text-sm text-destructive">{field.errors[0]}</p>{/if}</div>{/snippet}</Field><Field of={form} path={["scaleType"]}>{#snippet children(field)}<div class="space-y-2"><Label for="scaleType">Progression</Label><select {...field.props} value={field.input} id="scaleType" class="h-8 w-full rounded-lg border border-input bg-transparent px-2.5 text-sm"><option value="">Select a progression</option><option value="Even">Even</option><option value="Linear">Linear</option><option value="Logarithmic">Logarithmic</option></select>{#if field.errors}<p class="text-sm text-destructive">{field.errors[0]}</p>{/if}</div>{/snippet}</Field></div>
    <div class="grid gap-5 sm:grid-cols-2"><Field of={form} path={["interval"]}>{#snippet children(field)}<div class="space-y-2"><Label for="interval">Repeat every <span class="text-muted-foreground">(optional)</span></Label><Input {...field.props} value={field.input} id="interval" type="number" min="1" /></div>{/snippet}</Field><Field of={form} path={["intervalType"]}>{#snippet children(field)}<div class="space-y-2"><Label for="intervalType">Interval</Label><select {...field.props} value={field.input} id="intervalType" class="h-8 w-full rounded-lg border border-input bg-transparent px-2.5 text-sm"><option value="">No repeat</option><option value="Days">Days</option><option value="Weeks">Weeks</option><option value="Months">Months</option><option value="Years">Years</option></select></div>{/snippet}</Field></div>
    <Field of={form} path={["labels"]}>{#snippet children(field)}<div class="space-y-2"><Label for="labels">Labels <span class="text-muted-foreground">(optional)</span></Label><Input {...field.props} value={field.input} id="labels" placeholder="food, household" /><p class="text-xs text-muted-foreground">Separate labels with commas. Clear this field to remove all labels.</p></div>{/snippet}</Field>
  </CardContent><CardFooter class="justify-end gap-2 border-t"><Button href="/budgets" variant="outline" disabled={isSubmitting}>Cancel</Button><Button type="submit" disabled={isSubmitting}><Save />{isSubmitting ? "Saving..." : "Save changes"}</Button></CardFooter></Form></Card>
{/snippet}
