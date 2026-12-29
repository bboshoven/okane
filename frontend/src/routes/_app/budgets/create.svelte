<script lang="ts">
  import { format } from "date-fns";
  import { createForm, Field, Form, type SubmitEventHandler } from "@formisch/svelte";
  import * as v from "valibot";
  import { navigate } from "sv-router/generated";
  import { addPool, periodString, type IntervalType, type PoolType, type ScaleType } from "../../../api/pools";
  import { Alert, AlertDescription } from "@/components/ui/alert";
  import { Button } from "@/components/ui/button";
  import { Card, CardContent, CardDescription, CardFooter, CardHeader, CardTitle } from "@/components/ui/card";
  import { Input } from "@/components/ui/input";
  import { Label } from "@/components/ui/label";
  import SubTitle from "@/components/SubTitle.svelte";
  import Title from "@/components/Title.svelte";
  import { ArrowLeft, Save } from "@lucide/svelte";

  const CreateBudgetSchema = v.object({
    name: v.pipe(v.string(), v.nonEmpty("Enter a budget name.")),
    amount: v.pipe(v.string(), v.nonEmpty("Enter an amount."), v.check((value) => Number(value) > 0, "Enter an amount greater than zero.")),
    startsAt: v.pipe(v.string(), v.nonEmpty("Choose a start date.")),
    type: v.pipe(v.string(), v.nonEmpty("Choose a budget type.")),
    scaleType: v.pipe(v.string(), v.nonEmpty("Choose a scale type.")),
    interval: v.optional(v.string()),
    intervalType: v.optional(v.string()),
    labels: v.optional(v.string()),
  });
  const form = createForm({
    schema: CreateBudgetSchema,
    initialInput: { startsAt: format(new Date(), "yyyy-MM-dd") },
  });
  let isSubmitting = $state(false);
  let submitError = $state<string | null>(null);

  const handleSubmit: SubmitEventHandler<typeof CreateBudgetSchema> = async (output) => {
    isSubmitting = true;
    submitError = null;
    try {
      const interval = Number(output.interval);
      await addPool({
        name: output.name,
        amount: Number(output.amount),
        startsAt: output.startsAt,
        type: output.type as PoolType,
        scaleType: output.scaleType as ScaleType,
        closed: false,
        period: interval > 0 && output.intervalType ? periodString(interval, output.intervalType as IntervalType) : undefined,
        labels: output.labels?.split(",").map((label) => label.trim()).filter(Boolean) ?? [],
      });
      navigate("/budgets");
    } catch {
      submitError = "The budget could not be created. Please try again.";
    } finally {
      isSubmitting = false;
    }
  };
</script>

<section class="mx-auto max-w-2xl space-y-6 py-8">
  <div class="space-y-3"><Button href="/budgets" variant="ghost" size="sm" class="-ml-2"><ArrowLeft />Back to budgets</Button><div class="space-y-1"><Title>New budget</Title><SubTitle>Set a target for spending, saving, or income.</SubTitle></div></div>
  <Card>
    <CardHeader><CardTitle>Budget details</CardTitle><CardDescription>Create an open budget. You can close it after its target has been met.</CardDescription></CardHeader>
    <Form of={form} onsubmit={handleSubmit}>
      <CardContent class="space-y-5">
        {#if submitError}<Alert variant="destructive"><AlertDescription>{submitError}</AlertDescription></Alert>{/if}
        <Field of={form} path={["name"]}>{#snippet children(field)}<div class="space-y-2"><Label for="name">Name</Label><Input {...field.props} value={field.input} id="name" placeholder="e.g. Monthly groceries" />{#if field.errors}<p class="text-sm text-destructive">{field.errors[0]}</p>{/if}</div>{/snippet}</Field>
        <div class="grid gap-5 sm:grid-cols-2">
          <Field of={form} path={["amount"]}>{#snippet children(field)}<div class="space-y-2"><Label for="amount">Target amount</Label><Input {...field.props} value={field.input} id="amount" type="number" min="0" step="0.01" placeholder="0.00" />{#if field.errors}<p class="text-sm text-destructive">{field.errors[0]}</p>{/if}</div>{/snippet}</Field>
          <Field of={form} path={["startsAt"]}>{#snippet children(field)}<div class="space-y-2"><Label for="startsAt">Start date</Label><Input {...field.props} value={field.input} id="startsAt" type="date" />{#if field.errors}<p class="text-sm text-destructive">{field.errors[0]}</p>{/if}</div>{/snippet}</Field>
        </div>
        <div class="grid gap-5 sm:grid-cols-2">
          <Field of={form} path={["type"]}>{#snippet children(field)}<div class="space-y-2"><Label for="type">Budget type</Label><select {...field.props} value={field.input} id="type" class="h-8 w-full rounded-lg border border-input bg-transparent px-2.5 text-sm"><option value="">Select a type</option><option value="Expense">Expense</option><option value="Savings">Savings</option><option value="Income">Income</option></select>{#if field.errors}<p class="text-sm text-destructive">{field.errors[0]}</p>{/if}</div>{/snippet}</Field>
          <Field of={form} path={["scaleType"]}>{#snippet children(field)}<div class="space-y-2"><Label for="scaleType">Progression</Label><select {...field.props} value={field.input} id="scaleType" class="h-8 w-full rounded-lg border border-input bg-transparent px-2.5 text-sm"><option value="">Select a progression</option><option value="Even">Even</option><option value="Linear">Linear</option><option value="Logarithmic">Logarithmic</option></select>{#if field.errors}<p class="text-sm text-destructive">{field.errors[0]}</p>{/if}</div>{/snippet}</Field>
        </div>
        <div class="grid gap-5 sm:grid-cols-2">
          <Field of={form} path={["interval"]}>{#snippet children(field)}<div class="space-y-2"><Label for="interval">Repeat every <span class="text-muted-foreground">(optional)</span></Label><Input {...field.props} value={field.input} id="interval" type="number" min="1" placeholder="1" /></div>{/snippet}</Field>
          <Field of={form} path={["intervalType"]}>{#snippet children(field)}<div class="space-y-2"><Label for="intervalType">Interval</Label><select {...field.props} value={field.input} id="intervalType" class="h-8 w-full rounded-lg border border-input bg-transparent px-2.5 text-sm"><option value="">No repeat</option><option value="Days">Days</option><option value="Weeks">Weeks</option><option value="Months">Months</option><option value="Years">Years</option></select></div>{/snippet}</Field>
        </div>
        <Field of={form} path={["labels"]}>{#snippet children(field)}<div class="space-y-2"><Label for="labels">Labels <span class="text-muted-foreground">(optional)</span></Label><Input {...field.props} value={field.input} id="labels" placeholder="food, household" /><p class="text-xs text-muted-foreground">Separate labels with commas.</p></div>{/snippet}</Field>
      </CardContent>
      <CardFooter class="justify-end gap-2 border-t"><Button href="/budgets" variant="outline" disabled={isSubmitting}>Cancel</Button><Button type="submit" disabled={isSubmitting}><Save />{isSubmitting ? "Saving..." : "Create budget"}</Button></CardFooter>
    </Form>
  </Card>
</section>
