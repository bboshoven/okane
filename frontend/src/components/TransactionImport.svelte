<script lang="ts">
  import { LoaderCircle, Upload } from "@lucide/svelte";
  import { isAxiosError } from "axios";
  import { importTransactions, type TransactionImportResult } from "../api/transactions";
  import { Alert, AlertDescription } from "@/components/ui/alert";
  import { Button } from "@/components/ui/button";
  import { Input } from "@/components/ui/input";
  import { Label } from "@/components/ui/label";

  let { disabled, onImported }: {
    disabled: boolean;
    onImported: (result: TransactionImportResult) => void;
  } = $props();

  const banks = [{ id: "rabobank", name: "Rabobank" }];
  let dialog: HTMLDialogElement;
  let bank = $state(banks[0].id);
  let files = $state<FileList>();
  let uploading = $state(false);
  let error = $state("");

  function openDialog() {
    error = "";
    files = new DataTransfer().files;
    dialog.showModal();
  }

  async function submit(event: SubmitEvent) {
    event.preventDefault();
    const file = files?.[0];
    if (!file || uploading) return;
    if (!file.size || file.size > 5 * 1024 * 1024) {
      error = "Choose a non-empty CSV file up to 5 MiB.";
      return;
    }

    uploading = true;
    error = "";
    try {
      const result = await importTransactions(bank, file);
      dialog.close();
      onImported(result);
    } catch (cause) {
      const response = isAxiosError(cause) ? cause.response : undefined;
      error = response?.status === 400 && typeof response.data === "string"
        ? response.data
        : "Upload failed. Check your connection and try again.";
    } finally {
      uploading = false;
    }
  }
</script>

<Button variant="outline" onclick={openDialog} {disabled}>
  <Upload />Upload CSV
</Button>

<dialog
  bind:this={dialog}
  aria-labelledby="import-title"
  class="m-auto w-[calc(100%-2rem)] max-w-md rounded-xl border bg-card p-6 text-card-foreground shadow-xl backdrop:bg-black/50"
  oncancel={(event) => { if (uploading) event.preventDefault(); }}
>
  <form class="space-y-5" onsubmit={submit}>
    <div class="space-y-1">
      <h2 id="import-title" class="text-xl font-semibold">Upload transactions</h2>
      <p class="text-sm text-muted-foreground">
        Choose a CSV export from your bank. Each account in the file must already exist in Okane.
      </p>
    </div>
    <div class="space-y-2">
      <Label for="import-bank">Bank</Label>
      <select
        id="import-bank"
        class="h-8 w-full rounded-lg border border-input bg-transparent px-2.5 text-sm outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50"
        bind:value={bank}
        disabled={uploading}
      >
        {#each banks as option (option.id)}
          <option value={option.id}>{option.name}</option>
        {/each}
      </select>
    </div>
    <div class="space-y-2">
      <Label for="import-file">CSV file</Label>
      <Input id="import-file" type="file" accept=".csv,text/csv" required
        bind:files disabled={uploading} onchange={() => error = ""}
        aria-describedby="import-limits" />
      <p id="import-limits" class="text-xs text-muted-foreground">
        EUR only · Up to 5 MiB and 10,000 transactions
      </p>
    </div>
    {#if error}
      <Alert variant="destructive"><AlertDescription>{error}</AlertDescription></Alert>
    {/if}
    <div class="flex justify-end gap-2">
      <Button type="button" variant="outline" disabled={uploading} onclick={() => dialog.close()}>Cancel</Button>
      <Button type="submit" disabled={!files?.length || uploading}>
        {#if uploading}
          <LoaderCircle class="animate-spin" />Uploading…
        {:else}
          <Upload />Upload
        {/if}
      </Button>
    </div>
  </form>
</dialog>
