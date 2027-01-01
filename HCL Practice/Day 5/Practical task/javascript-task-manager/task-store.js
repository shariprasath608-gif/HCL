export function createTask(title, priority, id = globalThis.crypto.randomUUID()) {
  const trimmed = title.trim();
  if (!trimmed || trimmed.length > 100 || !['Low', 'Medium', 'High'].includes(priority)) return null;
  return { id, title: trimmed, priority, completed: false };
}
export function updateTask(tasks, id, title) {
  const trimmed = title.trim();
  if (!trimmed || trimmed.length > 100) return tasks;
  return tasks.map(task => task.id === id ? { ...task, title: trimmed } : task);
}
export function toggleTask(tasks, id) {
  return tasks.map(task => task.id === id ? { ...task, completed: !task.completed } : task);
}
export function removeTask(tasks, id) {
  return tasks.filter(task => task.id !== id);
}
export function filterTasks(tasks, filter) {
  return tasks.filter(task => filter === 'all' || (filter === 'completed' ? task.completed : !task.completed));
}
export function countTasks(tasks) {
  const completed = tasks.filter(task => task.completed).length;
  return { total: tasks.length, completed, open: tasks.length - completed };
}
export function isTask(task) {
  return task && typeof task.id === 'string' && typeof task.title === 'string' &&
    ['Low','Medium','High'].includes(task.priority) && typeof task.completed === 'boolean';
}
