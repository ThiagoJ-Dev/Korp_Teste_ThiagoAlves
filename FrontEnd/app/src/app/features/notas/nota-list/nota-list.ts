import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy } from '@angular/core';

import { NotaService } from '../nota.service';
import { EventService } from '../../../core/event.service';

import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-nota-list',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatButtonModule],
  templateUrl: './nota-list.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NotaList implements OnInit {
  notas: any[] = [];
  loading = false;

  constructor(
    private service: NotaService,
    private eventService: EventService,
    private cdr: ChangeDetectorRef,
  ) {}

  ngOnInit(): void {
    this.carregarNotas();

    this.eventService.atualizarProdutos$.subscribe(() => {
      this.carregarNotas();
    });
  }

  carregarNotas() {
    this.loading = true;

    this.service.getAll().subscribe({
      next: (res: any) => {
        this.loading = false;

        this.notas = res.dados.sort((a: any, b: any) => b.numero - a.numero);

        this.cdr.detectChanges();
      },
      error: () => {
        this.loading = false;
        this.cdr.detectChanges();
      },
    });
  }

  imprimir(id: number) {
    const confirmar = confirm('Tem certeza que deseja imprimir esta nota?');
    if (!confirmar) return;

    this.service.imprimir(id).subscribe({
      next: () => {
        this.carregarNotas();

        this.eventService.atualizarNotas();
        this.eventService.atualizarProdutos();

        alert('Nota impressa com sucesso!');
      },
      error: (err) => {
        const mensagem = err?.error?.mensagem || 'Erro ao imprimir nota';
        alert(mensagem);
      },
    });
  }
}
