<script lang="ts">
    import { onMount } from "svelte";
    import { CircleX } from "@lucide/svelte";
    import type { Task } from "$lib/types/task";

    let {
        initialTasks = [],
        apiBaseUrl,
    }: {
        initialTasks?: Task[];
        apiBaseUrl: string;
    } = $props();

    let tasks = $state<Task[]>([]);

    onMount(() => {
        tasks = initialTasks.map((task) => ({ ...task }));
    });

    let newTaskTitle = $state("");

    async function addTask() {
        if (newTaskTitle.trim() === "") return;

        const response = await fetch(`${apiBaseUrl}/api/tasks`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
            body: JSON.stringify({
                title: newTaskTitle,
                isCompleted: false,
            }),
        });

        if (!response.ok) {
            return;
        }

        const createdTask = (await response.json()) as Task;
        tasks = [...tasks, createdTask];

        newTaskTitle = "";
    }

    async function deleteTask(id: number) {
        const response = await fetch(`${apiBaseUrl}/api/tasks/${id}`, {
            method: "DELETE",
        });

        if (!response.ok) {
            return;
        }

        tasks = tasks.filter((t) => t.id !== id);
    }

    async function toggleTask(id: number) {
        const task = tasks.find((t) => t.id === id);
        if (!task) {
            return;
        }

        const response = await fetch(`${apiBaseUrl}/api/tasks/${id}`, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json",
            },
            body: JSON.stringify({
                title: task.title,
                isCompleted: !task.isCompleted,
            }),
        });

        if (!response.ok) {
            return;
        }

        const updatedTask = (await response.json()) as Task;
        tasks = tasks.map((t) => (t.id === id ? updatedTask : t));
    }
</script>

<div class="min-h-screen px-4">
    <div class="max-w-sm min-w-sm mx-auto overflow-hidden p-2">
        <h1 class="text-2xl font-bold mb-6 text-center">Tasks</h1>

        <div class="flex gap-2 mb-6 flex-col items-center">
            <input
                type="text"
                bind:value={newTaskTitle}
                class="flex-1 border p-2 rounded"
                placeholder="new task"
                onkeydown={(e) => e.key === "Enter" && addTask()}
            />
            <button class="px-4 rounded border w-fit" onclick={addTask}>
                add
            </button>
        </div>

        <ul class="space-y-2">
            {#each tasks as task}
                <li
                    class="flex items-center justify-between border p-2 rounded gap-2"
                >
                    <div class="flex items-center gap-2 min-w-0">
                        <input
                            type="checkbox"
                            checked={task.isCompleted}
                            onchange={() => toggleTask(task.id)}
                        />
                        <span
                            class="wrap-break-words min-w-0 {task.isCompleted
                                ? 'line-through text-gray-400'
                                : ''}"
                        >
                            {task.title}
                        </span>
                    </div>
                    <button
                        class="shrink-0"
                        onclick={() => deleteTask(task.id)}
                    >
                        <CircleX size={20} />
                    </button>
                </li>
            {/each}
        </ul>

        {#if tasks.length === 0}
            <p>no tasks yet</p>
        {/if}
    </div>
</div>
