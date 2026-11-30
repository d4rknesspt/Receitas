import { Signal, WritableSignal, signal } from '@angular/core';
import { Observable, of } from 'rxjs';
import { AuthResposta, Login, Receita } from '../core/models';

export function sessaoDeTeste(perfil = 'Utilizador', id = 1, nome = 'Ana'): AuthResposta {
  return {
    id,
    token: 'token-de-teste',
    expiraEm: new Date(Date.now() + 60 * 60 * 1000).toISOString(),
    nome,
    email: 'ana@teste.pt',
    perfil,
  };
}

export function receitaDeTeste(parcial: Partial<Receita> = {}): Receita {
  return {
    id: 1,
    titulo: 'Panquecas',
    modoPreparacao: 'Misture tudo e leve à frigideira.',
    categoriaId: 1,
    categoria: 'Sobremesa',
    dificuldade: 1,
    duracaoMinutos: 20,
    validada: true,
    autorId: 1,
    autor: 'Administrador',
    classificacaoMedia: 4,
    totalVotos: 2,
    minhaClassificacao: null,
    eFavorita: false,
    ingredientes: [],
    ...parcial,
  };
}

export class AuthFalso {
  chamadasSair = 0;
  pedidosLogin: Login[] = [];
  respostaLogin: Observable<AuthResposta> = of(sessaoDeTeste());

  private readonly sessao: WritableSignal<AuthResposta | null>;
  readonly utilizador: Signal<AuthResposta | null>;

  constructor(sessao: AuthResposta | null = null) {
    this.sessao = signal(sessao);
    this.utilizador = this.sessao.asReadonly();
  }

  get token(): string | null {
    return this.sessao()?.token ?? null;
  }

  autenticado(): boolean {
    return this.sessao() !== null;
  }

  eAdmin(): boolean {
    return this.sessao()?.perfil === 'Administrador';
  }

  podeEditar(autorId: number): boolean {
    const utilizador = this.sessao();
    return utilizador !== null && (utilizador.perfil === 'Administrador' || utilizador.id === autorId);
  }

  login(dados: Login): Observable<AuthResposta> {
    this.pedidosLogin.push(dados);
    return this.respostaLogin;
  }

  sair(): void {
    this.chamadasSair++;
    this.sessao.set(null);
  }
}