import { Routes } from '@angular/router';
import { SidenavComponent } from './shared/components/sidenav/sidenav.component';

export const routes: Routes = [
    {
        path: '',
        component: SidenavComponent,
        children: [
            {
                path: 'hermanos',
                loadChildren: () =>
                    import('./features/hermano/hermano.routes')
                        .then(m => m.HERMANOS_ROUTES)
            },
            {
                path: 'recibos',
                loadChildren: () =>
                    import('./features/recibo/recibo.routes')
                        .then(m => m.RECIBOS_ROUTES)
            },
            { path: '', redirectTo: 'hermanos', pathMatch: 'full' }
        ]
    }
];