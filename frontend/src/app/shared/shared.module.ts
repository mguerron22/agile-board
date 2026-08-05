import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TagModule } from 'primeng/tag';
import { StatusTagComponent } from './components/status-tag/status-tag.component';
import { PriorityTagComponent } from './components/priority-tag/priority-tag.component';

@NgModule({
    declarations: [StatusTagComponent, PriorityTagComponent],
    imports: [CommonModule, TagModule],
    exports: [StatusTagComponent, PriorityTagComponent]
})
export class SharedModule {}
