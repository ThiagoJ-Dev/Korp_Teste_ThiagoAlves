import { Routes } from '@angular/router';
import { Dashboard } from './features/dashboard/dashboard';
import { ProdutoForm } from './features/produtos/produto-form/produto-form';
import { ProdutoList } from './features/produtos/produto-list/produto-list';
import { NotaForm } from './features/notas/nota-form/nota-form';
import { NotaList } from './features/notas/nota-list/nota-list';

export const routes: Routes = [
  { path: '', component: Dashboard },

  {
    path: 'produtos',
    component: ProdutoList,
  },

  {
    path: 'notas',
    component: NotaList,
  },
];
