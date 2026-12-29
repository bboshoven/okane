<script lang="ts">
  import {
    createForm,
    Field,
    Form,
    type SubmitEventHandler,
  } from "@formisch/svelte";
  import * as v from "valibot";
  import { navigate } from "sv-router/generated";
  import { login } from "../../../api/user.ts";
  import { setLoginState } from "../../../state/userState.svelte.ts";
  import { Alert, AlertDescription } from "@/components/ui/alert";
  import { Button } from "@/components/ui/button";
  import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
  import { Input } from "@/components/ui/input";
  import { Label } from "@/components/ui/label";
  import { WalletCards } from "@lucide/svelte";

  const LoginSchema = v.object({
    username: v.pipe(
      v.string(),
      v.nonEmpty("Please enter your email."),
      v.email("The email address is badly formatted."),
    ),
    password: v.pipe(v.string(), v.nonEmpty("Please enter your password.")),
  });

  const form = createForm({
    schema: LoginSchema,
  });
  let isSubmitting = $state(false);
  let error = $state<string | null>(null);

  const handleSubmit: SubmitEventHandler<typeof LoginSchema> = async (
    output,
    _event,
  ) => {
    isSubmitting = true;
    error = null;
    try {
      const result = await login({
        userName: output.username,
        password: output.password,
        rememberMe: true,
      });
      setLoginState(result);
      navigate("/");
    } catch {
      error = "We could not sign you in. Check your details and try again.";
    } finally {
      isSubmitting = false;
    }
  };
</script>

<Card class="w-full max-w-sm">
  <CardHeader class="space-y-3">
    <div class="grid size-10 place-items-center rounded-lg bg-primary text-primary-foreground"><WalletCards class="size-5" /></div>
    <div class="space-y-1">
      <CardTitle class="text-2xl">Welcome back</CardTitle>
      <CardDescription>Sign in to manage your money.</CardDescription>
    </div>
  </CardHeader>
  <CardContent>
  {#if error}
    <Alert variant="destructive" class="mb-4"><AlertDescription>{error}</AlertDescription></Alert>
  {/if}
  <Form of={form} onsubmit={handleSubmit} class="space-y-4">
    <Field of={form} path={["username"]}>
      {#snippet children(field)}
        <div class="space-y-2">
        <Label for="username">Email address</Label>
        <Input
          {...field.props}
          value={field.input}
          type="email"
          id="username"
          placeholder="you@example.com"
        />
        </div>
      {/snippet}
    </Field>

    <Field of={form} path={["password"]}>
      {#snippet children(field)}
        <div class="space-y-2">
        <Label for="password">Password</Label>
        <Input
          {...field.props}
          value={field.input}
          type="password"
          id="password"
          placeholder="Password"
        />
        </div>
      {/snippet}
    </Field>

    <Button type="submit" class="w-full" disabled={isSubmitting}>{isSubmitting ? "Signing in..." : "Sign in"}</Button>
  </Form>
  </CardContent>
</Card>
