import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IconeMotorista } from '../icone/icone.component';

@Component({
  selector: 'lui-alert-atraso-modal',
  standalone: true,
  imports: [CommonModule, IconeMotorista],
  templateUrl: './alerta-atraso-modal.component.html',
  styleUrl: './alerta-atraso-modal.component.scss',
})
export class AlertaAtrasoModal {
  @Input() isOpen = false;
  @Output() onConfirm = new EventEmitter<void>();
  @Output() onCancel = new EventEmitter<void>();
}
