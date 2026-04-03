import { Routes } from '@angular/router';
import { RecibosListPage } from './pages/recibo-list/recibo-list.page';
import { RecibosFormPage } from './pages/recibo-form/recibo-form.page';

export const RECIBOS_ROUTES: Routes = [
    { path: '', component: RecibosListPage },
    { path: 'new', component: RecibosFormPage },
    { path: ':id', component: RecibosFormPage }
];