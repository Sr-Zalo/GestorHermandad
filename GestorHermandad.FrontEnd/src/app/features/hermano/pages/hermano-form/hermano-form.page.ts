import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HermanoService } from '../../services/hermano.service';
import { Hermano } from '../../../../core/models/hermano.model';

@Component({
    standalone: true,
    selector: 'app-hermanos-form',
    templateUrl: './hermano-form.page.html',
    styleUrl: './hermano-form.page.scss',
    imports: [CommonModule, FormsModule]
})
export class HermanosFormPage implements OnInit {

    model: Hermano | null = null;
    editing = false;

    constructor(
        private route: ActivatedRoute,
        private router: Router,
        private hermanoService: HermanoService,
        private _cdr: ChangeDetectorRef
    ) { }

    ngOnInit() {
        const id = Number(this.route.snapshot.paramMap.get('id'));
        this.editing = !!id;

        if (this.editing) {
            this.hermanoService.get(id).subscribe(h => {
                this.model = { ...h };
                this._cdr.detectChanges();
            });
        } else {
            this.model = {
                nombre: '',
                apellidos: '',
                direccion: '',
                iban: '',
                dni: null
            };
            this._cdr.detectChanges();
        }
    }

    save() {
        if (!this.model) return;
        if (!this.model.nombre) { alert('El nombre es obligatorio'); return; }
        if (!this.model.apellidos) { alert('Los apellidos son obligatorios'); return; }
        if (!this.model.iban) { alert('El IBAN es obligatorio'); return; }
        if (this.model.iban.length > 34) { alert('El IBAN no puede superar 34 caracteres'); return; }
        if (this.model.dni && this.model.dni.length !== 9) { alert('El DNI debe tener 9 caracteres'); return; }

        if (!this.editing) {
            this.hermanoService.create(this.model).subscribe({
                next: () => this.router.navigate(['/hermanos']),
                error: err => alert(err.error || 'Error al crear hermano')
            });
        } else {
            this.hermanoService.update(this.model).subscribe({
                next: () => this.router.navigate(['/hermanos']),
                error: err => alert(err.error || 'Error al actualizar hermano')
            });
        }
    }

    volver() {
        this.router.navigate(['/hermanos']);
    }
}