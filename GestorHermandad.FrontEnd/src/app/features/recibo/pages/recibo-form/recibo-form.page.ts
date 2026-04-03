import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ReciboService } from '../../services/recibo.service';
import { HermanoService } from '../../../hermano/services/hermano.service';
import { Recibo } from '../../../../core/models/recibo.model';
import { Hermano } from '../../../../core/models/hermano.model';

@Component({
    standalone: true,
    selector: 'app-recibos-form',
    templateUrl: './recibo-form.page.html',
    styleUrl: './recibo-form.page.scss',
    imports: [CommonModule, FormsModule]
})
export class RecibosFormPage implements OnInit {

    model: Recibo | null = null;
    hermanos: Hermano[] = [];
    editing = false;

    constructor(
        private route: ActivatedRoute,
        private router: Router,
        private reciboService: ReciboService,
        private hermanoService: HermanoService,
        private _cdr: ChangeDetectorRef
    ) { }

    ngOnInit() {
    this.hermanoService.getPaged({ page: 1, pageSize: 1000 }).subscribe(result => {
        this.hermanos = result.data;
        this._cdr.detectChanges();
    });

    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.editing = !!id;

    if (this.editing) {
        this.reciboService.get(id).subscribe(r => {
            this.model = { ...r };
            this._cdr.detectChanges();
        });
    } else {
        const hermanoId = this.route.snapshot.queryParamMap.get('hermanoId');
        this.model = {
            hermanoId: hermanoId ? Number(hermanoId) : 0,
            concepto: '',
            importe: 0,
            estado: 0
        };
        this._cdr.detectChanges();
    }
}

    save() {
        if (!this.model) return;
        if (!this.model.hermanoId) { alert('Selecciona un hermano'); return; }
        if (!this.model.importe || this.model.importe <= 0) { alert('El importe debe ser mayor que cero'); return; }

        if (!this.editing) {
            this.reciboService.create(this.model).subscribe({
                next: () => this.volver(),
                error: err => alert(err.error || 'Error al crear recibo')
            });
        } else {
            this.reciboService.update(this.model).subscribe({
                next: () => this.volver(),
                error: err => alert(err.error || 'Error al actualizar recibo')
            });
        }
    }

    volver() {
        this.router.navigate(['/recibos']);
    }
}