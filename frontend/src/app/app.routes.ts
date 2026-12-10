import { Routes } from '@angular/router';

import { Panel } from './pages/panel/panel';

export const routes: Routes = [
  { path: '', component: Panel, title: 'Finanzas personales' },
  { path: '**', redirectTo: '' },
];
