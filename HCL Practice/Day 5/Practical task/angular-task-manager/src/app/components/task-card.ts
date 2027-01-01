import { Component, input, output, signal } from '@angular/core';
import { Task } from '../models/task';

@Component({
  selector: 'app-task-card',
  template: `
    <article class="task-card" [class.completed]="task().completed">
      <label class="check"><input type="checkbox" [checked]="task().completed"
        (change)="toggled.emit(task().id)" [attr.aria-label]="'Complete ' + task().title"></label>
      <div class="task-description">
        @if (editing()) {
          <form class="edit-form" (submit)="save($event)">
            <label class="sr-only" [for]="'edit-' + task().id">Task title</label>
            <input [id]="'edit-' + task().id" name="draft" [value]="draft" (input)="draft = $any($event.target).value" required maxlength="100">
            <button type="submit" class="small-btn">Save</button>
            <button type="button" class="small-btn" (click)="editing.set(false)">Cancel</button>
          </form>
        } @else {
          <h3>{{task().title}}</h3>
          <span class="priority" [class.high]="task().priority === 'High'">{{task().priority}} priority</span>
        }
      </div>
      @if (!editing()) {
        <button class="small-btn" type="button" (click)="startEdit()">Edit</button>
        <button class="small-btn danger" type="button" (click)="removed.emit(task().id)">Delete</button>
      }
    </article>`
})
export class TaskCard {
  task = input.required<Task>();
  toggled = output<string>();
  removed = output<string>();
  renamed = output<{ id: string; title: string }>();
  editing = signal(false);
  draft = '';

  startEdit(): void {
    this.draft = this.task().title;
    this.editing.set(true);
  }
  save(event: Event): void {
    event.preventDefault();
    const title = this.draft.trim();
    if (!title || title.length > 100) return;
    this.renamed.emit({ id: this.task().id, title });
    this.editing.set(false);
  }
}
