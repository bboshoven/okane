<script lang="ts">
  import { cn } from "@/lib/utils.js";
  import type { HTMLAttributes } from "svelte/elements";

  let {
    class: className,
    children,
    ...restProps
  }: HTMLAttributes<HTMLHeadingElement> = $props();
</script>

<h1 class={cn("text-3xl font-semibold tracking-tight", className)} {...restProps}>
  {@render children?.()}
</h1>
