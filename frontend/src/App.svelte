<script lang="ts">
	import { onMount } from "svelte";
	import { Router } from "sv-router";
	import "sv-router/generated";
	import { setTheme, userState, type Theme } from "./state/userState.svelte";

	const systemTheme = (): Theme =>
		window.matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "light";

	onMount(() => {
		const unsubscribe = userState.subscribe((state) => {
			const theme = state.theme ?? systemTheme();
			document.documentElement.classList.toggle("dark", theme === "dark");
			if (!state.theme) setTheme(theme);
		});
		return unsubscribe;
	});
</script>

<Router />
