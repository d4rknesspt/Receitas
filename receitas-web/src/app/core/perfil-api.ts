import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { API_URL } from './api.config';
import { AuthResposta } from './models';

export interface Perfil {
  id: number;
  nome: string;
  email: string;
  perfil: string;
}

export interface PerfilAtualizar {
  nome: string;
  email: string;
}

export interface AlterarPassword {
  passwordAtual: string;
  novaPassword: string;
}

@Injectable({ providedIn: 'root' })
export class PerfilApi {
  private http = inject(HttpClient);

  obter() {
    return this.http.get<Perfil>(`${API_URL}/perfil`);
  }

  atualizar(dados: PerfilAtualizar) {
    return this.http.put<AuthResposta>(`${API_URL}/perfil`, dados);
  }

  alterarPassword(dados: AlterarPassword) {
    return this.http.put<void>(`${API_URL}/perfil/password`, dados);
  }
}