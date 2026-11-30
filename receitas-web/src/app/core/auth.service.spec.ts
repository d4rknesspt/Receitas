import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { sessaoDeTeste } from '../testing/teste-utils';
import { API_URL } from './api.config';
import { AuthService } from './auth.service';

const CHAVE = 'receitas.sessao';

function criar() {
  TestBed.configureTestingModule({
    providers: [provideHttpClient(), provideHttpClientTesting()],
  });

  return { servico: TestBed.inject(AuthService), http: TestBed.inject(HttpTestingController) };
}

describe('AuthService', () => {
  beforeEach(() => localStorage.clear());

  it('começa sem sessão', () => {
    const { servico } = criar();

    expect(servico.autenticado()).toBe(false);
    expect(servico.token).toBeNull();
  });

  it('guarda a sessão depois de um login bem-sucedido', () => {
    const { servico, http } = criar();

    servico.login({ email: 'ana@teste.pt', password: 'Segredo123' }).subscribe();

    const pedido = http.expectOne(`${API_URL}/auth/login`);
    expect(pedido.request.method).toBe('POST');
    expect(pedido.request.body).toEqual({ email: 'ana@teste.pt', password: 'Segredo123' });
    pedido.flush(sessaoDeTeste());

    expect(servico.autenticado()).toBe(true);
    expect(servico.token).toBe('token-de-teste');
    expect(localStorage.getItem(CHAVE)).not.toBeNull();
  });

  it('sair apaga a sessão', () => {
    localStorage.setItem(CHAVE, JSON.stringify(sessaoDeTeste()));
    const { servico } = criar();

    servico.sair();

    expect(servico.autenticado()).toBe(false);
    expect(localStorage.getItem(CHAVE)).toBeNull();
  });

  it('recupera uma sessão guardada que ainda é válida', () => {
    localStorage.setItem(CHAVE, JSON.stringify(sessaoDeTeste('Utilizador', 7, 'Rui')));
    const { servico } = criar();

    expect(servico.autenticado()).toBe(true);
    expect(servico.utilizador()?.id).toBe(7);
  });

  it('ignora uma sessão guardada que já expirou', () => {
    const expirada = { ...sessaoDeTeste(), expiraEm: new Date(Date.now() - 1000).toISOString() };
    localStorage.setItem(CHAVE, JSON.stringify(expirada));
    const { servico } = criar();

    expect(servico.autenticado()).toBe(false);
  });

  it('ignora sessões antigas que não têm o id do utilizador', () => {
    const { id, ...semId } = sessaoDeTeste();
    localStorage.setItem(CHAVE, JSON.stringify(semId));
    const { servico } = criar();

    expect(id).toBe(1);
    expect(servico.autenticado()).toBe(false);
  });

  it('ignora texto corrompido guardado no browser', () => {
    localStorage.setItem(CHAVE, '{isto-nao-e-json');
    const { servico } = criar();

    expect(servico.autenticado()).toBe(false);
  });

  it('o utilizador normal só pode editar o que é seu', () => {
    localStorage.setItem(CHAVE, JSON.stringify(sessaoDeTeste('Utilizador', 1)));
    const { servico } = criar();

    expect(servico.podeEditar(1)).toBe(true);
    expect(servico.podeEditar(2)).toBe(false);
    expect(servico.eAdmin()).toBe(false);
  });

  it('o administrador pode editar tudo', () => {
    localStorage.setItem(CHAVE, JSON.stringify(sessaoDeTeste('Administrador', 5)));
    const { servico } = criar();

    expect(servico.podeEditar(1)).toBe(true);
    expect(servico.podeEditar(99)).toBe(true);
    expect(servico.eAdmin()).toBe(true);
  });
});