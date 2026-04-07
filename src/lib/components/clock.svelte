<script lang="ts">
    import { Settings } from "@lucide/svelte";

    type State = {
        name: string;
        seconds: number;
    };
    let states: State[] = $state([
        { name: "focus", seconds: 1500 },
        { name: "short break", seconds: 300 },
        { name: "long break", seconds: 900 },
    ]);

    let currentStateIndex = $state(0);
    let currentState = $derived(states[currentStateIndex]);

    let completedFocusSessions = $state(0);
    let timeLeft = $state(states[0].seconds);

    let intervalId: ReturnType<typeof setInterval> | null = null;
    let showConfig = $state(false);

    // Temp config values (edited in modal, saved on confirm)
    let configFocus = $state(25);
    let configShort = $state(5);
    let configLong = $state(15);

    function openConfig() {
        configFocus = states[0].seconds / 60;
        configShort = states[1].seconds / 60;
        configLong = states[2].seconds / 60;
        showConfig = true;
    }

    function saveConfig() {
        states[0].seconds = configFocus * 60;
        states[1].seconds = configShort * 60;
        states[2].seconds = configLong * 60;
        timeLeft = states[currentStateIndex].seconds;
        stop();
        showConfig = false;
    }

    function nextState() {
        if (currentState.name === "focus") {
            const newCount = completedFocusSessions + 1;
            completedFocusSessions = newCount;
            currentStateIndex = newCount % 4 === 0 ? 2 : 1;
        } else {
            currentStateIndex = 0;
        }
        timeLeft = states[currentStateIndex].seconds;
        beep();
    }

    function countdown() {
        if (intervalId) return;
        intervalId = setInterval(() => {
            if (timeLeft <= 0) {
                clearInterval(intervalId!);
                intervalId = null;
                nextState();
                return;
            }
            timeLeft--;
        }, 1000);
    }

    function stop() {
        if (intervalId) {
            clearInterval(intervalId);
            intervalId = null;
        }
    }

    function reset() {
        stop();
        timeLeft = currentState.seconds;
    }

    function updateState(index: number): void {
        currentStateIndex = index;
        stop();
        timeLeft = states[index].seconds;
    }

    function formatTime(seconds: number) {
        const m = Math.floor(seconds / 60)
            .toString()
            .padStart(2, "0");
        const s = (seconds % 60).toString().padStart(2, "0");
        return `${m}:${s}`;
    }

    function beep(times: number = 3) {
        const ctx = new AudioContext();
        const gainNode = ctx.createGain();
        gainNode.connect(ctx.destination);
        gainNode.gain.value = 0.3;
        for (let i = 0; i < times; i++) {
            const oscillator = ctx.createOscillator();
            oscillator.connect(gainNode);
            oscillator.type = "sine";
            oscillator.frequency.value = 880;
            const start = ctx.currentTime + i * 0.4;
            oscillator.start(start);
            oscillator.stop(start + 0.2);
        }
    }
</script>

<svelte:head>
    <title>{formatTime(timeLeft)} - {currentState.name}</title>
</svelte:head>

<div class="flex flex-col gap-2 items-center">
    <div class="flex gap-2">
        {#each states as state, i}
            <button
                class="text-xl px-2 py-1 rounded-md border {currentStateIndex ===
                i
                    ? 'font-bold bg-black text-white'
                    : 'opacity-50'}"
                onclick={() => updateState(i)}
            >
                {state.name}
            </button>
        {/each}
        <button
            class="text-xl px-2 py-1 rounded-md border border-blue-400 text-blue-400 hover:bg-blue-400 hover:text-white"
            onclick={openConfig}
        >
            <Settings size={20} />
        </button>
    </div>

    <div class="text-sm text-gray-500">
        Focus sessions: {completedFocusSessions}
    </div>

    <div class="text-[5rem] font-monomaniac">
        {formatTime(timeLeft)}
    </div>

    <div class="flex flex-1 gap-4">
        <button
            class="rounded-md text-xl border px-2 py-1 border-green-400 text-green-400 hover:bg-green-400 hover:text-white"
            onclick={countdown}>start</button
        >
        <button
            class="rounded-md text-xl border px-2 py-1 border-red-400 text-red-400 hover:bg-red-400 hover:text-white"
            onclick={stop}>stop</button
        >
        <button
            class="rounded-md text-xl border px-2 py-1 border-yellow-400 text-yellow-400 hover:bg-yellow-400 hover:text-white"
            onclick={reset}>reset</button
        >
    </div>
</div>

{#if showConfig}
    <!-- svelte-ignore a11y_interactive_supports_focus -->
    <!-- svelte-ignore a11y_click_events_have_key_events -->
    <div
        class="fixed inset-0 bg-black/40 flex items-center justify-center z-50"
        onclick={() => (showConfig = false)}
        role="dialog"
        aria-modal="true"
        aria-label="Timer configuration"
    >
        <!-- svelte-ignore a11y_no_static_element_interactions -->
        <div
            class="bg-white rounded-xl p-6 flex flex-col gap-4 w-72 shadow-lg"
            onclick={(e) => e.stopPropagation()}
        >
            <h2 class="text-lg font-bold">Timer config</h2>

            <label class="flex flex-col gap-1 text-sm">
                <span class="text-gray-500">Focus (minutes)</span>
                <input
                    type="number"
                    min="1"
                    max="120"
                    class="border rounded-md px-2 py-1 text-base"
                    bind:value={configFocus}
                />
            </label>

            <label class="flex flex-col gap-1 text-sm">
                <span class="text-gray-500">Short break (minutes)</span>
                <input
                    type="number"
                    min="1"
                    max="60"
                    class="border rounded-md px-2 py-1 text-base"
                    bind:value={configShort}
                />
            </label>

            <label class="flex flex-col gap-1 text-sm">
                <span class="text-gray-500">Long break (minutes)</span>
                <input
                    type="number"
                    min="1"
                    max="60"
                    class="border rounded-md px-2 py-1 text-base"
                    bind:value={configLong}
                />
            </label>

            <div class="flex gap-2 justify-end pt-1">
                <button
                    class="px-3 py-1 rounded-md border text-sm opacity-60 hover:opacity-100"
                    onclick={() => (showConfig = false)}>cancel</button
                >
                <button
                    class="px-3 py-1 rounded-md border border-blue-400 text-blue-400 hover:bg-blue-400 hover:text-white text-sm"
                    onclick={saveConfig}>save</button
                >
            </div>
        </div>
    </div>
{/if}
