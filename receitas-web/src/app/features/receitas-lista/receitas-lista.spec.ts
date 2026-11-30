import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { API_URL } from '../../core/api.config';
import { AuthService } from '../../core/auth.service';
import { Receita } from '../../core/models';
import { AuthFalso, receitaDeTeste, sessaoDeTeste } from '../../testing/teste-utils';
import { ReceitasLista } from './receitas-lista';

async function criar(auth: AuthFalso, receitas: Receita[]) {
  await TestBed.configureTestingModule({
    imports: [ReceitasLista],
    providers: [
      provideRouter([]),
      provideHttpClient(),
      provideHttpClientTesting(),
      { provide: AuthService, useValue: auth },
    ],
  }).compileComponents();

  const fixture = TestBed.createComponent(ReceitasLista);
  const http = TestBed.inject(HttpTestingController);

  http.expectOne(`${API_URL}/categorias`).flush([{ id: 1, nome: 'Sobremesa' }]);
  http.expectOne((r) => r.url === `${API_URL}/receitas`).flush(receitas);

  fixture.detectChanges();
  await fixture.whenStable();

  return { fixture, http, html: fixture.nativeElement as HTMLElement };
}

describe('ReceitasLista', () => {
  it('mostra um cartão por receita', async () => {
    const { html } = await criar(new AuthFalso(null), [
      receitaDeTeste({ id: 1, titulo: 'Panquecas' }),
      receitaDeTeste({ id: 2, titulo: 'Caldo verde' }),
    ]);

    expect(html.querySelectorAll('.card.h-100').length).toBe(2);
    expect(html.textContent).toContain('Panquecas');
    expect(html.textContent).toContain('Caldo verde');
  });

  it('mostra uma mensagem quando não há receitas', async () => {
    const { html } = await criar(new AuthFalso(null), []);

    expect(html.textContent).toContain('Não foram encontradas receitas.');
  });

  it('marca as receitas que ainda não foram validadas', async () => {
    const { html } = await criar(new AuthFalso(sessaoDeTeste('Administrador', 2)), [
      receitaDeTeste({ id: 1, titulo: 'Validada', validada: true }),
      receitaDeTeste({ id: 2, titulo: 'Pendente', validada: false }),
    ]);

    expect(html.textContent).toContain('Por validar');
  });

  it('só mostra o coração de favoritos a quem tem sessão', async () => {
    const visitante = await criar(new AuthFalso(null), [receitaDeTeste()]);
    expect(visitante.html.querySelectorAll('app-favorito-botao').length).toBe(0);
  });

  it('mostra um coração por receita validada a quem tem sessão', async () => {
    const utilizador = await criar(new AuthFalso(sessaoDeTeste()), [
      receitaDeTeste({ id: 1 }),
      receitaDeTeste({ id: 2 }),
      receitaDeTeste({ id: 3, validada: false }),
    ]);

    expect(utilizador.html.querySelectorAll('app-favorito-botao').length).toBe(2);
  });

  it('mostra um erro quando a API falha', async () => {
    await TestBed.configureTestingModule({
      imports: [ReceitasLista],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: AuthService, useValue: new AuthFalso(null) },
      ],
    }).compileComponents();

    const fixture = TestBed.createComponent(ReceitasLista);
    const http = TestBed.inject(HttpTestingController);

    http.expectOne(`${API_URL}/categorias`).flush([]);
    http
      .expectOne((r) => r.url === `${API_URL}/receitas`)
      .flush('erro', { status: 500, statusText: 'Erro' });

    fixture.detectChanges();
    await fixture.whenStable();

    const alerta = (fixture.nativeElement as HTMLElement).querySelector('.alert-danger');
    expect(alerta?.textContent).toContain('Não foi possível carregar as receitas.');
  });

  it('a pesquisa envia só os filtros preenchidos', async () => {
    const { fixture, http } = await criar(new AuthFalso(null), []);

    fixture.componentInstance.filtros.patchValue({ texto: 'bolo', categoriaId: '1' });
    fixture.componentInstance.pesquisar();

    const pedido = http.expectOne((r) => r.url === `${API_URL}/receitas`);
    expect(pedido.request.params.get('texto')).toBe('bolo');
    expect(pedido.request.params.get('categoriaId')).toBe('1');
    expect(pedido.request.params.has('ingrediente')).toBe(false);
    expect(pedido.request.params.has('duracaoMax')).toBe(false);
    pedido.flush([]);
  });
});