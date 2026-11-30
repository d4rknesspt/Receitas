import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { CatalogoApi } from '../../core/catalogo-api';
import { Categoria, DIFICULDADES, FiltroReceitas, Receita } from '../../core/models';
import { ReceitasApi } from '../../core/receitas-api';
import { Estrelas } from '../../shared/estrelas/estrelas';
import { FavoritoBotao } from '../../shared/favorito-botao/favorito-botao';

@Component({
  selector: 'app-receitas-lista',
  imports: [ReactiveFormsModule, RouterLink, Estrelas, FavoritoBotao],
  templateUrl: './receitas-lista.html',
})
export class ReceitasLista {
  private api = inject(ReceitasApi);
  private catalogo = inject(CatalogoApi);
  private fb = inject(FormBuilder);
  protected auth = inject(AuthService);

  receitas = signal<Receita[]>([]);
  categorias = signal<Categoria[]>([]);
  erro = signal('');
  dificuldades = DIFICULDADES;
  opcoesDificuldade = [1, 2, 3];

  filtros = this.fb.nonNullable.group({
    texto: '',
    ingrediente: '',
    categoriaId: '',
    dificuldade: '',
    duracaoMax: '',
  });

  constructor() {
    this.catalogo.categorias().subscribe((c) => this.categorias.set(c));
    this.pesquisar();
  }

  pesquisar() {
    const v = this.filtros.getRawValue();

    const filtro: FiltroReceitas = {
      texto: v.texto.trim(),
      ingrediente: v.ingrediente.trim(),
      categoriaId: v.categoriaId ? Number(v.categoriaId) : undefined,
      dificuldade: v.dificuldade ? Number(v.dificuldade) : undefined,
      duracaoMax: v.duracaoMax ? Number(v.duracaoMax) : undefined,
    };

    this.erro.set('');
    this.api.listar(filtro).subscribe({
      next: (dados) => this.receitas.set(dados),
      error: () => this.erro.set('Não foi possível carregar as receitas.'),
    });
  }

  limpar() {
    this.filtros.reset();
    this.pesquisar();
  }

  alternarFavorita(receita: Receita) {
    const pedido = receita.eFavorita
      ? this.api.desfavoritar(receita.id)
      : this.api.favoritar(receita.id);

    pedido.subscribe({
      next: () =>
        this.receitas.update((lista) =>
          lista.map((r) => (r.id === receita.id ? { ...r, eFavorita: !r.eFavorita } : r)),
        ),
      error: () => this.erro.set('Não foi possível atualizar os favoritos.'),
    });
  }
}