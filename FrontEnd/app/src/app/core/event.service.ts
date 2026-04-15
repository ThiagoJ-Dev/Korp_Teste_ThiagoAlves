import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class EventService {
  private atualizarProdutosSource = new Subject<void>();

  atualizarProdutos$ = this.atualizarProdutosSource.asObservable();
  atualizarNotas$ = new Subject<void>();

  atualizarProdutos() {
    setTimeout(() => {
      this.atualizarProdutosSource.next();
    });
  }
  atualizarNotas() {
    this.atualizarNotas$.next();
  }
}
