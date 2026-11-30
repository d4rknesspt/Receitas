import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { DIFICULDADES, Receita } from '../../core/models';
import { ReceitasApi } from '../../core/receitas-api';
import { FavoritoBotao } from '../../shared/favorito-botao/favorito-botao';
import { Estrelas } from '../../shared/estrelas/estrelas';
import { ReceitaComentarios } from '../receita-comentarios/receita-comentarios';

@Component({
  selector: 'app-receita-detalhe',
  imports: [RouterLink, Estrelas, FavoritoBotao, ReceitaComentarios],
  templateUrl: './receita-detalhe.html',
})
export class ReceitaDetalhe {
  private api = inject(ReceitasApi);
  private route = inject(ActivatedRoute);
  protected auth = inject(AuthService);

  receita = signal<Receita | null>(null);
  erro = signal('');
  erroVoto = signal('');
  dificuldades = DIFICULDADES;

  constructor() {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    this.api.obter(id).subscribe({
      next: (r) => this.receita.set(r),
      error: (e) =>
        this.erro.set(
          e.status === 404 ? 'Receita não encontrada.' : 'Não foi possível carregar a receita.',
        ),
    });
  }

  podeVotar(receita: Receita): boolean {
    return (
      this.auth.autenticado() &&
      receita.validada &&
      receita.autorId !== this.auth.utilizador()?.id
    );
  }

  classificar(valor: number) {
    const atual = this.receita();
    if (!atual) {
      return;
    }

    this.erroVoto.set('');

    this.api.classificar(atual.id, valor).subscribe({
      next: (resumo) => this.receita.set({ ...atual, ...resumo }),
      error: (e) =>
        this.erroVoto.set(e.error?.mensagem ?? 'Não foi possível guardar a sua classificação.'),
    });
  }

  alternarFavorita() {
    const atual = this.receita();
    if (!atual) {
      return;
    }

    const pedido = atual.eFavorita ? this.api.desfavoritar(atual.id) : this.api.favoritar(atual.id);

    pedido.subscribe({
      next: () => this.receita.set({ ...atual, eFavorita: !atual.eFavorita }),
      error: () => this.erroVoto.set('Não foi possível atualizar os favoritos.'),
    });
  }
}