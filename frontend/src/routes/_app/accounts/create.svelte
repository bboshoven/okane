<script lang="ts">
  import AccountForm from "@/components/AccountForm.svelte";
  import { Button } from "@/components/ui/button";
  import SubTitle from "@/components/SubTitle.svelte";
  import Title from "@/components/Title.svelte";
  import { ArrowLeft } from "@lucide/svelte";
</script>

<section class="mx-auto max-w-2xl space-y-6 py-8">
  <div class="space-y-3">
    <Button href="/accounts" variant="ghost" size="sm" class="-ml-2"
      ><ArrowLeft />Back to accounts</Button
    >
    <div class="space-y-1">
      <Title>New account</Title><SubTitle
        >Add an account before recording transactions.</SubTitle
      >
    </div>
  </div>
  <AccountForm />
</section>
