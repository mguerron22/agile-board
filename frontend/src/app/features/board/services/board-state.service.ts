import { Injectable, computed, signal } from '@angular/core';
import { ProjectMember } from '../../members/models/member.models';
import { ProjectSummary } from '../../projects/models/project.models';
import { BoardColumn } from '../models/board.models';
import { BoardColumnView, BoardView } from '../models/board-view.models';
import { BoardTask, TaskFilters } from '../models/task.models';

const EMPTY_FILTERS: TaskFilters = { assigneeUserId: null, priority: null, search: null };

/**
 * Estado del tablero basado en Signals. Provisto a nivel de la página del tablero
 * (una instancia por vista). Centraliza columnas, miembros y filtros, y expone
 * mutaciones inmutables reutilizadas por el drag & drop optimista y por los eventos
 * de SignalR. Las posiciones se reindexan a 0..n-1 tras cada cambio.
 *
 * Regla clave: en las mutaciones el ORDEN DEL ARRAY es la fuente de verdad
 * (se reindexa por índice, sin reordenar por 'position'). Solo se ordena por
 * 'position' en la carga inicial y en los eventos que traen nuevas posiciones.
 */
@Injectable()
export class BoardStateService {
    private readonly _project = signal<ProjectSummary | null>(null);
    private readonly _members = signal<ProjectMember[]>([]);
    private readonly _columns = signal<BoardColumnView[]>([]);
    private readonly _loading = signal(false);
    private readonly _saving = signal(false);
    private readonly _filters = signal<TaskFilters>(EMPTY_FILTERS);

    readonly project = this._project.asReadonly();
    readonly members = this._members.asReadonly();
    readonly columns = this._columns.asReadonly();
    readonly loading = this._loading.asReadonly();
    readonly saving = this._saving.asReadonly();
    readonly filters = this._filters.asReadonly();

    readonly hasActiveFilters = computed(() => {
        const f = this._filters();
        return f.assigneeUserId !== null || f.priority !== null || (f.search ?? '') !== '';
    });

    readonly filteredColumns = computed<BoardColumnView[]>(() => {
        const filters = this._filters();
        const search = (filters.search ?? '').trim().toLowerCase();
        return this._columns().map(column => ({
            ...column,
            tasks: column.tasks.filter(task => {
                if (filters.assigneeUserId && task.assigneeUserId !== filters.assigneeUserId) {
                    return false;
                }
                if (filters.priority && task.priority !== filters.priority) {
                    return false;
                }
                if (search) {
                    const haystack = `${task.title} ${task.description ?? ''}`.toLowerCase();
                    return haystack.includes(search);
                }
                return true;
            })
        }));
    });

    setBoard(board: BoardView): void {
        this._project.set(board.project);
        this._members.set(board.members);
        this._columns.set(this.reindex(this.sortByPosition(board.columns)));
    }

    setLoading(value: boolean): void {
        this._loading.set(value);
    }

    setSaving(value: boolean): void {
        this._saving.set(value);
    }

    setFilters(filters: TaskFilters): void {
        this._filters.set(filters);
    }

    clearFilters(): void {
        this._filters.set(EMPTY_FILTERS);
    }

    snapshot(): BoardColumnView[] {
        return this.cloneColumns();
    }

    restore(snapshot: BoardColumnView[]): void {
        this._columns.set(snapshot);
    }

    /** Mueve una tarea entre/dentro de columnas. El orden del array resultante es la verdad. */
    applyMove(taskId: string, sourceColumnId: string, targetColumnId: string, targetPosition: number): void {
        const columns = this.cloneColumns();
        const source = columns.find(c => c.id === sourceColumnId);
        const target = columns.find(c => c.id === targetColumnId);
        if (!source || !target) {
            return;
        }

        const index = source.tasks.findIndex(t => t.id === taskId);
        if (index === -1) {
            return;
        }

        const [task] = source.tasks.splice(index, 1);
        const moved: BoardTask = { ...task, boardColumnId: targetColumnId };
        const clamped = Math.max(0, Math.min(targetPosition, target.tasks.length));
        target.tasks.splice(clamped, 0, moved);

        this._columns.set(this.reindex(columns));
    }

