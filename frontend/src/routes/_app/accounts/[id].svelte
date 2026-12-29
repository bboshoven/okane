<script lang="ts">
  import { onMount } from "svelte";
  import { route } from "sv-router/generated";
  import { fetchAccount, type Account } from "../../../api/accounts";
  import AccountForm from "@/components/AccountForm.svelte";
  import { Alert, AlertDescription } from "@/components/ui/alert";
  import { Button } from "@/components/ui/button";
  import { Card, CardContent } from "@/components/ui/card";
  import SubTitle from "@/components/SubTitle.svelte";
  import Title from "@/components/Title.svelte";
  import { ArrowLeft } from "@lucide/svelte";

  let account = $state<Account | null>(null);
  let error = $state<string | null>(null);
  const accountId = route.params.id;

  onMount(async () => {
    if (!accountId) {
      error = "Choose an account to edit.";
      return;
    }
    try {
      account = await fetchAccount({ accountId });
      if (!account) error = "This account could not be found.";
    } catch {
      error = "The account could not be loaded. Please try again.";
    }
  });
</script>

<section class="mx-auto max-w-2xl space-y-6 py-8">
  <div class="space-y-3">
    <Button href="/accounts" variant="ghost" size="sm" class="-ml-2"
      ><ArrowLeft />Back to accounts</Button
    >
    <div class="space-y-1">
      <Title>Edit account</Title><SubTitle
        >Update how this account appears in your transactions.</SubTitle
      >
    </div>
  </div>
  {#if error}<Card
      ><CardContent class="space-y-4 pt-6"
        ><Alert variant="destructive"
          ><AlertDescription>{error}</AlertDescription></Alert
        ><Button href="/accounts" variant="outline">Back to accounts</Button
        ></CardContent
      ></Card
    >{:else if account}<AccountForm {account} />{:else}<Card
      ><CardContent class="py-12 text-center text-sm text-muted-foreground"
        >Loading account...</CardContent
      ></Card
    >{/if}
</section>
