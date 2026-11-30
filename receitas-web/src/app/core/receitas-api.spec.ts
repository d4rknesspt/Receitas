import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { API_URL } from './api.config';
import { ReceitasApi } from './receitas-api';

function criar() {
  TestBed.configureTestingModule({
    providers: [provideHttpClient(), provideHttpClientTesting()],
  });

  return { servico: TestBed.inject(ReceitasApi), http: TestBed.inject(HttpTestingController) };
}

describe('ReceitasApi', () => {
  it('listar só envia os filtros preenchidos', () => {
    const { servico, http } = criar();

    servico.listar({ texto: 'bolo', categoriaId: 2, ingrediente: '' }).subscribe();

    const pedido = http.expectOne((r) => r.url === `${API_URL}/receitas`);
    expect(pedido.request.method).toBe('GET');
    expect(pedido.request.params.get('texto')).toBe('bolo');
    expect(pedido.request.params.get('categoriaId')).toBe('2');
    expect(pedido.request.params.has('ingrediente')).toBe(false);
    pedido.flush([]);
  });

  it('classificar usa PUT com o valor no corpo', () => {
    const { servico, http } = criar();

    servico.classificar(5, 4).subscribe();

    const pedido = http.expectOne(`${API_URL}/receitas/5/classificacao`);
    expect(pedido.request.method).toBe('PUT');
    expect(pedido.request.body).toEqual({ valor: 4 });
    pedido.flush({ classificacaoMedia: 4, totalVotos: 1, minhaClassificacao: 4 });
  });

  it('favoritar usa PUT e desfavoritar usa DELETE', () => {
    const { servico, http } = criar();

    servico.favoritar(3).subscribe();
    const marcar = http.expectOne(`${API_URL}/receitas/3/favorito`);
    expect(marcar.request.method).toBe('PUT');
    marcar.flush(null);

    servico.desfavoritar(3).subscribe();
    const desmarcar = http.expectOne(`${API_URL}/receitas/3/favorito`);
    expect(desmarcar.request.method).toBe('DELETE');
    desmarcar.flush(null);
  });

  it('validar e apagar usam os verbos e os endereços certos', () => {
    const { servico, http } = criar();

    servico.validar(9).subscribe();
    const validar = http.expectOne(`${API_URL}/receitas/9/validar`);
    expect(validar.request.method).toBe('PUT');
    validar.flush(null);

    servico.apagar(9).subscribe();
    const apagar = http.expectOne(`${API_URL}/receitas/9`);
    expect(apagar.request.method).toBe('DELETE');
    apagar.flush(null);
  });
});