import { createServer } from 'node:http';
import { readFile } from 'node:fs/promises';
const files = { '/': ['index.html','text/html'], '/index.html': ['index.html','text/html'],
  '/styles.css': ['styles.css','text/css'], '/app.js': ['app.js','text/javascript'],
  '/task-store.js': ['task-store.js','text/javascript'] };
createServer(async (req, res) => {
  const [file, type] = files[new URL(req.url, 'http://localhost').pathname] || [];
  if (!file) { res.writeHead(404); return res.end('Not found'); }
  try { res.writeHead(200, {'Content-Type': type + '; charset=utf-8'}); res.end(await readFile(new URL(file, import.meta.url))); }
  catch { res.end('File unavailable'); }
}).listen(5173, '127.0.0.1', () => console.log('Open http://localhost:5173'));
