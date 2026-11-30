import { Component, inject, signal } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { AuthService } from '../../core/auth.service';
import { PerfilApi } from '../../core/perfil-api';

function novasIguais(grupo: AbstractControl): ValidationErrors | null {
  const nova = grupo.get('novaPassword')?.value;
  const confirmar = grupo.get('confirmar')?.value;
  return nova === confirmar ? null : { diferentes: true };
}

@Component({
  selector: 'app-area-pessoal',
  imports: [ReactiveFormsModule],
  templateUrl: './area-pessoal.html',
})
export class AreaPessoal {
  private fb = inject(FormBuilder);
  private api = inject(PerfilApi);
  private auth = inject(AuthService);

  perfil = signal('');
  dadosOk = signal('');
  dadosErro = signal('');
  passwordOk = signal('');
  passwordErro = signal('');

  dados = this.fb.nonNullable.group({
    nome: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email]],
  });

  password = this.fb.nonNullable.group(
    {
      passwordAtual: ['', [Validators.required]],
      novaPassword: ['', [Validators.required, Validators.minLength(8)]],
      confirmar: ['', [Validators.required]],
    },
    { validators: novasIguais },
  );

  constructor() {
    this.api.obter().subscribe((p) => {
      this.dados.patchValue({ nome: p.nome, email: p.email });
      this.perfil.set(p.perfil);
    });
  }

  guardarDados() {
    this.dadosOk.set('');
    this.dadosErro.set('');

    if (this.dados.invalid) {
      this.dados.markAllAsTouched();
      return;
    }

    this.api.atualizar(this.dados.getRawValue()).subscribe({
      next: (resposta) => {
        this.auth.atualizarSessao(resposta);
        this.dadosOk.set('Dados atualizados.');
      },
      error: (e) =>
        this.dadosErro.set(e.error?.mensagem ?? 'Não foi possível atualizar os dados.'),
    });
  }

  alterarPassword() {
    this.passwordOk.set('');
    this.passwordErro.set('');

    if (this.password.invalid) {
      this.password.markAllAsTouched();
      return;
    }

    const { passwordAtual, novaPassword } = this.password.getRawValue();

    this.api.alterarPassword({ passwordAtual, novaPassword }).subscribe({
      next: () => {
        this.password.reset();
        this.passwordOk.set('Palavra-passe alterada.');
      },
      error: (e) =>
        this.passwordErro.set(e.error?.mensagem ?? 'Não foi possível alterar a palavra-passe.'),
    });
  }
}