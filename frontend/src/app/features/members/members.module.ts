import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { TooltipModule } from 'primeng/tooltip';
import { MembersManagerComponent } from './components/members-manager/members-manager.component';

@NgModule({
    declarations: [MembersManagerComponent],
    imports: [CommonModule, ReactiveFormsModule, TableModule, ButtonModule, InputTextModule, TooltipModule],
    exports: [MembersManagerComponent]
})
export class MembersModule {}
