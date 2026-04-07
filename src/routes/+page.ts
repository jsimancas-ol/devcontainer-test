import type { PageLoad } from "./$types";
import type { Task } from "$lib/types/task";
import { env } from "$env/dynamic/public";

const defaultApiBaseUrl = "http://localhost:5000";

export const load: PageLoad = async ({ fetch }) => {
    const apiBaseUrl = env.PUBLIC_API_BASE_URL || defaultApiBaseUrl;

    try {
        const response = await fetch(`${apiBaseUrl}/api/tasks`);

        if (!response.ok) {
            return { tasks: [] as Task[], apiBaseUrl };
        }

        const tasks = (await response.json()) as Task[];
        return { tasks, apiBaseUrl };
    } catch {
        return { tasks: [] as Task[], apiBaseUrl };
    }
};
