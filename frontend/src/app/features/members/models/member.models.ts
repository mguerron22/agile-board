import { ProjectRole } from '../../../core/models/enums';

// Miembro de un proyecto tal como lo devuelve el backend.
export interface ProjectMember {
    userId: string;
    name: string;
    email: string;
    role: ProjectRole;
    joinedAt: string;
}

// El backend admite agregar por correo o por identificador; usamos el correo.
export interface AddProjectMemberRequest {
    email?: string;
    userId?: string;
}
