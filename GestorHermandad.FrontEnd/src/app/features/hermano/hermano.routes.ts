import { Routes } from '@angular/router';
import { HermanosListPage } from './pages/hermano-list/hermano-list.page';
import { HermanosFormPage } from './pages/hermano-form/hermano-form.page';

export const HERMANOS_ROUTES: Routes = [
    { path: '', component: HermanosListPage },
    { path: 'new', component: HermanosFormPage },
    { path: ':id', component: HermanosFormPage }
];