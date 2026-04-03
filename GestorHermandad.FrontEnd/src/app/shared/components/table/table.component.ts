import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
    selector: 'app-table',
    standalone: true,
    imports: [CommonModule],
    templateUrl: './table.component.html',
    styleUrls: ['./table.component.scss']
})
export class TableComponent<T> {

    @Input() data: T[] = [];

    @Input() columns: {
        field: keyof T;
        header: string;
        sortable?: boolean;
    }[] = [];

    @Input() showActions: boolean = false;

    @Input() sortField!: keyof T;
    @Input() sortDirection!: 'asc' | 'desc';

    @Output() sort = new EventEmitter<keyof T>();
    @Output() edit = new EventEmitter<T>();
    @Output() delete = new EventEmitter<T>();

    getValue(item: T, field: keyof T) {
        return item[field];
    }

    onSort(field: keyof T, sortable?: boolean) {
        if (!sortable) return;
        this.sort.emit(field);
    }

    getEstadoLabel(estado: any): string {
        switch (estado) {
            case 0: return '🕐 Pendiente';
            case 1: return '✅ Pagado';
            case 2: return '↩️ Devuelto';
            default: return '-';
        }
    }
}