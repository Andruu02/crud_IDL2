import { TestBed } from '@angular/core/testing';
import { InstrumentoTipoService } from './instrumento-tipo.service';

describe('InstrumentoTipoService', () => {
  let service: InstrumentoTipoService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(InstrumentoTipoService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});