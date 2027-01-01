import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TitleCasePipe } from '@angular/common';
import { TaskCard } from '../components/task-card';
import { Priority, TaskFilter, filterTasks } from '../models/task';
import { TaskService } from '../services/task.service';

@Component({
  selector: 'app-tasks',
  imports: [FormsModule, TaskCard, TitleCasePipe],
  template: `
    <section class="page-heading compact">
      <p class="eyebrow">PLAN & ACT</p><h1>Your tasks</h1>
      <p>Add, edit and complete tasks as you work.</p>
    </section>
    <section class="panel">
      <h2>Add a task</h2>
      <form class="add-form" (ngSubmit)="add()">
        <div><label for="title">Task title</label><input id="title" name="title" [(ngModel)]="title" maxlength="100" required placeholder="What needs doing?"></div>
        <div><label for="priority">Priority</label><select id="priority" name="priority" [(ngModel)]="priority">
          <option>Low</option><option>Medium</option><option>High</option>
        </select></div>
        <button class="primary-btn" type="submit">Add task</button>
      </form>
      <p role="status" class="message">{{message()}}</p>
    </section>
    <section class="task-section">
      <div class="list-heading"><h2>Task list</h2><div class="filters" aria-label="Filter tasks">
        @for (option of filters; track option) {
          <button type="button" [class.active]="filter() === option" [attr.aria-pressed]="filter() === option"
            (click)="filter.set(option)">{{option | titlecase}}</button>
        }
      </div></div>
      @for (task of visible(); track task.id) {
        <app-task-card [task]="task" (toggled)="service.toggle($event)"
          (removed)="remove($event)" (renamed)="rename($event)" />
      } @empty { <div class="empty">No tasks in this view.</div> }
    </section>`
})
export class Tasks {
  readonly service = inject(TaskService);
  readonly filter = signal<TaskFilter>('all');
  readonly filters: TaskFilter[] = ['all', 'open', 'completed'];
  readonly visible = computed(() => filterTasks(this.service.tasks(), this.filter()));
  readonly message = signal('');
  title = '';
  priority: Priority = 'Medium';

  add(): void {
    if (this.service.add({ title: this.title, priority: this.priority })) {
      this.title = '';
      this.filter.set('all');
      this.message.set('Task added.');
    } else this.message.set('Enter a task title.');
  }
  rename(event: {id: string; title: string}): void {
    if (this.service.update(event.id, {title: event.title})) this.message.set('Task updated.');
  }
  remove(id: string): void {
    this.service.remove(id);
    this.message.set('Task deleted.');
  }
}
