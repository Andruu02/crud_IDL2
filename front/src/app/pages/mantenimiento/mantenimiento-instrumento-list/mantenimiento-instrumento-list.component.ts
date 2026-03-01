import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { InstrumentoService } from '../../../services/instrumento/instrumento.service';
import { InstrumentoTipoService } from '../../../services/instrumentoTipo/instrumento-tipo.service';
import { InstrumentoDto } from '../../../models/instrumento/InstrumentoDto.model';
import { InstrumentoTipoDto } from '../../../models/instrumento/InstrumentoTipoDto.model';
import { MantenimientoInstrumentoEditarComponent } from '../mantenimiento-instrumento-editar/mantenimiento-instrumento-editar.component';

@Component({
  selector: 'app-mantenimiento-instrumento-list',
  imports: [MantenimientoInstrumentoEditarComponent],
  templateUrl: './mantenimiento-instrumento-list.component.html',
  styleUrls: ['./mantenimiento-instrumento-list.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MantenimientoInstrumentoListComponent implements OnInit {

  _instrumentoService = inject(InstrumentoService);
  _instrumentoTipoService = inject(InstrumentoTipoService);

  instrumentos = signal<InstrumentoDto[]>([]);
  tiposInstrumento: InstrumentoTipoDto[] = [];

  mostrarModal = false;
  modoEdicion: 'crear' | 'editar' = 'crear';
  instrumentoSeleccionado: InstrumentoDto | null = null;

  constructor() { }

  ngOnInit() {
    this.getAllInstrumentos();
    this.getTiposInstrumento();
  }

  getAllInstrumentos() {
    this._instrumentoService.getAll().subscribe({
      next: (data) => { this.instrumentos.set(data); },
      error: (err) => { console.log('Error al cargar instrumentos', err); },
      complete: () => { console.log('getAllInstrumentos completed'); }
    });
  }

  getTiposInstrumento() {
    this._instrumentoTipoService.getAll().subscribe({
      next: (data) => { this.tiposInstrumento = data; },
      error: (err) => { console.log('Error al cargar tipos', err); }
    });
  }

  getDescripcionTipo(idTipo: number): string {
    const tipo = this.tiposInstrumento.find(t => t.id === idTipo);
    return tipo ? tipo.descripcion : '-';
  }

  abrirAgregar(): void {
    this.modoEdicion = 'crear';
    this.instrumentoSeleccionado = null;
    this.mostrarModal = true;
  }

  abrirEditar(instrumento: InstrumentoDto): void {
    this.modoEdicion = 'editar';
    this.instrumentoSeleccionado = { ...instrumento };
    this.mostrarModal = true;
  }

  cerrarModal(): void {
    this.mostrarModal = false;
    this.instrumentoSeleccionado = null;
  }

  onGuardado(): void {
    this.cerrarModal();
    this.getAllInstrumentos();
  }

  eliminarInstrumento(instrumento: InstrumentoDto): void {
    const confirmado = window.confirm(
      `¿Está seguro de eliminar "${instrumento.nombre}"?`
    );
    if (!confirmado) return;

    this._instrumentoService.delete(instrumento.id).subscribe({
      next: () => { this.getAllInstrumentos(); },
      error: (err) => { console.log('Error al eliminar', err); }
    });
  }
}