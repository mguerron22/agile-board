import { BoardStateService } from './board-state.service';
import { BoardView } from '../models/board-view.models';
import { BoardTask } from '../models/task.models';
import { ProjectStatus, TaskPriority } from '../../../core/models/enums';

function makeTask(id: string, columnId: string, position: number): BoardTask {
    return {
        id,
        title: id,
        description: null,
        priority: TaskPriority.Medium,
        assigneeUserId: null,
        assigneeName: null,
        boardColumnId: columnId,
        position,
        createdAt: '2024-01-01T00:00:00Z',
        updatedAt: '2024-01-01T00:00:00Z'
    };
}

function makeBoard(): BoardView {
    return {
        project: {
            id: 'p',
            name: 'Proyecto',
            description: null,
            status: ProjectStatus.Active,
            startDate: '2024-01-01',
            expectedEndDate: null,
            ownerUserId: 'o'
        },
        members: [],
        columns: [
            { id: 'c1', name: 'To Do', position: 0, tasks: [makeTask('t1', 'c1', 0), makeTask('t2', 'c1', 1), makeTask('t3', 'c1', 2)] },
            { id: 'c2', name: 'Doing', position: 1, tasks: [makeTask('t4', 'c2', 0)] }
        ]
    };
}

describe('BoardStateService', () => {
    let state: BoardStateService;

    beforeEach(() => {
        state = new BoardStateService();
        state.setBoard(makeBoard());
    });

    function column(id: string) {
        return state.columns().find(c => c.id === id)!;
    }

    it('reordena una tarea hacia adelante en la misma columna', () => {
        state.applyMove('t1', 'c1', 'c1', 2);
        expect(column('c1').tasks.map(t => t.id)).toEqual(['t2', 't3', 't1']);
        expect(column('c1').tasks.map(t => t.position)).toEqual([0, 1, 2]);
    });

    it('reordena una tarea hacia atrás en la misma columna', () => {
        state.applyMove('t3', 'c1', 'c1', 0);
        expect(column('c1').tasks.map(t => t.id)).toEqual(['t3', 't1', 't2']);
    });

    it('mueve una tarea a otra columna y normaliza ambas', () => {
        state.applyMove('t1', 'c1', 'c2', 0);
        expect(column('c1').tasks.map(t => t.id)).toEqual(['t2', 't3']);
        expect(column('c2').tasks.map(t => t.id)).toEqual(['t1', 't4']);
        expect(column('c2').tasks.find(t => t.id === 't1')!.boardColumnId).toBe('c2');
        expect(column('c1').tasks.map(t => t.position)).toEqual([0, 1]);
    });

    it('revierte al estado previo con snapshot/restore ante un fallo', () => {
        const snapshot = state.snapshot();
        state.applyMove('t1', 'c1', 'c2', 0);
        expect(column('c1').tasks.length).toBe(2);

        state.restore(snapshot);
        expect(column('c1').tasks.map(t => t.id)).toEqual(['t1', 't2', 't3']);
        expect(column('c2').tasks.map(t => t.id)).toEqual(['t4']);
    });

    it('upsertTask es idempotente: un evento repetido no duplica la tarea', () => {
        const moved = makeTask('t4', 'c1', 1);
        state.upsertTask(moved);
        state.upsertTask({ ...moved });

        const occurrences = state.columns().flatMap(c => c.tasks).filter(t => t.id === 't4');
        expect(occurrences.length).toBe(1);
        expect(column('c2').tasks.find(t => t.id === 't4')).toBeUndefined();
    });

    it('removeTask elimina la tarea y normaliza posiciones', () => {
        state.removeTask('t2');
        expect(column('c1').tasks.map(t => t.id)).toEqual(['t1', 't3']);
        expect(column('c1').tasks.map(t => t.position)).toEqual([0, 1]);
    });
});
