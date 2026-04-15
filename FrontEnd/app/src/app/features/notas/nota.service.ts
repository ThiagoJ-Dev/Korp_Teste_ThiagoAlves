import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class NotaService {

  private api = `${environment.apiFaturamento}/notas`;

  constructor(private http: HttpClient) {}

  getAll() {
  return this.http.get(this.api);
}

  criar(nota: any) {
    return this.http.post(this.api, nota);
  }
 imprimir(id: number) {
  const headers = {
    'X-Idempotency-Key': crypto.randomUUID()
  };

  return this.http.post(`${this.api}/${id}/imprimir`, {}, { headers });

  
}
}