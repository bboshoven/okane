<script lang="ts">
  import { get } from "svelte/store";
  import { settings } from "@/state/settings";
  import { validStartDay } from "@/lib/period";
  import { Button } from "@/components/ui/button";
  import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
  import { Input } from "@/components/ui/input";
  import { Label } from "@/components/ui/label";
  import Title from "@/components/Title.svelte";
  import SubTitle from "@/components/SubTitle.svelte";

  const savedDay = get(settings).overviewStartDay;
  let startDay = $state<number | undefined>(validStartDay(savedDay) ? savedDay : 1);
  let saved = $state(false);

  function save(event: SubmitEvent) {
    event.preventDefault();
    const day = startDay;
    if (!validStartDay(day)) return;
    settings.update((value) => ({ ...value, overviewStartDay: day }));
    saved = true;
  }
</script>

<section class="space-y-6 py-8">
  <div class="space-y-1">
    <Title>Settings</Title>
    <SubTitle>Choose defaults for your overviews. Settings are saved in this browser.</SubTitle>
  </div>
  <Card class="max-w-2xl">
    <CardHeader>
      <CardTitle>Overview periods</CardTitle>
      <CardDescription>Set the default starting day for the monthly budget and spending by label overviews.</CardDescription>
    </CardHeader>
    <CardContent>
      <form class="space-y-6" onsubmit={save}>
        <div class="space-y-2">
          <Label for="overview-start-day">Default starting day of the month</Label>
          <Input id="overview-start-day" class="max-w-32" type="number" min={1} max={31} step={1} required bind:value={startDay} oninput={() => (saved = false)} aria-describedby="overview-start-day-help" />
          <p id="overview-start-day-help" class="text-sm text-muted-foreground">Choose a day from 1 to 31. Overviews open on the monthly period containing today. The chosen day starts a new period, including when it is today. Shorter months use their last day. You can still choose another date on the overview.</p>
        </div>
        <div class="flex items-center gap-3">
          <Button type="submit" disabled={!validStartDay(startDay)}>Save settings</Button>
          <p class="text-sm text-muted-foreground" role="status">{saved ? "Settings saved." : ""}</p>
        </div>
      </form>
    </CardContent>
  </Card>
</section>
