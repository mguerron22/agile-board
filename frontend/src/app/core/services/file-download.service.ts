import { Injectable } from '@angular/core';
import { DownloadedFile } from '../models/downloaded-file.model';

/**
 * Dispara la descarga de un archivo en el navegador creando un object URL y un
 * elemento ancla temporal, y liberando el object URL para evitar fugas de memoria.
 */
@Injectable({ providedIn: 'root' })
export class FileDownloadService {
    save(file: DownloadedFile): void {
        const objectUrl = URL.createObjectURL(file.blob);
        const anchor = document.createElement('a');
        anchor.href = objectUrl;
        anchor.download = file.fileName;
        document.body.appendChild(anchor);
        anchor.click();
        document.body.removeChild(anchor);
        URL.revokeObjectURL(objectUrl);
    }
}
