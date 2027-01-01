import { test } from 'node:test';
import assert from 'node:assert/strict';
import { createTask, updateTask, toggleTask, removeTask, filterTasks, countTasks, isTask } from './task-store.js';
test('valid task and trimmed title', () => {
  assert.deepEqual(createTask(' Read ', 'High','1'), {id:'1', title:'Read',priority:'High',completed:false});
});
test('rejects blank and invalid priority', () => {
  assert.equal(createTask('  ','Low','1'), null);
  assert.equal(createTask('Read','Other','1'), null);
});
test('rename and toggle without mutation', () => {
  const source=[createTask('Read','Low','1')];
  const tasks=toggleTask(updateTask(source,'1','Study'),'1');
  assert.equal(tasks[0].title,'Study'); assert.equal(tasks[0].completed,true);
  assert.equal(source[0].title,'Read');
});
test('filter, count and remove', () => {
  const tasks=toggleTask([createTask('Read','Low','1'),createTask('Code','High','2')],'1');
  assert.equal(filterTasks(tasks,'open').length,1);
  assert.deepEqual(countTasks(tasks),{total:2,completed:1,open:1});
  assert.equal(removeTask(tasks,'1').length,1); assert.equal(isTask(null),null);
});
