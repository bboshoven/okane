<script lang="ts">
  import { createForm, Field, Form, type SubmitEventHandler } from "@formisch/svelte";
  import * as v from "valibot";
  import { navigate } from "sv-router/generated";
  import { addAccount, updateAccount, type Account } from "@/api/accounts";
  import { Alert, AlertDescription } from "@/components/ui/alert";
  import { Button } from "@/components/ui/button";
  import { Card, CardContent, CardDescription, CardFooter, CardHeader, CardTitle } from "@/components/ui/card";
  import { Input } from "@/components/ui/input";
  import { Label } from "@/components/ui/label";
  import { Save } from "@lucide/svelte";

  let { account }: { account?: Account } = $props();
  // The account is intentionally captured once to initialize the form.
  // svelte-ignore state_referenced_locally
  const initialAccount = account;

  const AccountSchema = v.object({
    name: v.pipe(v.string(), v.nonEmpty("Enter an account name.")),
    number: v.pipe(v.string(), v.nonEmpty("Enter an account number.")),
    category: v.optional(v.string()),
    main: v.boolean(),
  });
  const form = createForm({
    schema: AccountSchema,
    initialInput: {
      name: initialAccount?.name ?? "",
      number: initialAccount?.number ?? "",
      category: initialAccount?.category ?? "",
      main: initialAccount?.main ?? false,
    },
  });
  let isSubmitting = $state(false);
  let submitError = $state<string | null>(null);

  const handleSubmit: SubmitEventHandler<typeof AccountSchema> = async (output) => {
    isSubmitting = true;
    submitError = null;
    try {
      const data = {
        name: output.name,
        number: output.number,
        category: output.category?.trim() || undefined,
        main: output.main,
      };
      if (account) {
        await updateAccount({ id: account.id, ...data });
      } else {
        await addAccount(data);
      }
      navigate("/accounts");
    } catch {
      submitError = `The account could not be ${account ? "updated" : "created"}. Please try again.`;
    } finally {
      isSubmitting = false;
    }
  };
</script>

<Card>
  <CardHeader>
    <CardTitle>Account details</CardTitle>
    <CardDescription>Use a recognizable name and number to identify this account in your transactions.</CardDescription>
  </CardHeader>
  <Form of={form} onsubmit={handleSubmit}>
    <CardContent class="space-y-5">
      {#if submitError}<Alert variant="destructive"><AlertDescription>{submitError}</AlertDescription></Alert>{/if}
      <div class="grid gap-5 sm:grid-cols-2">
        <Field of={form} path={["name"]}>
          {#snippet children(field)}
            <div class="space-y-2"><Label for="name">Account name</Label><Input {...field.props} value={field.input} id="name" placeholder="e.g. Everyday checking" />{#if field.errors}<p class="text-sm text-destructive">{field.errors[0]}</p>{/if}</div>
          {/snippet}
        </Field>
        <Field of={form} path={["number"]}>
          {#snippet children(field)}
            <div class="space-y-2"><Label for="number">Account number</Label><Input {...field.props} value={field.input} id="number" placeholder="e.g. 1234" />{#if field.errors}<p class="text-sm text-destructive">{field.errors[0]}</p>{/if}</div>
          {/snippet}
        </Field>
      </div>
      <Field of={form} path={["category"]}>
        {#snippet children(field)}
          <div class="space-y-2"><Label for="category">Category <span class="text-muted-foreground">(optional)</span></Label><Input {...field.props} value={field.input} id="category" placeholder="e.g. Checking, savings, credit card" /></div>
        {/snippet}
      </Field>
      <Field of={form} path={["main"]}>
        {#snippet children(field)}
          <label class="flex items-start gap-3 rounded-lg border p-3">
            <input {...field.props} checked={field.input} id="main" type="checkbox" class="mt-0.5 size-4 rounded border-input accent-primary" />
            <span><span class="block text-sm font-medium">Primary account</span><span class="block text-sm text-muted-foreground">Use this as your main account.</span></span>
          </label>
        {/snippet}
      </Field>
    </CardContent>
    <CardFooter class="justify-end gap-2 border-t"><Button href="/accounts" variant="outline" disabled={isSubmitting}>Cancel</Button><Button type="submit" disabled={isSubmitting}><Save />{isSubmitting ? "Saving..." : account ? "Save changes" : "Create account"}</Button></CardFooter>
  </Form>
</Card>
