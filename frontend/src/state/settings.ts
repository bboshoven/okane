import { persisted } from "svelte-persisted-store";

export const settings = persisted<{ overviewStartDay: number }>("settings", {
  overviewStartDay: 1,
});
