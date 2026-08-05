import { RouterModule, Routes } from '@angular/router';
import { NgModule } from '@angular/core';
import { NotFoundComponent } from './shared/components/not-found/not-found.component';
import { AppLayoutComponent } from './layout/app.layout.component';
import { authGuard } from './core/auth/auth.guard';

const routes: Routes = [
    {
        path: 'login',
        loadChildren: () => import('./features/auth/auth.module').then(m => m.AuthModule)
    },
    {
        path: '',
        component: AppLayoutComponent,
        canActivate: [authGuard],
        children: [
            { path: '', pathMatch: 'full', redirectTo: 'projects' },
            {
                path: 'projects',
                loadChildren: () => import('./features/projects/projects.module').then(m => m.ProjectsModule)
            }
        ]
    },
    { path: 'notfound', component: NotFoundComponent },
    { path: '**', redirectTo: 'notfound' }
];

@NgModule({
    imports: [
        RouterModule.forRoot(routes, {
            scrollPositionRestoration: 'enabled',
            anchorScrolling: 'enabled',
            onSameUrlNavigation: 'reload'
        })
    ],
    exports: [RouterModule]
})
export class AppRoutingModule {}
