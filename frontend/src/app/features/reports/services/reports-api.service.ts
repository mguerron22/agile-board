import { HttpClient, HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { ApiEndpoints } from '../../../core/constants/api-endpoints';
import { DownloadedFile } from '../../../core/models/downloaded-file.model';
import { buildHttpParams } from '../../../core/utils/http-params.util';
import { TaskFilters } from '../../board/models/task.models';

/**
 * Descarga de reportes. Solicita el contenido como Blob y usa el nombre del
 * encabezado Content-Disposition cuando está disponible; si no (p. ej. en
 * desarrollo cross-origin donde el navegador no expone ese encabezado a menos que
 * el backend lo publique), genera un nombre coherente con projectId y fecha.
 */
@Injectable({ providedIn: 'root' })
export class ReportsApiService {
    constructor(private readonly http: HttpClient) {}

    downloadPdf(projectId: string, filters: TaskFilters): Observable<DownloadedFile> {
        return this.download(
            ApiEndpoints.projects.reportPdf(projectId),
            filters,
            `proyecto-${projectId}-${this.todayStamp()}.pdf`
        );
    }

    downloadExcel(projectId: string, filters: TaskFilters): Observable<DownloadedFile> {
        return this.download(
            ApiEndpoints.projects.reportExcel(projectId),
            filters,
            `proyecto-${projectId}-${this.todayStamp()}.xlsx`
        );
    }

    private download(url: string, filters: TaskFilters, fallbackName: string): Observable<DownloadedFile> {
        const params = buildHttpParams({
            assigneeUserId: filters.assigneeUserId,
            priority: filters.priority,
            search: filters.search
        });

        return this.http
            .get(url, { params, observe: 'response', responseType: 'blob' })
            .pipe(map(response => this.toDownloadedFile(response, fallbackName)));
    }

    private toDownloadedFile(response: HttpResponse<Blob>, fallbackName: string): DownloadedFile {
        const blob = response.body ?? new Blob();
        const contentType = response.headers.get('Content-Type') ?? blob.type ?? 'application/octet-stream';
        const fileName = this.parseFileName(response.headers.get('Content-Disposition')) ?? fallbackName;
        return { blob, fileName, contentType };
    }

    private parseFileName(disposition: string | null): string | null {
        if (!disposition) {
            return null;
        }
        const utf8Match = /filename\*=UTF-8''([^;]+)/i.exec(disposition);
        if (utf8Match) {
            return decodeURIComponent(utf8Match[1]);
        }
        const asciiMatch = /filename="?([^";]+)"?/i.exec(disposition);
        return asciiMatch ? asciiMatch[1] : null;
    }

    private todayStamp(): string {
        const now = new Date();
        const year = now.getFullYear();
        const month = String(now.getMonth() + 1).padStart(2, '0');
        const day = String(now.getDate()).padStart(2, '0');
        return `${year}${month}${day}`;
    }
}
