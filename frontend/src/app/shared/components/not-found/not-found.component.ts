import { Component } from '@angular/core';

@Component({
    selector: 'app-not-found',
    template: `
        <div class="flex align-items-center justify-content-center min-h-screen">
            <div class="surface-card p-6 border-round shadow-2 text-center" style="max-width: 480px">
                <div class="text-6xl font-bold text-primary mb-3">404</div>
                <h1 class="text-2xl font-medium mb-2">Página no encontrada</h1>
                <p class="text-color-secondary mb-4">La ruta solicitada no existe o fue movida.</p>
                <a routerLink="/projects" class="p-button p-button-outlined no-underline">
                    <span class="pi pi-home mr-2"></span> Ir a proyectos
                </a>
            </div>
        </div>
    `
})
export class NotFoundComponent {}
