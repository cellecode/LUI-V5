import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Icone, NomeIcone } from '../../../../icones';

@Component({
  selector: 'lui-quick-card',
  standalone: true,
  imports: [CommonModule, Icone],
  templateUrl: './cartao-rapido.component.html',
  styleUrl: './cartao-rapido.component.scss',
})
export class CartaoRapido {
  @Input() icon: NomeIcone = 'Calendar';
  @Input() title = '';
  @Input() subtitle = '';
  @Input() accent = false;
  @Output() onClick = new EventEmitter<void>();
}
