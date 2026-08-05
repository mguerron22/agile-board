import { Component, Input, OnInit, signal } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { ConfirmationService } from 'primeng/api';
import { ApiErrorService } from '../../../../core/http/api-error.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { ProjectRole } from '../../../../core/models/enums';
import { PROJECT_ROLE_LABELS } from '../../../../shared/constants/project-role.presentation';
import { MembersApiService } from '../../services/members-api.service';
import { ProjectMember } from '../../models/member.models';

@Component({
    selector: 'app-members-manager',
    templateUrl: './members-manager.component.html'
})
export class MembersManagerComponent implements OnInit {
    @Input({ required: true }) projectId!: string;
    @Input() isOwner = false;

    readonly members = signal<ProjectMember[]>([]);
    readonly loading = signal(false);
    readonly saving = signal(false);

    readonly addForm = this.formBuilder.group({
        email: this.formBuilder.nonNullable.control('', [Validators.required, Validators.email])
    });

    constructor(
        private readonly formBuilder: FormBuilder,
        private readonly membersApi: MembersApiService,
        private readonly confirmation: ConfirmationService,
        private readonly notification: NotificationService,
        private readonly apiError: ApiErrorService
    ) {}

    ngOnInit(): void {
        this.load();
    }

    load(): void {
        this.loading.set(true);
        this.membersApi.getMembers(this.projectId).subscribe({
            next: members => {
                this.members.set(members);
                this.loading.set(false);
            },
            error: (error: unknown) => {
                this.notification.apiError(this.apiError.normalize(error));
                this.loading.set(false);
            }
        });
    }

    roleLabel(role: ProjectRole): string {
        return PROJECT_ROLE_LABELS[role];
    }

    isOwnerRole(member: ProjectMember): boolean {
        return member.role === ProjectRole.Owner;
    }

    addMember(): void {
        if (this.addForm.invalid || this.saving()) {
            this.addForm.markAllAsTouched();
            return;
        }

        this.saving.set(true);
        this.membersApi.addMember(this.projectId, { email: this.addForm.getRawValue().email }).subscribe({
            next: () => {
                this.saving.set(false);
                this.addForm.reset({ email: '' });
                this.notification.success('Miembro agregado.');
                this.load();
            },
            error: (error: unknown) => {
                this.notification.apiError(this.apiError.normalize(error));
                this.saving.set(false);
            }
        });
    }

    confirmRemove(member: ProjectMember): void {
        this.confirmation.confirm({
            header: 'Quitar miembro',
            message: `¿Quitar a "${member.name}" del proyecto?`,
            icon: 'pi pi-exclamation-triangle',
            acceptLabel: 'Quitar',
            rejectLabel: 'Cancelar',
            acceptButtonStyleClass: 'p-button-danger',
            accept: () => this.removeMember(member)
        });
    }

    private removeMember(member: ProjectMember): void {
        this.membersApi.removeMember(this.projectId, member.userId).subscribe({
            next: () => {
                this.notification.success('Miembro eliminado.');
                this.load();
            },
            error: (error: unknown) => this.notification.apiError(this.apiError.normalize(error))
        });
    }
}
