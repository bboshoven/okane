<script lang="ts">
  import {
    createForm,
    Field,
    Form,
    type SubmitEventHandler,
  } from "@formisch/svelte";
  import * as v from "valibot";
  import { navigate } from "sv-router/generated";
  import { register } from "../../../api/user.ts";
  import { Alert, AlertDescription } from "@/components/ui/alert";
  import { Button } from "@/components/ui/button";
  import {
    Card,
    CardContent,
    CardDescription,
    CardHeader,
    CardTitle,
  } from "@/components/ui/card";
  import { Input } from "@/components/ui/input";
  import { Label } from "@/components/ui/label";
  import { WalletCards } from "@lucide/svelte";

  const RegisterSchema = v.pipe(
    v.object({
      username: v.pipe(
        v.string(),
        v.nonEmpty("Please enter your email."),
        v.email("The email address is badly formatted."),
      ),
      password: v.pipe(
        v.string(),
        v.minLength(8, "Password must be at least 8 characters."),
      ),
      repeatPassword: v.pipe(
        v.string(),
        v.nonEmpty("Please confirm your password."),
      ),
    }),
    v.forward(
      v.check(
        (input) => input.password === input.repeatPassword,
        "Passwords do not match.",
      ),
      ["repeatPassword"],
    ),
  );

  const form = createForm({
    schema: RegisterSchema,
  });
  let isSubmitting = $state(false);
  let error = $state<string | null>(null);

  const handleSubmit: SubmitEventHandler<typeof RegisterSchema> = async (
    output,
  ) => {
    isSubmitting = true;
    error = null;
    try {
      await register({
        userName: output.username,
        password: output.password,
        repeatPassword: output.repeatPassword,
      });
      navigate("/account/login");
    } catch {
      error = "We could not create your account. Please try again.";
    } finally {
      isSubmitting = false;
    }
  };
</script>

<Card class="w-full max-w-sm">
  <CardHeader class="space-y-3">
    <div
      class="grid size-10 place-items-center rounded-lg bg-primary text-primary-foreground"
    >
      <WalletCards class="size-5" />
    </div>
    <div class="space-y-1">
      <CardTitle class="text-2xl">Create your account</CardTitle>
      <CardDescription>Start managing your money in one place.</CardDescription>
    </div>
  </CardHeader>
  <CardContent>
    {#if error}
      <Alert variant="destructive" class="mb-4"
        ><AlertDescription>{error}</AlertDescription></Alert
      >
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
              placeholder="At least 8 characters"
            />
          </div>
        {/snippet}
      </Field>

      <Field of={form} path={["repeatPassword"]}>
        {#snippet children(field)}
          <div class="space-y-2">
            <Label for="repeat-password">Confirm password</Label>
            <Input
              {...field.props}
              value={field.input}
              type="password"
              id="repeat-password"
              placeholder="Repeat your password"
            />
          </div>
        {/snippet}
      </Field>

      <Button type="submit" class="w-full" disabled={isSubmitting}
        >{isSubmitting ? "Creating account..." : "Create account"}</Button
      >
    </Form>
  </CardContent>
</Card>
