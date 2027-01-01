import { Injectable, computed, signal } from '@angular/core';
import { NewTask, Task, TaskSummary, TaskUpdate, isTask } from '../models/task';

const storageKey = 'day5-angular-tasks';

@Injectable({ providedIn: 'root' })
export class TaskService {
  private readonly state = signal<Task[]>(this.load());
  readonly tasks = this.state.asReadonly();
  readonly summary = computed(() => new TaskSummary(this.tasks()));

  add(input: NewTask): boolean {
    const title = input.title.trim();
    if (!title || title.length > 100) return false;
    this.save([...this.tasks(), {
      id: crypto.randomUUID(), title, priority: input.priority, completed: false
    }]);
    return true;
  }

  update(id: string, patch: TaskUpdate): boolean {
    const current = this.tasks().find(task => task.id === id);
    if (!current) return false;
    const title = patch.title === undefined ? current.title : patch.title.trim();
    if (!title || title.length > 100) return false;
    this.save(this.tasks().map(task => task.id === id ? { ...task, ...patch, title } : task));
    return true;
  }

  toggle(id: string): void {
    const task = this.tasks().find(item => item.id === id);
    if (task) this.update(id, { completed: !task.completed });
  }

  remove(id: string): void {
    this.save(this.tasks().filter(task => task.id !== id));
  }

  private load(): Task[] {
    try {
      const data: unknown = JSON.parse(localStorage.getItem(storageKey) ?? '[]');
      return Array.isArray(data) ? data.filter(isTask) : [];
    } catch { return []; }
  }

  private save(tasks: Task[]): void {
    this.state.set(tasks);
    try { localStorage.setItem(storageKey, JSON.stringify(tasks)); }
    catch { /* Continue with in-memory state if storage is unavailable. */ }
  }
}
