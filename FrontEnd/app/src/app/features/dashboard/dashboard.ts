import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';

import { ProdutoService } from '../produtos/produto.service';
import { NotaService } from '../notas/nota.service';

import { ChangeDetectorRef } from '@angular/core';
import { EventService } from '../../core/event.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.html',
})
export class Dashboard implements OnInit {
  totalProdutos = 0;
  notasAbertas = 0;
  notasFechadas = 0;

  constructor(
    private produtoService: ProdutoService,
    private notaService: NotaService,
    private cdr: ChangeDetectorRef,
    private eventService: EventService,
  ) {}

  ngOnInit(): void {
    this.carregarDados();
     this.eventService.atualizarProdutos$.subscribe(() => {
    this.carregarDados();
  });

  this.eventService.atualizarNotas$.subscribe(() => {
    this.carregarDados();
  });
  }

  carregarDados() {
    this.produtoService.getAll().subscribe((res: any) => {
      this.totalProdutos = res.dados.length;
      this.cdr.detectChanges();
    });

    this.notaService.getAll().subscribe((res: any) => {
      const notas = res.dados;

      this.notasAbertas = notas.filter((n: any) => n.status === 'Aberta').length;
      this.notasFechadas = notas.filter((n: any) => n.status === 'Fechada').length;
      this.cdr.detectChanges();
    });
  }
}
