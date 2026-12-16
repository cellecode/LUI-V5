import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IconeMotorista } from '../../../componentes/icone/icone.component';

@Component({
  selector: 'lui-quick-card',
  standalone: true,
  imports: [CommonModule, IconeMotorista],
  templateUrl: './cartao-rapido.component.html',
  styleUrl: './cartao-rapido.component.scss',
})
export class CartaoRapido {
  @Input() icon = '';
  @Input() title = '';
  @Input() subtitle = '';
  @Input() accent = false;
  @Output() onClick = new EventEmitter<void>();
}
