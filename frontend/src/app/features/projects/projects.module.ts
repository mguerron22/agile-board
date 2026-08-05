import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { InputTextareaModule } from 'primeng/inputtextarea';
import { DropdownModule } from 'primeng/dropdown';
import { DialogModule } from 'primeng/dialog';
import { CalendarModule } from 'primeng/calendar';
import { TooltipModule } from 'primeng/tooltip';
import { ProgressSpinnerModule } from 'primeng/progressspinner';
import { RippleModule } from 'primeng/ripple';
import { SharedModule } from '../../shared/shared.module';
import { MembersModule } from '../members/members.module';
import { ColumnsModule } from '../board/columns.module';
import { ProjectsRoutingModule } from './projects-routing.module';
import { ProjectsListComponent } from './pages/projects-list/projects-list.component';
import { ProjectDetailComponent } from './pages/project-detail/project-detail.component';
import { ProjectFormComponent } from './components/project-form/project-form.component';

@NgModule({
    declarations: [ProjectsListComponent, ProjectDetailComponent, ProjectFormComponent],
    imports: [
        CommonModule,
        ReactiveFormsModule,
        ProjectsRoutingModule,
        SharedModule,
        MembersModule,
        ColumnsModule,
        TableModule,
        ButtonModule,
        InputTextModule,
        InputTextareaModule,
        DropdownModule,
        DialogModule,
        CalendarModule,
        TooltipModule,
        ProgressSpinnerModule,
        RippleModule
    ]
})
export class ProjectsModule {}
