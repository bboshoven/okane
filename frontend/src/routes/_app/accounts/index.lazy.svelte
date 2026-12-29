<script lang="ts">
  import { onMount } from "svelte";
  import {
    fetchAccounts,
    removeAccount,
    type Account,
  } from "../../../api/accounts";
  import { Alert, AlertDescription } from "@/components/ui/alert";
  import { Badge } from "@/components/ui/badge";
  import { Button } from "@/components/ui/button";
  import { Card, CardContent, CardHeader } from "@/components/ui/card";
  import { Input } from "@/components/ui/input";
  import {
    Table,
    TableBody,
    TableCell,
    TableHead,
    TableHeader,
    TableRow,
  } from "@/components/ui/table";
  import SubTitle from "@/components/SubTitle.svelte";
  import Title from "@/components/Title.svelte";
  import {
    LoaderCircle,
    Pencil,
    Plus,
    RefreshCw,
    Search,
    Trash2,
  } from "@lucide/svelte";

  let accounts = $state<Account[]>([]);
  let search = $state("");
  let isLoading = $state(true);
  let error = $state<string | null>(null);
  let deleteError = $state<string | null>(null);
  let deletingId = $state<string | null>(null);
  const filteredAccounts = $derived(
    accounts.filter((account) =>
      [account.name, account.number, account.category].some((value) =>
        value?.toLocaleLowerCase().includes(search.trim().toLocaleLowerCase()),
      ),
    ),
  );

  const loadAccounts = async () => {
    isLoading = true;
    error = null;
    try {
      accounts = await fetchAccounts();
    } catch {
      error = "Accounts could not be loaded. Please try again.";
    } finally {
      isLoading = false;
    }
  };

  const deleteAccount = async (account: Account) => {
    if (!window.confirm(`Delete ${account.name}? This cannot be undone.`))
      return;
    deletingId = account.id;
    deleteError = null;
    try {
      await removeAccount(account.id);
      accounts = accounts.filter((item) => item.id !== account.id);
    } catch {
      deleteError = "The account could not be deleted. Please try again.";
    } finally {
      deletingId = null;
    }
  };

  onMount(() => void loadAccounts());
</script>

<section class="space-y-6 py-8">
  <div class="flex flex-col justify-between gap-4 sm:flex-row sm:items-end">
    <div class="space-y-1">
      <p class="text-sm font-medium text-muted-foreground">Setup</p>
      <Title>Accounts</Title><SubTitle
        >Manage the accounts used for your transactions.</SubTitle
      >
    </div>
    <div class="flex gap-2">
      <Button href="/accounts/create"><Plus />New account</Button><Button
        variant="outline"
        onclick={loadAccounts}
        disabled={isLoading}
        ><RefreshCw class={isLoading ? "animate-spin" : undefined} />{isLoading
          ? "Refreshing..."
          : "Refresh"}</Button
      >
    </div>
  </div>
  <Card>
    <CardHeader
      class="flex flex-col gap-3 border-b sm:flex-row sm:items-center sm:justify-between"
      ><p class="text-sm text-muted-foreground">
        {filteredAccounts.length}
        {filteredAccounts.length === 1 ? "account" : "accounts"}
      </p>
      <div class="relative w-full sm:w-72">
        <Search
          class="pointer-events-none absolute left-2.5 top-2 size-4 text-muted-foreground"
        /><label class="sr-only" for="account-search">Search accounts</label
        ><Input
          id="account-search"
          class="pl-8"
          type="search"
          placeholder="Search accounts..."
          bind:value={search}
        />
      </div></CardHeader
    >
    {#if error}
      <CardContent class="space-y-4 pt-6"
        ><Alert variant="destructive"
          ><AlertDescription>{error}</AlertDescription></Alert
        ><Button variant="outline" onclick={loadAccounts}>Try again</Button
        ></CardContent
      >
    {:else if isLoading}
      <CardContent class="py-12 text-center text-sm text-muted-foreground"
        >Loading accounts...</CardContent
      >
    {:else}
      {#if deleteError}<CardContent class="pb-0"
          ><Alert variant="destructive"
            ><AlertDescription>{deleteError}</AlertDescription></Alert
          ></CardContent
        >{/if}
      <CardContent class="p-0"
        ><Table class="min-w-[620px]"
          ><TableHeader class="bg-muted/50"
            ><TableRow
              ><TableHead>Name</TableHead><TableHead>Number</TableHead
              ><TableHead>Category</TableHead><TableHead>Status</TableHead
              ><TableHead><span class="sr-only">Actions</span></TableHead
              ></TableRow
            ></TableHeader
          ><TableBody
            >{#each filteredAccounts as account (account.id)}<TableRow
                ><TableCell class="font-medium">{account.name}</TableCell
                ><TableCell>{account.number}</TableCell><TableCell
                  >{account.category || "-"}</TableCell
                ><TableCell
                  >{#if account.main}<Badge>Primary</Badge>{:else}<Badge
                      variant="secondary">Standard</Badge
                    >{/if}</TableCell
                ><TableCell class="text-right"
                  ><Button
                    href={`/accounts/${encodeURIComponent(account.id)}`}
                    variant="ghost"
                    size="icon-xs"
                    aria-label={`Edit ${account.name}`}><Pencil /></Button
                  ><Button
                    variant="destructive"
                    size="icon-xs"
                    onclick={() => deleteAccount(account)}
                    disabled={deletingId === account.id}
                    aria-label={`Delete ${account.name}`}
                    >{#if deletingId === account.id}<LoaderCircle
                        class="animate-spin"
                      />{:else}<Trash2 />{/if}</Button
                  ></TableCell
                ></TableRow
              >{:else}<TableRow
                ><TableCell
                  colspan={5}
                  class="py-12 text-center text-muted-foreground"
                  >No accounts match your search.</TableCell
                ></TableRow
              >{/each}</TableBody
          ></Table
        ></CardContent
      >
    {/if}
  </Card>
</section>
