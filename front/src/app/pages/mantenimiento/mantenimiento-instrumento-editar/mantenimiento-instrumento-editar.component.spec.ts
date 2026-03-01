import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MantenimientoInstrumentoEditarComponent } from './mantenimiento-instrumento-editar.component';

describe('MantenimientoInstrumentoEditarComponent', () => {
  let component: MantenimientoInstrumentoEditarComponent;
  let fixture: ComponentFixture<MantenimientoInstrumentoEditarComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MantenimientoInstrumentoEditarComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MantenimientoInstrumentoEditarComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});