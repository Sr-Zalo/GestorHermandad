export interface Recibo {
    reciboId?: number;
    hermanoId: number;
    nombreHermano?: string;
    concepto?: string | null;
    importe: number;
    fechaEmision?: Date;
    fechaPago?: Date | null;
    estado: number; // 0=Pendiente, 1=Pagado, 2=Devuelto
}