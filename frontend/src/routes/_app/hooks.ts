import type { Hooks } from "sv-router";
import { navigate } from "sv-router/generated";
import { validateToken } from "../../state/userState.svelte.ts";

export default {
  async beforeLoad() {
    if (!validateToken()) {
      throw navigate("/account/login");
    }
  },
} satisfies Hooks;
