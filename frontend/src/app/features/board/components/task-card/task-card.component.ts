import { Component, EventEmitter, Input, Output } from '@angular/core';
import { BoardTask } from '../../models/task.models';

@Component({
    selector: 'app-task-card',
    templateUrl: './task-card.component.html',
    styleUrls: ['./task-card.component.scss']
})
export class TaskCardComponent {
    @Input({ required: true }) task!: BoardTask;
    @Output() edit = new EventEmitter<BoardTask>();
    @Output() remove = new EventEmitter<BoardTask>();
}
