# Taskflow – Angular task manager

Requires Node.js 24 (the project was built with Node.js 24 and Angular CLI 22).
Open this folder in VS Code and run:

```sh
npm ci
npm start
```

Open the URL printed by Angular CLI (normally http://localhost:4200).
The dashboard and task list are separate routes. Add, edit, complete, filter or delete tasks. The reusable TaskCard component sends events to the page, and the root-provided TaskService shares state across pages. Browser local storage persists tasks. No backend is required.

```sh
npm test
npm run build
```

Files:
- src/app/models/task.ts: interface, union types, utility types, class, type guard, filter function
- src/app/services/task.service.ts: shared injectable service and signals
- src/app/components/task-card.ts: reusable component, inputs and outputs
- src/app/pages: dashboard and tasks
- src/app/app.routes.ts: routing
- src/app/app.config.ts: application providers

References: https://angular.dev/guide/components and https://www.typescriptlang.org/docs/handbook/intro.html
