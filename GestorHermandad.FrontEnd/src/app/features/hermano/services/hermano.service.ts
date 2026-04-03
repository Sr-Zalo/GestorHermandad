import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from '../../../core/services/api.service';
import { Hermano } from '../../../core/models/hermano.model';
import { PagedResult, PagedQuery } from '../../../core/models/paged-result.model';

@Injectable({ providedIn: 'root' })
export class HermanoService {

    constructor(private api: ApiService) { }

    getPaged(query: PagedQuery): Observable<PagedResult<Hermano>> {
        const params = new URLSearchParams({
            page: query.page.toString(),
            pageSize: query.pageSize.toString(),
            ...(query.search && { search: query.search }),
            ...(query.sortField && { sortField: query.sortField }),
            sortDirection: query.sortDirection || 'asc'
        });
        return this.api.get<PagedResult<Hermano>>(`Hermano?${params}`);
    }

    get(id: number): Observable<Hermano> {
        return this.api.getById<Hermano>('Hermano', id);
    }

    create(model: Hermano): Observable<Hermano> {
        return this.api.post<Hermano>('Hermano', model);
    }

    update(model: Hermano): Observable<void> {
        return this.api.put<void>('Hermano', model);
    }

    delete(id: number): Observable<void> {
        return this.api.delete('Hermano', id);
    }
}