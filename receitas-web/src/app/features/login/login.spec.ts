import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter } from '@angular/router';
import { throwError } from 'rxjs';
import { AuthService } from '../../core/auth.service';
import { AuthFalso } from '../../testing/teste-utils';
import { LoginPagina } from './login';

async function criar(auth: AuthFalso, expirada = false) {
  const rota = {
    snapshot: { queryParamMap: convertToParamMap(expirada ? { expirada: '1' } : {}) },
  };

  await TestBed.configureTestingModule({
    imports: [LoginPagina],
    providers: [
      provideRouter([]),
      { provide: AuthService, useValue: auth },
      { provide: ActivatedRoute, useValue: rota },
    ],
  }).compileComponents();

  const fixture = TestBed.createComponent(LoginPagina);
  fixture.detectChanges();
  await fixture.whenStable();
  return fixture;
}

describe('LoginPagina', () => {
  it('não envia o formulário vazio e marca os campos com erro', async () => {
    const auth = new AuthFalso(null);
    const fixture = await criar(auth);

    fixture.componentInstance.entrar();
    fixture.detectChanges();
    await fixture.whenStable();

    const html = fixture.nativeElement as HTMLElement;
    expect(auth.pedidosLogin.length).toBe(0);
    expect(html.querySelectorAll('.is-invalid').length).toBe(2);
  });

  it('não aceita um email com formato inválido', async () => {
    const fixture = await criar(new AuthFalso(null));

    fixture.componentInstance.form.setValue({ email: 'isto-nao-e-email', password: 'Segredo123' });

    expect(fixture.componentInstance.form.controls.email.valid).toBe(false);
    expect(fixture.componentInstance.form.invalid).toBe(true);
  });

  it('envia o email e a palavra-passe quando o formulário é válido', async () => {
    const auth = new AuthFalso(null);
    const fixture = await criar(auth);

    fixture.componentInstance.form.setValue({ email: 'ana@teste.pt', password: 'Segredo123' });
    fixture.componentInstance.entrar();

    expect(auth.pedidosLogin).toEqual([{ email: 'ana@teste.pt', password: 'Segredo123' }]);
  });

  it('mostra uma mensagem quando as credenciais estão erradas', async () => {
    const auth = new AuthFalso(null);
    auth.respostaLogin = throwError(() => ({ status: 401 }));
    const fixture = await criar(auth);

    fixture.componentInstance.form.setValue({ email: 'ana@teste.pt', password: 'errada' });
    fixture.componentInstance.entrar();
    fixture.detectChanges();
    await fixture.whenStable();

    const alerta = (fixture.nativeElement as HTMLElement).querySelector('.alert-danger');
    expect(alerta?.textContent).toContain('Email ou palavra-passe inválidos');
  });

  it('avisa quando a sessão expirou', async () => {
    const fixture = await criar(new AuthFalso(null), true);

    const aviso = (fixture.nativeElement as HTMLElement).querySelector('.alert-warning');
    expect(aviso?.textContent).toContain('A sua sessão expirou');
  });

  it('não mostra o aviso de sessão expirada em condições normais', async () => {
    const fixture = await criar(new AuthFalso(null));

    expect((fixture.nativeElement as HTMLElement).querySelector('.alert-warning')).toBeNull();
  });
});