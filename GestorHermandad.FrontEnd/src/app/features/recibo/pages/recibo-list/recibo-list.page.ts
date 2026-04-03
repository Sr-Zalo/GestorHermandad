import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, ActivatedRoute } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ReciboService } from '../../services/recibo.service';
import { Recibo } from '../../../../core/models/recibo.model';
import { PagedQuery } from '../../../../core/models/paged-result.model';
import { HermanoService } from '../../../hermano/services/hermano.service';
import { Hermano } from '../../../../core/models/hermano.model';

@Component({
    standalone: true,
    selector: 'app-recibos-list',
    templateUrl: './recibo-list.page.html',
    styleUrls: ['./recibo-list.page.scss'],
    imports: [CommonModule, FormsModule]
})
export class RecibosListPage implements OnInit {

    recibos: Recibo[] = [];

    searchText = '';
    filterEstado: 'ALL' | '0' | '1' | '2' = 'ALL';
    showFilters = false;
    hermanoId: number | null = null;

    currentPage = 1;
    pageSize = 10;
    totalPages = 0;
    totalCount = 0;

    sortField: string = 'fechaEmision';
    sortDirection: 'asc' | 'desc' = 'desc';

    private searchTimeout: any;

    hermanos: Hermano[] = [];

    constructor(
        private hermanoService: HermanoService,
        private reciboService: ReciboService,
        private router: Router,
        private route: ActivatedRoute,
        private readonly _cdr: ChangeDetectorRef
    ) { }

    ngOnInit(): void {
        this.hermanoId = this.route.snapshot.queryParamMap.get('hermanoId')
            ? Number(this.route.snapshot.queryParamMap.get('hermanoId'))
            : null;

        this.hermanoService.getPaged({ page: 1, pageSize: 1000 }).subscribe(result => {
            this.hermanos = result.data;
            this.loadData();
        });
    }

    getDireccion(hermanoId: number): string {
        return this.hermanos.find(h => h.hermanoId === hermanoId)?.direccion || '-';
    }

    loadData() {
        const query: PagedQuery = {
            page: this.currentPage,
            pageSize: this.pageSize,
            search: this.searchText.trim() || undefined,
            sortField: this.sortField,
            sortDirection: this.sortDirection
        };

        const obs = this.hermanoId
            ? this.reciboService.getPagedByHermano(this.hermanoId, query)
            : this.reciboService.getPaged(query);

        obs.subscribe(result => {
            let data = result.data;
            if (this.filterEstado !== 'ALL')
                data = data.filter(r => r.estado === Number(this.filterEstado));
            this.recibos = data;
            this.totalPages = result.totalPages;
            this.totalCount = result.totalCount;
            this._cdr.detectChanges();
        });
    }

    getEstadoLabel(estado: number): string {
        switch (estado) {
            case 0: return '🕐 Pendiente';
            case 1: return '✅ Pagado';
            case 2: return '↩️ Devuelto';
            default: return '-';
        }
    }

    toggleFilters() { this.showFilters = !this.showFilters; }

    goToNew() {
        const extras = this.hermanoId ? { queryParams: { hermanoId: this.hermanoId } } : {};
        this.router.navigate(['/recibos/new'], extras);
    }

    goToEdit(id: number) { this.router.navigate(['/recibos', id]); }

    delete(id: number) {
        if (confirm('¿Eliminar recibo?')) {
            this.reciboService.delete(id).subscribe({
                next: () => {
                    this.loadData();
                    this._cdr.detectChanges();
                },
                error: err => alert(err.error || 'Error al eliminar recibo')
            });
        }
    }

    onSearchChange() {
        clearTimeout(this.searchTimeout);
        this.searchTimeout = setTimeout(() => {
            this.currentPage = 1;
            this.loadData();
        }, 400);
    }

    onEstadoChange() {
        this.currentPage = 1;
        this.loadData();
    }

    changeSort(field: string) {
        if (this.sortField === field)
            this.sortDirection = this.sortDirection === 'asc' ? 'desc' : 'asc';
        else {
            this.sortField = field;
            this.sortDirection = 'asc';
        }
        this.currentPage = 1;
        this.loadData();
    }

    prevPage() {
        if (this.currentPage > 1) { this.currentPage--; this.loadData(); }
    }

    nextPage() {
        if (this.currentPage < this.totalPages) { this.currentPage++; this.loadData(); }
    }
}