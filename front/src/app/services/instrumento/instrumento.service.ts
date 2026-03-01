import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { InstrumentoDto } from '../../models/instrumento/InstrumentoDto.model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class InstrumentoService {

  http = inject(HttpClient);
  private apiUrl = 'https://localhost:7000/api/instrumento';

  constructor() { }

  getAll(): Observable<InstrumentoDto[]> {
    return this.http.get<InstrumentoDto[]>(this.apiUrl);
  }

  create(data: InstrumentoDto): Observable<InstrumentoDto> {
    return this.http.post<InstrumentoDto>(this.apiUrl, data);
  }

  update(id: number, data: InstrumentoDto): Observable<InstrumentoDto> {
    return this.http.put<InstrumentoDto>(this.apiUrl, data);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}