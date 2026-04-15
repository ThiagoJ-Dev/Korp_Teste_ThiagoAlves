import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ChangeDetectionStrategy } from '@angular/core';

import { ProdutoService } from '../../produtos/produto.service';
import { NotaService } from '../nota.service';
import { EventService } from '../../../core/event.service';

import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-nota-form',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatInputModule,
    MatButtonModule,
    MatCardModule,
    MatSelectModule,
    MatSnackBarModule,
    MatIconModule,
  ],
  templateUrl: './nota-form.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NotaForm implements OnInit {
  produtos: any[] = [];

  item = {
    produtoId: 0,
    quantidade: 1,
  };

  itens: any[] = [];
  produtosOriginais: any[] = [];

  notaCriadaId: number | null = null;

  loading: boolean = false;

  constructor(
    private produtoService: ProdutoService,
    private notaService: NotaService,
    private eventService: EventService,
    private cdr: ChangeDetectorRef,
    private snack: MatSnackBar,
  ) {}

  mostrarMensagem(texto: string, tipo: 'sucesso' | 'erro') {
    this.snack.open(texto, 'Fechar', {
      duration: 3000,
      panelClass: tipo === 'sucesso' ? 'snackbar-sucesso' : 'snackbar-erro',
    });
  }

  ngOnInit(): void {
    this.carregarProdutos();

    this.eventService.atualizarProdutos$.subscribe(() => {
      this.carregarProdutos();
    });
  }

  carregarProdutos() {
    this.produtoService.getAll().subscribe((res: any) => {
      setTimeout(() => {
        this.produtos = res.dados.map((p: any) => ({ ...p }));
        this.produtosOriginais = res.dados.map((p: any) => ({ ...p }));

        this.cdr.detectChanges();
      });
    });
  }

  adicionarItem() {
    const produto = this.produtos.find((p) => p.id === this.item.produtoId);

    if (!this.item.produtoId || this.item.quantidade <= 0) {
      this.mostrarMensagem('Selecione um produto e quantidade válida', 'erro');
      return;
    }

    if (!produto) {
      this.mostrarMensagem('Produto não encontrado', 'erro');
      return;
    }

    if (produto.saldo <= 0) {
      this.mostrarMensagem('Produto sem estoque', 'erro');
      return;
    }

    if (this.item.quantidade > produto.saldo) {
      this.mostrarMensagem('Quantidade maior que o estoque disponível', 'erro');
      return;
    }

    produto.saldo -= this.item.quantidade;

    this.itens.push({
      produtoId: this.item.produtoId,
      quantidade: this.item.quantidade,
      descricao: produto.descricao,
    });

    this.item = { produtoId: 0, quantidade: 1 };
  }

  criarNota() {
    if (this.itens.length === 0) {
      this.mostrarMensagem('Adicione ao menos um item', 'erro');
      return;
    }

    const nota = {
      itens: this.itens,
    };

    this.loading = true;
    this.cdr.detectChanges();

    this.notaService.criar(nota).subscribe({
      next: (res: any) => {
        queueMicrotask(() => {
          this.loading = false;

          this.itens = [];

          this.notaCriadaId = res?.dados?.id;

          this.produtos = this.produtosOriginais.map((p: any) => ({ ...p }));

          this.eventService.atualizarProdutos();
          this.eventService.atualizarNotas();

          this.mostrarMensagem('Nota criada com sucesso!', 'sucesso');
          this.cdr.detectChanges();
        });
      },
      error: (err) => {
        queueMicrotask(() => {
          this.loading = false;

          const mensagem = err?.error?.mensagem || 'Erro ao criar nota';

          this.mostrarMensagem(mensagem, 'erro');
          this.cdr.detectChanges();
        });
      },
    });
  }

  get totalItens(): number {
    return this.itens.reduce((total, item) => total + item.quantidade, 0);
  }

  imprimirNota() {
    if (!this.notaCriadaId) return;

    const confirmar = confirm('Tem certeza que deseja imprimir esta nota?');

    if (!confirmar) return;

    this.loading = true;

    this.notaService.imprimir(this.notaCriadaId).subscribe({
      next: () => {
        this.loading = false;

        this.mostrarMensagem('Nota impressa e estoque atualizado!', 'sucesso');

        this.eventService.atualizarProdutos();
        this.eventService.atualizarNotas();

        this.cdr.detectChanges();
      },
      error: (err) => {
        this.loading = false;

        const mensagem = err?.error?.mensagem || 'Erro ao imprimir nota';
        this.mostrarMensagem(mensagem, 'erro');

        this.cdr.detectChanges();
      },
    });
  }
  removerItem(index: number) {
    this.itens.splice(index, 1);
  }
}
