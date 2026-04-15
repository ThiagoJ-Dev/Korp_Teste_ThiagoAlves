import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ProdutoService } from '../produto.service';
import { EventEmitter, Output } from '@angular/core';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { EventService } from '../../../core/event.service';
import { ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-produto-form',
  standalone: true,
  imports: [CommonModule, FormsModule, MatInputModule, MatButtonModule, MatCardModule],
  templateUrl: './produto-form.html',
})
export class ProdutoForm {
  @Output() produtoCriado = new EventEmitter<void>();
  produto = {
    codigo: '',
    descricao: '',
    saldo: 0,
  };

  constructor(
    private service: ProdutoService,
    private eventService: EventService,
    private cdr: ChangeDetectorRef,
  ) {}

  salvar() {
    this.service.create(this.produto).subscribe({
      next: () => {
        this.produto = { codigo: '', descricao: '', saldo: 0 };

        this.eventService.atualizarProdutos();

        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error(err);
        alert('Erro ao criar produto');
        this.cdr.detectChanges();
      },
    });
  }
}
