import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ProjectsListComponent } from './pages/projects-list/projects-list.component';
import { ProjectDetailComponent } from './pages/project-detail/project-detail.component';

const routes: Routes = [
    { path: '', component: ProjectsListComponent },
    {
        path: ':projectId/board',
        loadChildren: () => import('../board/board.module').then(m => m.BoardModule)
    },
    { path: ':projectId', component: ProjectDetailComponent }
];

@NgModule({
    imports: [RouterModule.forChild(routes)],
    exports: [RouterModule]
})
export class ProjectsRoutingModule {}
