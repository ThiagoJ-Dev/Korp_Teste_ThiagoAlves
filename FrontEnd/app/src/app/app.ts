import { Component, signal } from '@angular/core';
import { ProdutoList } from './features/produtos/produto-list/produto-list';
import { ProdutoForm } from './features/produtos/produto-form/produto-form';
import { ViewChild } from '@angular/core';
import { NotaForm } from './features/notas/nota-form/nota-form';
import { NotaList } from './features/notas/nota-list/nota-list';
import { Dashboard } from './features/dashboard/dashboard';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [Dashboard, ProdutoForm, ProdutoList, NotaForm, NotaList],
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('app');
  @ViewChild('lista') lista!: ProdutoList;

  recarregarLista() {
    this.lista.carregarProdutos();
  }

  temaEscuro = false;

toggleTema() {
  this.temaEscuro = !this.temaEscuro;

  if (this.temaEscuro) {
    document.body.classList.add('dark-mode');
  } else {
    document.body.classList.remove('dark-mode');
  }
}
}
