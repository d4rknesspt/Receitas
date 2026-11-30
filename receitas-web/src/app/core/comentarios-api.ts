import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { API_URL } from './api.config';
import { Comentario } from './models';

@Injectable({ providedIn: 'root' })
export class ComentariosApi {
  private http = inject(HttpClient);

  listar(receitaId: number) {
    return this.http.get<Comentario[]>(`${API_URL}/receitas/${receitaId}/comentarios`);
  }

  criar(receitaId: number, texto: string) {
    return this.http.post<Comentario>(`${API_URL}/receitas/${receitaId}/comentarios`, { texto });
  }

  apagar(id: number) {
    return this.http.delete<void>(`${API_URL}/comentarios/${id}`);
  }
}