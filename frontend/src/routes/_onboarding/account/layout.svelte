<script lang="ts">
  import type { Snippet } from "svelte";

  let { children }: { children: Snippet } = $props();
</script>

<div class="flex min-h-screen items-center justify-center bg-muted/30 p-4">
  {@render children()}
</div>
