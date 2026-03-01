import {
  ChangeDetectionStrategy,
  Component,
  effect,
  inject,
  input,
  output,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { InstrumentoDto } from '../../../models/instrumento/InstrumentoDto.model';
import { InstrumentoTipoDto } from '../../../models/instrumento/InstrumentoTipoDto.model';
import { InstrumentoService } from '../../../services/instrumento/instrumento.service';

@Component({
  selector: 'app-mantenimiento-instrumento-editar',
  imports: [ReactiveFormsModule],
  templateUrl: './mantenimiento-instrumento-editar.component.html',
  styleUrls: ['./mantenimiento-instrumento-editar.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MantenimientoInstrumentoEditarComponent {

  instrumento = input<InstrumentoDto | null>(null);
  tiposInstrumento = input<InstrumentoTipoDto[] | null>(null);
  modo = input<'crear' | 'editar'>('crear');

  cancelado = output<void>();
  guardado = output<void>();

  private readonly instrumentoService = inject(InstrumentoService);
  private readonly formBuilder = inject(FormBuilder);

  readonly form = this.formBuilder.group({
    idTipo: [0, [Validators.required]],
    nombre: ['', [Validators.required]],
    modelo: [''],
    material: [''],
    marca: [''],
    precio: [null as number | null],
  });

  cargando = false;

  constructor() {
    effect(() => {
      const i = this.instrumento();
      this.form.reset({
        idTipo: i?.idTipo ?? 0,
        nombre: i?.nombre ?? '',
        modelo: i?.modelo ?? '',
        material: i?.material ?? '',
        marca: i?.marca ?? '',
        precio: i?.precio ?? null,
      });
    });
  }

  onCancelar(): void {
    this.cancelado.emit();
  }

  onGuardar(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.cargando) return;

    this.cargando = true;
    const valores = this.form.getRawValue();
    const actual = this.instrumento();
    const nowIso = new Date().toISOString();

    const payload: InstrumentoDto = {
      id: actual?.id ?? 0,
      idTipo: Number(valores.idTipo),
      nombre: valores.nombre ?? '',
      modelo: valores.modelo,
      material: valores.material,
      marca: valores.marca,
      precio: valores.precio,
      userCreate: actual?.userCreate ?? 0,
      userUpdate: actual?.userUpdate ?? 0,
      dateCreated: nowIso,
      dateUpdate: nowIso,
    };

    const request$ = this.modo() === 'editar' && payload.id > 0
      ? this.instrumentoService.update(payload.id, payload)
      : this.instrumentoService.create(payload);

    request$.subscribe({
      next: () => { this.guardado.emit(); },
      error: (error) => {
        console.error('Error al guardar instrumento', error);
        this.cargando = false;
      },
      complete: () => { this.cargando = false; }
    });
  }
}