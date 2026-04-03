import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from '../../../core/services/api.service';
import { Recibo } from '../../../core/models/recibo.model';
import { PagedResult, PagedQuery } from '../../../core/models/paged-result.model';

@Injectable({ providedIn: 'root' })
export class ReciboService {

    constructor(private api: ApiService) { }

    getPaged(query: PagedQuery): Observable<PagedResult<Recibo>> {
        const params = new URLSearchParams({
            page: query.page.toString(),
            pageSize: query.pageSize.toString(),
            ...(query.search && { search: query.search }),
            ...(query.sortField && { sortField: query.sortField }),
            sortDirection: query.sortDirection || 'desc'
        });
        return this.api.get<PagedResult<Recibo>>(`Recibo?${params}`);
    }

    getPagedByHermano(hermanoId: number, query: PagedQuery): Observable<PagedResult<Recibo>> {
        const params = new URLSearchParams({
            page: query.page.toString(),
            pageSize: query.pageSize.toString(),
            ...(query.search && { search: query.search }),
            ...(query.sortField && { sortField: query.sortField }),
            sortDirection: query.sortDirection || 'desc'
        });
        return this.api.get<PagedResult<Recibo>>(`Recibo/hermano/${hermanoId}?${params}`);
    }

    get(id: number): Observable<Recibo> {
        return this.api.getById<Recibo>('Recibo', id);
    }

    create(model: Recibo): Observable<Recibo> {
        return this.api.post<Recibo>('Recibo', model);
    }

    update(model: Recibo): Observable<void> {
        return this.api.put<void>('Recibo', model);
    }

    delete(id: number): Observable<void> {
        return this.api.delete('Recibo', id);
    }
}