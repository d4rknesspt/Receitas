import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';
import { AuthService } from './core/auth.service';
import { AuthFalso, sessaoDeTeste } from './testing/teste-utils';

async function criar(auth: AuthFalso) {
  await TestBed.configureTestingModule({
    imports: [App],
    providers: [provideRouter([]), { provide: AuthService, useValue: auth }],
  }).compileComponents();

  const fixture = TestBed.createComponent(App);
  fixture.detectChanges();
  await fixture.whenStable();
  return fixture.nativeElement as HTMLElement;
}

describe('App (barra de navegação)', () => {
  it('mostra Entrar e Registar a quem não tem sessão', async () => {
    const html = await criar(new AuthFalso(null));
    const texto = html.textContent ?? '';

    expect(texto).toContain('Entrar');
    expect(texto).toContain('Registar');
    expect(texto).not.toContain('Sair');
    expect(texto).not.toContain('Nova receita');
  });

  it('mostra o nome e as ligações do utilizador a quem tem sessão', async () => {
    const html = await criar(new AuthFalso(sessaoDeTeste('Utilizador', 1, 'Ana')));
    const texto = html.textContent ?? '';

    expect(texto).toContain('Olá, Ana');
    expect(texto).toContain('Sair');
    expect(texto).toContain('Nova receita');
    expect(texto).toContain('As minhas receitas');
    expect(texto).toContain('Favoritos');
    expect(texto).not.toContain('Entrar');
    expect(texto).not.toContain('Administração');
  });

  it('só mostra Administração ao administrador', async () => {
    const html = await criar(new AuthFalso(sessaoDeTeste('Administrador', 2, 'Chefe')));

    expect(html.textContent).toContain('Administração');
  });

  it('o botão Sair termina a sessão', async () => {
    const auth = new AuthFalso(sessaoDeTeste());
    const html = await criar(auth);

    const botao = Array.from(html.querySelectorAll('button')).find((b) =>
      b.textContent?.includes('Sair'),
    );
    botao?.click();

    expect(auth.chamadasSair).toBe(1);
  });
});