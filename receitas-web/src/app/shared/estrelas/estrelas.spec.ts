import { TestBed } from '@angular/core/testing';
import { Estrelas } from './estrelas';

async function criar(entradas: { media: number | null; total: number; podeVotar: boolean }) {
  await TestBed.configureTestingModule({ imports: [Estrelas] }).compileComponents();

  const fixture = TestBed.createComponent(Estrelas);
  fixture.componentRef.setInput('media', entradas.media);
  fixture.componentRef.setInput('total', entradas.total);
  fixture.componentRef.setInput('podeVotar', entradas.podeVotar);
  fixture.detectChanges();
  await fixture.whenStable();
  return fixture;
}

describe('Estrelas', () => {
  it('pinta tantas estrelas quantas a média e mostra o número e os votos', async () => {
    const fixture = await criar({ media: 4, total: 3, podeVotar: false });
    const html = fixture.nativeElement as HTMLElement;

    expect(html.querySelectorAll('.estrela').length).toBe(5);
    expect(html.querySelectorAll('.estrela.cheia').length).toBe(4);
    expect(html.textContent).toContain('4');
    expect(html.textContent).toContain('(3 votos)');
  });

  it('usa o singular quando há um só voto', async () => {
    const fixture = await criar({ media: 5, total: 1, podeVotar: false });

    expect((fixture.nativeElement as HTMLElement).textContent).toContain('(1 voto)');
  });

  it('mostra "Sem votos" e nenhuma estrela pintada quando ainda ninguém votou', async () => {
    const fixture = await criar({ media: null, total: 0, podeVotar: false });
    const html = fixture.nativeElement as HTMLElement;

    expect(html.textContent).toContain('Sem votos');
    expect(html.querySelectorAll('.estrela.cheia').length).toBe(0);
  });

  it('só tem botões clicáveis quando se pode votar', async () => {
    const semVoto = await criar({ media: 3, total: 1, podeVotar: false });
    expect((semVoto.nativeElement as HTMLElement).querySelectorAll('button').length).toBe(0);
  });

  it('com permissão para votar tem cinco botões', async () => {
    const comVoto = await criar({ media: 3, total: 1, podeVotar: true });
    expect((comVoto.nativeElement as HTMLElement).querySelectorAll('button').length).toBe(5);
  });

  it('ao clicar numa estrela emite o valor dessa estrela', async () => {
    const fixture = await criar({ media: null, total: 0, podeVotar: true });

    let emitido = 0;
    fixture.componentInstance.votar.subscribe((valor) => (emitido = valor));

    const botoes = (fixture.nativeElement as HTMLElement).querySelectorAll('button');
    (botoes[2] as HTMLButtonElement).click();

    expect(emitido).toBe(3);
  });
});