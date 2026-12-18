import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Icone } from '../../../icones';

@Component({
  selector: 'lui-alert-acidente-modal',
  standalone: true,
  imports: [CommonModule, Icone],
  templateUrl: './alerta-acidente-modal.component.html',
  styleUrl: './alerta-acidente-modal.component.scss',
})
export class AlertaAcidenteModal {
  @Input() isOpen = false;
  @Output() onConfirm = new EventEmitter<void>();
  @Output() onCancel = new EventEmitter<void>();
}
