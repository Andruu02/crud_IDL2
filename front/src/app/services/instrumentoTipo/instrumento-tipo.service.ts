import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { InstrumentoTipoDto } from '../../models/instrumento/InstrumentoTipoDto.model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class InstrumentoTipoService {

  http = inject(HttpClient);
  private apiUrl = 'https://localhost:7000/api/instrumentotipo';

  constructor() { }

  getAll(): Observable<InstrumentoTipoDto[]> {
    return this.http.get<InstrumentoTipoDto[]>(this.apiUrl);
  }
}