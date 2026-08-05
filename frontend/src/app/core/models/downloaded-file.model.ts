// Archivo descargado desde el backend: contenido, nombre y tipo.
export interface DownloadedFile {
    blob: Blob;
    fileName: string;
    contentType: string;
}
