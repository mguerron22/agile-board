import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CdkDragDrop } from '@angular/cdk/drag-drop';
import { BoardColumnView } from '../../models/board-view.models';
import { BoardTask } from '../../models/task.models';

@Component({
    selector: 'app-board-column',
    templateUrl: './board-column.component.html',
    styleUrls: ['./board-column.component.scss']
})
export class BoardColumnComponent {
    @Input({ required: true }) column!: BoardColumnView;
    @Input() dragDisabled = false;

    @Output() addTask = new EventEmitter<string>();
    @Output() editTask = new EventEmitter<BoardTask>();
    @Output() removeTask = new EventEmitter<BoardTask>();
    @Output() taskDropped = new EventEmitter<CdkDragDrop<BoardTask[]>>();
}
