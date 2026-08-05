// Modelos de columnas del tablero (compartidos por la administración de columnas
// y por el tablero Kanban de la Etapa 7).

export interface BoardColumn {
    id: string;
    name: string;
    position: number;
    projectId: string;
    createdAt: string;
    updatedAt: string;
}

export interface CreateBoardColumnRequest {
    name: string;
}

export interface UpdateBoardColumnRequest {
    name: string;
}

export interface ColumnPositionItem {
    columnId: string;
    position: number;
}

export interface ReorderColumnsRequest {
    columns: ColumnPositionItem[];
}
