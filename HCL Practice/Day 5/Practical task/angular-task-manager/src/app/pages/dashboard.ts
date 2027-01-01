import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TaskService } from '../services/task.service';

@Component({
  selector: 'app-dashboard',
  imports: [RouterLink],
  template: `
    <section class="page-heading">
      <p class="eyebrow">YOUR WORKSPACE</p><h1>Make today count.</h1>
      <p>Keep track of what matters, one task at a time.</p>
      <a routerLink="/tasks" class="primary-btn">Manage tasks <span aria-hidden="true">→</span></a>
    </section>
    <section class="stats" aria-label="Task overview">
      <article class="stat"><span>Total tasks</span><strong>{{service.summary().total}}</strong></article>
      <article class="stat"><span>In progress</span><strong>{{service.summary().open}}</strong></article>
      <article class="stat"><span>Completed</span><strong>{{service.summary().completed}}</strong></article>
    </section>
    <section class="panel">
      <h2>Your progress</h2>
      <p>{{service.summary().completed}} of {{service.summary().total}} tasks completed.</p>
      <progress [value]="service.summary().completed" [max]="service.summary().total || 1"></progress>
      @if (!service.summary().total) { <p>Start by creating your first task.</p> }
    </section>`
})
export class Dashboard {
  readonly service = inject(TaskService);
}
