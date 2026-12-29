<script lang="ts">
  let count: number = $state(0)
  const increment = () => {
    count += 1
  }
</script>

<button type="button" class="border rounded border-amber-400 bg-amber-100" onclick={increment}>
  Count is {count}
</button>
