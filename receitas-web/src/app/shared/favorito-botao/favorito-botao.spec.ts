import { TestBed } from '@angular/core/testing';
import { FavoritoBotao } from './favorito-botao';

async function criar(favorita: boolean) {
  await TestBed.configureTestingModule({ imports: [FavoritoBotao] }).compileComponents();

  const fixture = TestBed.createComponent(FavoritoBotao);
  fixture.componentRef.setInput('favorita', favorita);
  fixture.detectChanges();
  await fixture.whenStable();
  return fixture;
}

describe('FavoritoBotao', () => {
  it('mostra o coração vazio quando a receita não é favorita', async () => {
    const fixture = await criar(false);
    const botao = (fixture.nativeElement as HTMLElement).querySelector('button');

    expect(botao?.textContent).toContain('♡');
    expect(botao?.classList.contains('ativo')).toBe(false);
  });

  it('mostra o coração cheio quando a receita é favorita', async () => {
    const fixture = await criar(true);
    const botao = (fixture.nativeElement as HTMLElement).querySelector('button');

    expect(botao?.textContent).toContain('♥');
    expect(botao?.classList.contains('ativo')).toBe(true);
  });

  it('emite um aviso quando se clica', async () => {
    const fixture = await criar(false);

    let avisos = 0;
    fixture.componentInstance.alternar.subscribe(() => avisos++);

    (fixture.nativeElement as HTMLElement).querySelector('button')?.click();

    expect(avisos).toBe(1);
  });
});