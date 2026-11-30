import { Component, input, output, signal } from '@angular/core';

@Component({
  selector: 'app-estrelas',
  templateUrl: './estrelas.html',
  styleUrl: './estrelas.css',
})
export class Estrelas {
  media = input<number | null>(null);
  total = input(0);
  podeVotar = input(false);
  votar = output<number>();

  sobre = signal(0);
  estrelas = [1, 2, 3, 4, 5];

  valorMostrado(): number {
    if (this.podeVotar() && this.sobre() > 0) {
      return this.sobre();
    }
    return this.media() ?? 0;
  }
}