    /** Inserta o reemplaza una tarea (idempotente). Reutilizado por TaskCreated/TaskUpdated. */
    upsertTask(task: BoardTask): void {
        const columns = this.cloneColumns();
        for (const column of columns) {
            const index = column.tasks.findIndex(t => t.id === task.id);
            if (index >= 0) {
                column.tasks.splice(index, 1);
            }
        }
        const target = columns.find(c => c.id === task.boardColumnId);
        if (target) {
            const clamped = Math.max(0, Math.min(task.position, target.tasks.length));
            target.tasks.splice(clamped, 0, { ...task });
        }
        this._columns.set(this.reindex(columns));
    }

    /** Elimina una tarea por id (idempotente). Reutilizado por TaskDeleted. */
    removeTask(taskId: string): void {
        const columns = this.cloneColumns();
        for (const column of columns) {
            const index = column.tasks.findIndex(t => t.id === taskId);
            if (index >= 0) {
                column.tasks.splice(index, 1);
            }
        }
        this._columns.set(this.reindex(columns));
    }

    /** Actualiza el resumen del proyecto. Reutilizado por ProjectUpdated. */
    updateProject(project: ProjectSummary): void {
        this._project.set(project);
    }

    /** Agrega una columna vacía (idempotente). Reutilizado por ColumnCreated. */
    addColumn(column: BoardColumn): void {
        const columns = this.cloneColumns();
        if (columns.some(c => c.id === column.id)) {
            this.updateColumn(column);
            return;
        }
        columns.push({ id: column.id, name: column.name, position: column.position, tasks: [] });
        this._columns.set(this.reindex(this.sortByPosition(columns)));
    }

    /** Actualiza nombre/posición de una columna. Reutilizado por ColumnUpdated. */
    updateColumn(column: BoardColumn): void {
        const columns = this.cloneColumns().map(c =>
            c.id === column.id ? { ...c, name: column.name, position: column.position } : c
        );
        this._columns.set(this.reindex(this.sortByPosition(columns)));
    }

    /** Elimina una columna por id (idempotente). Reutilizado por ColumnDeleted. */
    removeColumn(columnId: string): void {
        const columns = this.cloneColumns().filter(c => c.id !== columnId);
        this._columns.set(this.reindex(columns));
    }

    /** Reasigna posiciones de columnas según el orden recibido. Reutilizado por ColumnsReordered. */
    reorderColumns(order: BoardColumn[]): void {
        const positionById = new Map(order.map(c => [c.id, c.position]));
        const columns = this.cloneColumns().map(c =>
            positionById.has(c.id) ? { ...c, position: positionById.get(c.id) ?? c.position } : c
        );
        this._columns.set(this.reindex(this.sortByPosition(columns)));
    }

    private cloneColumns(): BoardColumnView[] {
        return this._columns().map(column => ({
            ...column,
            tasks: column.tasks.map(task => ({ ...task }))
        }));
    }

    /** Reasigna posiciones por índice de array, respetando el orden actual. */
    private reindex(columns: BoardColumnView[]): BoardColumnView[] {
        return columns.map((column, columnIndex) => ({
            ...column,
            position: columnIndex,
            tasks: column.tasks.map((task, taskIndex) => ({ ...task, position: taskIndex }))
        }));
    }

    /** Ordena columnas y tareas por su campo 'position' (para carga inicial / eventos). */
    private sortByPosition(columns: BoardColumnView[]): BoardColumnView[] {
        return [...columns]
            .sort((a, b) => a.position - b.position)
            .map(column => ({
                ...column,
                tasks: [...column.tasks].sort((a, b) => a.position - b.position)
            }));
    }
}
