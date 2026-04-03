import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HermanoService } from '../../services/hermano.service';
import { Hermano } from '../../../../core/models/hermano.model';
import { PagedQuery } from '../../../../core/models/paged-result.model';

@Component({
    standalone: true,
    selector: 'app-hermanos-list',
    templateUrl: './hermano-list.page.html',
    styleUrls: ['./hermano-list.page.scss'],
    imports: [CommonModule, FormsModule]
})
export class HermanosListPage implements OnInit {

    hermanos: Hermano[] = [];

    searchText = '';
    showFilters = false;

    currentPage = 1;
    pageSize = 10;
    totalPages = 0;
    totalCount = 0;

    sortField: string = 'apellidos';
    sortDirection: 'asc' | 'desc' = 'asc';

    private searchTimeout: any;

    constructor(
        private hermanoService: HermanoService,
        private router: Router,
        private readonly _cdr: ChangeDetectorRef
    ) { }

    ngOnInit(): void {
        this.loadData();
    }

    loadData() {
        const query: PagedQuery = {
            page: this.currentPage,
            pageSize: this.pageSize,
            search: this.searchText.trim() || undefined,
            sortField: this.sortField,
            sortDirection: this.sortDirection
        };

        this.hermanoService.getPaged(query).subscribe(result => {
            this.hermanos = result.data;
            this.totalPages = result.totalPages;
            this.totalCount = result.totalCount;
            this._cdr.detectChanges();
        });
    }

    toggleFilters() {
        this.showFilters = !this.showFilters;
    }

    goToNew() {
        this.router.navigate(['/hermanos/new']);
    }

    goToEdit(id: number) {
        this.router.navigate(['/hermanos', id]);
    }

    goToRecibos(id: number) {
        this.router.navigate(['/recibos'], { queryParams: { hermanoId: id } });
    }

    delete(id: number) {
        if (confirm('¿Eliminar hermano?')) {
            this.hermanoService.delete(id).subscribe({
                next: () => {
                    this.loadData();
                    this._cdr.detectChanges();
                },
                error: err => alert(err.error || 'Error al eliminar hermano')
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
        if (this.currentPage > 1) {
            this.currentPage--;
            this.loadData();
        }
    }

    nextPage() {
        if (this.currentPage < this.totalPages) {
            this.currentPage++;
            this.loadData();
        }
    }
}