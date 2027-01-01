import { test } from 'node:test';
import assert from 'node:assert/strict';
import { TaskSummary, filterTasks, isTask } from '../src/app/models/task.ts';
import type { Task } from '../src/app/models/task.ts';

const tasks: Task[] = [
  {id:'1',title:'Learn TypeScript',priority:'High',completed:false},
  {id:'2',title:'Build component',priority:'Medium',completed:true}
];
test('task model validator accepts correct model', () => assert.equal(isTask(tasks[0]),true));
test('task model validator rejects invalid types', () => {
  assert.equal(isTask(null),false);
  assert.equal(isTask({...tasks[0],priority:'Unknown'}),false);
  assert.equal(isTask({...tasks[0],completed:'yes'}),false);
});
test('class summarizes shared task state', () => {
  const summary = new TaskSummary(tasks);
  assert.equal(summary.total,2); assert.equal(summary.open,1); assert.equal(summary.completed,1);
});
test('filter works for all completion states', () => {
  assert.deepEqual(filterTasks(tasks,'all'),tasks);
  assert.deepEqual(filterTasks(tasks,'open'),[tasks[0]]);
  assert.deepEqual(filterTasks(tasks,'completed'),[tasks[1]]);
});
