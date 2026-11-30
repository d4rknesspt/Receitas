import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-favorito-botao',
  templateUrl: './favorito-botao.html',
  styleUrl: './favorito-botao.css',
})
export class FavoritoBotao {
  favorita = input(false);
  alternar = output<void>();
}