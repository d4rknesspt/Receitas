import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DIFICULDADES, Receita } from '../../core/models';
import { ReceitasApi } from '../../core/receitas-api';
import { Estrelas } from '../../shared/estrelas/estrelas';
import { FavoritoBotao } from '../../shared/favorito-botao/favorito-botao';

@Component({
  selector: 'app-favoritos',
  imports: [RouterLink, Estrelas, FavoritoBotao],
  templateUrl: './favoritos.html',
})
export class Favoritos {
  private api = inject(ReceitasApi);

  receitas = signal<Receita[]>([]);
  erro = signal('');
  dificuldades = DIFICULDADES;

  constructor() {
    this.api.favoritas().subscribe({
      next: (dados) => this.receitas.set(dados),
      error: () => this.erro.set('Não foi possível carregar os favoritos.'),
    });
  }

  remover(receita: Receita) {
    this.api.desfavoritar(receita.id).subscribe({
      next: () => this.receitas.update((lista) => lista.filter((r) => r.id !== receita.id)),
      error: () => this.erro.set('Não foi possível remover dos favoritos.'),
    });
  }
}