import { TestBed } from '@angular/core/testing';
import { HttpHeaders } from '@angular/common/http';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { ReportsApiService } from './reports-api.service';
import { ApiEndpoints } from '../../../core/constants/api-endpoints';
import { TaskFilters } from '../../board/models/task.models';
import { TaskPriority } from '../../../core/models/enums';

describe('ReportsApiService', () => {
    let service: ReportsApiService;
    let httpMock: HttpTestingController;

    beforeEach(() => {
        TestBed.configureTestingModule({
            imports: [HttpClientTestingModule],
            providers: [ReportsApiService]
        });
        service = TestBed.inject(ReportsApiService);
        httpMock = TestBed.inject(HttpTestingController);
    });

    afterEach(() => httpMock.verify());

    it('solicita el PDF como Blob, envía filtros y usa el nombre de Content-Disposition', done => {
        const filters: TaskFilters = { assigneeUserId: null, priority: TaskPriority.High, search: null };

        service.downloadPdf('p1', filters).subscribe(file => {
            expect(file.fileName).toBe('reporte.pdf');
            expect(file.contentType).toContain('application/pdf');
            done();
        });

        const request = httpMock.expectOne(r => r.url === ApiEndpoints.projects.reportPdf('p1'));
        expect(request.request.responseType).toBe('blob');
        expect(request.request.params.get('priority')).toBe('High');
        request.flush(new Blob(['contenido'], { type: 'application/pdf' }), {
            headers: new HttpHeaders({
                'Content-Disposition': 'attachment; filename=reporte.pdf',
                'Content-Type': 'application/pdf'
            })
        });
    });

    it('genera un nombre de archivo si no llega Content-Disposition', done => {
        const filters: TaskFilters = { assigneeUserId: null, priority: null, search: null };

        service.downloadExcel('p1', filters).subscribe(file => {
            expect(file.fileName.startsWith('proyecto-p1-')).toBeTrue();
            expect(file.fileName.endsWith('.xlsx')).toBeTrue();
            done();
        });

        const request = httpMock.expectOne(r => r.url === ApiEndpoints.projects.reportExcel('p1'));
        request.flush(new Blob(['contenido']), {
            headers: new HttpHeaders({
                'Content-Type': 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
            })
        });
    });
});
