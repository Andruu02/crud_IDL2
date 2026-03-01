import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MantenimientoInstrumentoListComponent } from './mantenimiento-instrumento-list.component';

describe('MantenimientoInstrumentoListComponent', () => {
  let component: MantenimientoInstrumentoListComponent;
  let fixture: ComponentFixture<MantenimientoInstrumentoListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MantenimientoInstrumentoListComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MantenimientoInstrumentoListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});