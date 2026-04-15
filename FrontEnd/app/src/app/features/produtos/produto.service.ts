import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class ProdutoService {
  private api = `${environment.apiEstoque}/produtos`;

  constructor(private http: HttpClient) {}

  getAll() {
    return this.http.get<any>(this.api);
  }

  create(produto: any) {
    return this.http.post<any>(this.api, produto);
  }

  update(id: number, produto: any) {
    return this.http.put(`${this.api}/${id}`, produto);
  }

  
}
