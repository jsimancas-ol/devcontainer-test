<script lang="ts">
    import Clock from "$lib/components/clock.svelte";
    import Tasks from "$lib/components/tasks.svelte";
    import type { PageData } from "./$types";

    let { data }: { data: PageData } = $props();
</script>

<div class="flex flex-col items-center p-4">
    <Clock />
    <Tasks initialTasks={data.tasks} apiBaseUrl={data.apiBaseUrl} />
</div>
