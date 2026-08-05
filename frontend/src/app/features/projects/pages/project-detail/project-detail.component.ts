import { Component, OnInit, ViewChild, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { ConfirmationService } from 'primeng/api';
import { AuthService } from '../../../../core/auth/auth.service';
import { ApiErrorService } from '../../../../core/http/api-error.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { AppRoutes } from '../../../../core/constants/app-routes';
import { ProjectsApiService } from '../../services/projects-api.service';
import { ProjectDetail } from '../../models/project.models';
import { ProjectFormComponent } from '../../components/project-form/project-form.component';

@Component({
    selector: 'app-project-detail',
    templateUrl: './project-detail.component.html'
})
export class ProjectDetailComponent implements OnInit {
    @ViewChild(ProjectFormComponent) projectForm!: ProjectFormComponent;

    readonly project = signal<ProjectDetail | null>(null);
    readonly loading = signal(false);

    private projectId = '';

    constructor(
        private readonly route: ActivatedRoute,
        private readonly router: Router,
        private readonly projectsApi: ProjectsApiService,
        private readonly confirmation: ConfirmationService,
        private readonly notification: NotificationService,
        private readonly apiError: ApiErrorService,
        private readonly authService: AuthService
    ) {}

    ngOnInit(): void {
        this.projectId = this.route.snapshot.paramMap.get('projectId') ?? '';
        this.load();
    }

    get isOwner(): boolean {
        const current = this.project();
        return current !== null && this.authService.currentUser?.id === current.ownerUserId;
    }

    load(): void {
        this.loading.set(true);
        this.projectsApi.getProject(this.projectId).subscribe({
            next: detail => {
                this.project.set(detail);
                this.loading.set(false);
            },
            error: (error: unknown) => {
                this.loading.set(false);
                this.notification.apiError(this.apiError.normalize(error));
                void this.router.navigateByUrl(AppRoutes.projects);
            }
        });
    }

    edit(): void {
        const current = this.project();
        if (current) {
            this.projectForm.openEdit(current);
        }
    }

    onSaved(updated: ProjectDetail): void {
        this.project.set(updated);
    }

    confirmDelete(): void {
        const current = this.project();
        if (!current) {
            return;
        }
        this.confirmation.confirm({
            header: 'Eliminar proyecto',
            message: `¿Eliminar el proyecto "${current.name}"? Esta acción no se puede deshacer.`,
            icon: 'pi pi-exclamation-triangle',
            acceptLabel: 'Eliminar',
            rejectLabel: 'Cancelar',
            acceptButtonStyleClass: 'p-button-danger',
            accept: () => this.deleteProject(current.id)
        });
    }

    openBoard(): void {
        void this.router.navigateByUrl(AppRoutes.board(this.projectId));
    }

    back(): void {
        void this.router.navigateByUrl(AppRoutes.projects);
    }

    private deleteProject(projectId: string): void {
        this.projectsApi.deleteProject(projectId).subscribe({
            next: () => {
                this.notification.success('Proyecto eliminado.');
                void this.router.navigateByUrl(AppRoutes.projects);
            },
            error: (error: unknown) => this.notification.apiError(this.apiError.normalize(error))
        });
    }
}
