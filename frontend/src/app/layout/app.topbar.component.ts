import { Component, ElementRef, ViewChild } from '@angular/core';
import { LayoutService } from "./service/app.layout.service";
import { AuthService } from '../core/auth/auth.service';
import { BoardRealtimeService } from '../features/board/services/board-realtime.service';

@Component({
    selector: 'app-topbar',
    templateUrl: './app.topbar.component.html'
})
export class AppTopBarComponent {

    @ViewChild('menubutton') menuButton!: ElementRef;

    @ViewChild('topbarmenubutton') topbarMenuButton!: ElementRef;

    @ViewChild('topbarmenu') menu!: ElementRef;

    constructor(
        public layoutService: LayoutService,
        public authService: AuthService,
        private readonly realtime: BoardRealtimeService
    ) { }

    logout(): void {
        // Cierra la conexión SignalR antes de limpiar la sesión para no dejar
        // conexiones huérfanas autenticadas.
        void this.realtime.disconnect();
        this.authService.logout();
    }
}
