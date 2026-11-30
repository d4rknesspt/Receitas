import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, input, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { ComentariosApi } from '../../core/comentarios-api';
import { Comentario } from '../../core/models';

@Component({
  selector: 'app-receita-comentarios',
  imports: [ReactiveFormsModule, RouterLink, DatePipe],
  templateUrl: './receita-comentarios.html',
})
export class ReceitaComentarios implements OnInit {
  private api = inject(ComentariosApi);
  protected auth = inject(AuthService);

  receitaId = input.required<number>();
  validada = input(false);

  comentarios = signal<Comentario[]>([]);
  erro = signal('');
  aEnviar = signal(false);

  texto = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required, Validators.minLength(2), Validators.maxLength(1000)],
  });

  ngOnInit() {
    this.api.listar(this.receitaId()).subscribe({
      next: (dados) => this.comentarios.set(dados),
      error: () => this.erro.set('Não foi possível carregar os comentários.'),
    });
  }

  enviar() {
    if (this.texto.invalid) {
      this.texto.markAsTouched();
      return;
    }

    this.aEnviar.set(true);
    this.erro.set('');

    this.api.criar(this.receitaId(), this.texto.value.trim()).subscribe({
      next: (criado) => {
        this.aEnviar.set(false);
        this.texto.reset();
        this.comentarios.update((lista) => [criado, ...lista]);
      },
      error: (e: HttpErrorResponse) => {
        this.aEnviar.set(false);
        this.erro.set(e.error?.mensagem ?? 'Não foi possível enviar o comentário.');
      },
    });
  }

  podeApagar(comentario: Comentario): boolean {
    const utilizador = this.auth.utilizador();
    return (
      utilizador !== null &&
      (utilizador.perfil === 'Administrador' || utilizador.id === comentario.autorId)
    );
  }

  apagar(comentario: Comentario) {
    if (!confirm('Apagar este comentário?')) {
      return;
    }

    this.api.apagar(comentario.id).subscribe({
      next: () =>
        this.comentarios.update((lista) => lista.filter((c) => c.id !== comentario.id)),
      error: () => this.erro.set('Não foi possível apagar o comentário.'),
    });
  }
}