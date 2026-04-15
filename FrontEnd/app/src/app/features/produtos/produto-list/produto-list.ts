import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProdutoService } from '../produto.service';
import { EventService } from '../../../core/event.service';
import { MatTableModule } from '@angular/material/table';
import { MatCardModule } from '@angular/material/card';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-produto-list',
  standalone: true,
  imports: [CommonModule, MatTableModule, MatCardModule, FormsModule],
  templateUrl: './produto-list.html',
  styleUrls: ['./produto-list.css'],
})
export class ProdutoList implements OnInit {
  produtos: any[] = [];
  produtoSelecionado: any = null;

  constructor(
    private service: ProdutoService,
    private cdr: ChangeDetectorRef,
    private eventService: EventService,
  ) {}

  ngOnInit(): void {
    this.carregarProdutos();

    this.eventService.atualizarProdutos$.subscribe(() => {
      this.carregarProdutos();
    });
  }

  carregarProdutos() {
    this.service.getAll().subscribe({
      next: (res: any) => {
        console.log(res);

        this.produtos = [...res.dados];
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Erro ao buscar produtos', err);
      },
    });
  }

  editar(produto: any) {
    this.produtoSelecionado = { ...produto };
  }

 salvarEdicao() {
  this.service.update(this.produtoSelecionado.id, this.produtoSelecionado).subscribe({
    next: () => {
      this.carregarProdutos();

      setTimeout(() => {
        this.produtoSelecionado = null;
      });

      this.eventService.atualizarProdutos();
    },
    error: () => {
      alert('Erro ao atualizar produto');
    },
  });
}

  cancelarEdicao() {
    this.produtoSelecionado = null;
  }
}
