import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { DragDropModule } from '@angular/cdk/drag-drop';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { DialogModule } from 'primeng/dialog';
import { TooltipModule } from 'primeng/tooltip';
import { ProgressSpinnerModule } from 'primeng/progressspinner';
import { ColumnsManagerComponent } from './components/columns-manager/columns-manager.component';
import { ColumnFormComponent } from './components/column-form/column-form.component';

@NgModule({
    declarations: [ColumnsManagerComponent, ColumnFormComponent],
    imports: [
        CommonModule,
        ReactiveFormsModule,
        DragDropModule,
        ButtonModule,
        InputTextModule,
        DialogModule,
        TooltipModule,
        ProgressSpinnerModule
    ],
    exports: [ColumnsManagerComponent]
})
export class ColumnsModule {}
