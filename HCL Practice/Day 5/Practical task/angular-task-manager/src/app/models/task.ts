export type Priority = 'Low' | 'Medium' | 'High';
export type TaskFilter = 'all' | 'open' | 'completed';

export interface Task {
  id: string;
  title: string;
  priority: Priority;
  completed: boolean;
}

export type NewTask = Pick<Task, 'title' | 'priority'>;
export type TaskUpdate = Partial<Omit<Task, 'id'>>;

export class TaskSummary {
  readonly total: number;
  readonly completed: number;
  readonly open: number;

  constructor(tasks: readonly Task[]) {
    this.total = tasks.length;
    this.completed = tasks.filter(task => task.completed).length;
    this.open = this.total - this.completed;
  }
}

export function isTask(value: unknown): value is Task {
  if (typeof value !== 'object' || value === null) return false;
  const item = value as Record<string, unknown>;
  return typeof item['id'] === 'string' &&
    typeof item['title'] === 'string' &&
    ['Low', 'Medium', 'High'].includes(String(item['priority'])) &&
    typeof item['completed'] === 'boolean';
}

export function filterTasks(tasks: readonly Task[], filter: TaskFilter): Task[] {
  return tasks.filter(task => filter === 'all' ||
    (filter === 'completed' ? task.completed : !task.completed));
}
