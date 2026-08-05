import { Component, ViewChild, signal } from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { ConfirmationService } from 'primeng/api';
import { TableLazyLoadEvent } from 'primeng/table';
import { AuthService } from '../../../../core/auth/auth.service';
import { ApiErrorService } from '../../../../core/http/api-error.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { AppRoutes } from '../../../../core/constants/app-routes';
import { ProjectStatus } from '../../../../core/models/enums';
import { PROJECT_STATUS_OPTIONS } from '../../../../shared/constants/project-status.presentation';
import { ProjectsApiService } from '../../services/projects-api.service';
import { ProjectSummary } from '../../models/project.models';
import { ProjectFormComponent } from '../../components/project-form/project-form.component';

@Component({
    selector: 'app-projects-list',
    templateUrl: './projects-list.component.html'
})
export class ProjectsListComponent {
    @ViewChild(ProjectFormComponent) projectForm!: ProjectFormComponent;

    readonly items = signal<ProjectSummary[]>([]);
    readonly totalItems = signal(0);
    readonly loading = signal(false);
    readonly first = signal(0);
    readonly rows = signal(10);
    readonly statusOptions = PROJECT_STATUS_OPTIONS;

    readonly filterForm = this.formBuilder.group({
        search: this.formBuilder.nonNullable.control(''),
        status: this.formBuilder.control<ProjectStatus | null>(null)
    });

    constructor(
        private readonly formBuilder: FormBuilder,
        private readonly projectsApi: ProjectsApiService,
        private readonly router: Router,
        private readonly confirmation: ConfirmationService,
        private readonly notification: NotificationService,
        private readonly apiError: ApiErrorService,
        private readonly authService: AuthService
    ) {}

    onLazyLoad(event: TableLazyLoadEvent): void {
        this.first.set(event.first ?? 0);
        this.rows.set(event.rows ?? this.rows());
        this.loadProjects();
    }

    applyFilters(): void {
        this.first.set(0);
        this.loadProjects();
    }

    clearFilters(): void {
        this.filterForm.reset({ search: '', status: null });
        this.applyFilters();
    }

    loadProjects(): void {
        const pageNumber = Math.floor(this.first() / this.rows()) + 1;
        const { search, status } = this.filterForm.getRawValue();

        this.loading.set(true);
        this.projectsApi
            .getProjects({ pageNumber, pageSize: this.rows(), search: search || null, status })
            .subscribe({
                next: response => {
                    this.items.set(response.items);
                    this.totalItems.set(response.totalItems);
                    this.loading.set(false);
                },
                error: (error: unknown) => {
                    this.notification.apiError(this.apiError.normalize(error));
                    this.loading.set(false);
                }
            });
    }

    isOwner(project: ProjectSummary): boolean {
        return this.authService.currentUser?.id === project.ownerUserId;
    }

    openCreate(): void {
        this.projectForm.openCreate();
    }

    openEdit(project: ProjectSummary): void {
        this.projectsApi.getProject(project.id).subscribe({
            next: detail => this.projectForm.openEdit(detail),
            error: (error: unknown) => this.notification.apiError(this.apiError.normalize(error))
        });
    }

    onSaved(): void {
        this.loadProjects();
    }

    confirmDelete(project: ProjectSummary): void {
        this.confirmation.confirm({
            header: 'Eliminar proyecto',
            message: `¿Eliminar el proyecto "${project.name}"? Esta acción no se puede deshacer.`,
            icon: 'pi pi-exclamation-triangle',
            acceptLabel: 'Eliminar',
            rejectLabel: 'Cancelar',
            acceptButtonStyleClass: 'p-button-danger',
            accept: () => this.deleteProject(project)
        });
    }

    openDetail(project: ProjectSummary): void {
        void this.router.navigateByUrl(AppRoutes.projectDetail(project.id));
    }

    openBoard(project: ProjectSummary): void {
        void this.router.navigateByUrl(AppRoutes.board(project.id));
    }

    private deleteProject(project: ProjectSummary): void {
        this.projectsApi.deleteProject(project.id).subscribe({
            next: () => {
                this.notification.success('Proyecto eliminado.');
                this.loadProjects();
            },
            error: (error: unknown) => this.notification.apiError(this.apiError.normalize(error))
        });
    }
}
