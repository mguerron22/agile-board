import { ProjectSummary } from '../../projects/models/project.models';
import { ProjectMember } from '../../members/models/member.models';
import { BoardTask } from './task.models';

export interface BoardColumnView {
    id: string;
    name: string;
    position: number;
    tasks: BoardTask[];
}

export interface BoardView {
    project: ProjectSummary;
    members: ProjectMember[];
    columns: BoardColumnView[];
}
