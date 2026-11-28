import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { Receita } from '../../core/models';
import { ReceitasApi } from '../../core/receitas-api';

@Component({
  selector: 'app-minhas-receitas',
  imports: [RouterLink],
  templateUrl: './minhas-receitas.html',
})
export class MinhasReceitas {
  private api = inject(ReceitasApi);
  private auth = inject(AuthService);

  receitas = signal<Receita[]>([]);
  erro = signal('');

  constructor() {
    this.carregar();
  }

  carregar() {
    const meuId = this.auth.utilizador()?.id;

    this.api.listar().subscribe({
      next: (dados) => this.receitas.set(dados.filter((r) => r.autorId === meuId)),
      error: () => this.erro.set('Não foi possível carregar as receitas.'),
    });
  }

  apagar(receita: Receita) {
    if (!confirm(`Apagar a receita "${receita.titulo}"? Esta ação não pode ser desfeita.`)) {
      return;
    }

    this.erro.set('');
    this.api.apagar(receita.id).subscribe({
      next: () => this.carregar(),
      error: () => this.erro.set('Não foi possível apagar a receita.'),
    });
  }
}