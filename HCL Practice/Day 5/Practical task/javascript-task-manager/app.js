import { createTask, updateTask, toggleTask, removeTask, filterTasks, countTasks, isTask } from './task-store.js';

const storageKey = 'day5-js-tasks';
const form = document.querySelector('#task-form');
const list = document.querySelector('#tasks');
const message = document.querySelector('#message');
let filter = 'all';
let tasks = [];
try {
  const saved = JSON.parse(localStorage.getItem(storageKey) || '[]');
  if (Array.isArray(saved)) tasks = saved.filter(isTask);
} catch { tasks = []; }

function persist() {
  try { localStorage.setItem(storageKey, JSON.stringify(tasks)); }
  catch { message.textContent = 'Changes are available for this session only.'; }
}
function element(tag, cls, text) {
  const node = document.createElement(tag);
  if (cls) node.className = cls;
  if (text !== undefined) node.textContent = text;
  return node;
}
function button(text, handler, className = 'small-btn') {
  const btn = element('button', className, text);
  btn.type = 'button';
  btn.addEventListener('click', handler);
  return btn;
}
function change(next, status) {
  tasks = next;
  message.textContent = status;
  persist();
  render();
}
function render() {
  const stats = countTasks(tasks);
  for (const key of Object.keys(stats)) document.querySelector('#' + key).textContent = stats[key];
  document.querySelectorAll('[data-filter]').forEach(btn => {
    const active = btn.dataset.filter === filter;
    btn.classList.toggle('active', active);
    btn.setAttribute('aria-pressed', String(active));
  });
  list.replaceChildren();
  const visible = filterTasks(tasks, filter);
  if (!visible.length) list.append(element('div', 'empty', 'No tasks in this view.'));
  for (const task of visible) {
    const card = element('article', 'task-card' + (task.completed ? ' completed' : ''));
    const checkbox = element('input');
    checkbox.type = 'checkbox';
    checkbox.checked = task.completed;
    checkbox.setAttribute('aria-label', 'Complete ' + task.title);
    checkbox.addEventListener('change', () => change(toggleTask(tasks, task.id), 'Task status updated.'));
    const description = element('div', 'task-description');
    description.append(element('h3', '', task.title), element('span', 'priority' + (task.priority === 'High' ? ' high' : ''), task.priority + ' priority'));
    const edit = button('Edit', () => {
      const editForm = element('form', 'edit-form');
      const input = element('input');
      input.value = task.title;
      input.required = true;
      input.maxLength = 100;
      input.setAttribute('aria-label', 'Task title');
      const save = element('button', 'small-btn', 'Save');
      save.type = 'submit';
      editForm.append(input, save, button('Cancel', render));
      editForm.addEventListener('submit', event => {
        event.preventDefault();
        if (!input.value.trim()) { message.textContent = 'Enter a task title.'; return; }
        change(updateTask(tasks, task.id, input.value), 'Task updated.');
      });
      description.replaceChildren(editForm);
      edit.disabled = true;
      input.focus();
    });
    card.append(checkbox, description, edit, button('Delete', () => change(removeTask(tasks, task.id), 'Task deleted.'), 'small-btn danger'));
    list.append(card);
  }
}
form.addEventListener('submit', event => {
  event.preventDefault();
  const data = new FormData(form);
  const task = createTask(String(data.get('title')), String(data.get('priority')));
  if (!task) { message.textContent = 'Enter a task title.'; return; }
  filter = 'all';
  change([...tasks, task], 'Task added.');
  form.reset();
});
document.querySelectorAll('[data-filter]').forEach(btn => btn.addEventListener('click', () => {
  filter = btn.dataset.filter;
  render();
}));
render();
