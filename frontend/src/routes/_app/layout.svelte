<script lang="ts">
  import type { Snippet } from "svelte";
  import { setTheme, signoutState, userState } from "../../state/userState.svelte";
  import { navigate } from "sv-router/generated";
  import { Button } from "@/components/ui/button";
  import { Landmark, LogOut, Moon, ReceiptText, Settings, Sun, WalletCards } from "@lucide/svelte";

  let { children }: { children: Snippet } = $props();
  const logout = () => {
    signoutState();
    navigate("/account/login");
  };
  const isDark = $derived($userState.theme === "dark");
</script>

<div class="min-h-screen bg-muted/30">
  <header class="border-b bg-background">
    <nav class="mx-auto flex min-h-16 max-w-6xl items-center justify-between gap-4 px-4 sm:px-6" aria-label="Main navigation">
      <a class="flex items-center gap-2 font-semibold tracking-tight" href="/">
        <span class="grid size-8 place-items-center rounded-lg bg-primary text-primary-foreground"><WalletCards class="size-4" /></span>
        Money
      </a>
      <div class="flex items-center gap-1">
        <Button href="/" variant="ghost" size="sm"><Landmark />Overview</Button>
        <Button href="/accounts" variant="ghost" size="sm"><WalletCards />Accounts</Button>
        <Button href="/transactions" variant="ghost" size="sm"><ReceiptText />Transactions</Button>
        <Button href="/budgets" variant="ghost" size="sm">Budgets</Button>
        <Button href="/settings" variant="ghost" size="icon" aria-label="Settings"><Settings /></Button>
        <Button
          variant="ghost"
          size="icon"
          onclick={() => setTheme(isDark ? "light" : "dark")}
          aria-label={`Switch to ${isDark ? "light" : "dark"} mode`}
        >
          {#if isDark}
            <Moon />
          {:else}
            <Sun />
          {/if}
        </Button>
        <Button variant="ghost" size="sm" onclick={logout} aria-label="Log out"><LogOut /><span class="hidden sm:inline">Log out</span></Button>
      </div>
    </nav>
  </header>
  <main class="mx-auto w-full max-w-6xl px-4 sm:px-6">
    {@render children()}
  </main>
</div>
