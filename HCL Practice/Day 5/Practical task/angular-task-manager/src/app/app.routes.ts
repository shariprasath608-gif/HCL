import { Routes } from '@angular/router';
import { Dashboard } from './pages/dashboard';
import { Tasks } from './pages/tasks';

export const routes: Routes = [
  {path: '', component: Dashboard},
  {path: 'tasks', component: Tasks},
  {path: '**', redirectTo: ''}
];
