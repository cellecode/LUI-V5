import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IconeMotorista } from '../icone/icone.component';

interface NavItem {
  id: string;
  label: string;
  icon: string;
}

const NAV_ITEMS: NavItem[] = [
  { id: 'inicio', label: 'Início', icon: 'home' },
  { id: 'chat', label: 'Chat', icon: 'message-square' },
  { id: 'acidente', label: 'Acidente', icon: 'alert-triangle' },
  { id: 'atraso', label: 'Atraso', icon: 'clock' },
  { id: 'perfil', label: 'Perfil', icon: 'user' },
];

@Component({
  selector: 'lui-bottom-nav',
  standalone: true,
  imports: [CommonModule, IconeMotorista],
  templateUrl: './menu-inferior.component.html',
  styleUrl: './menu-inferior.component.scss',
})
export class MenuInferior {
  @Input() active = 'inicio';
  @Output() onChange = new EventEmitter<string>();

  navItems = NAV_ITEMS;

  iconColor(item: NavItem): string {
    const isActive = this.active === item.id;
    const isDanger = item.id === 'acidente';
    if (isActive) return '#39ff14';
    if (isDanger) return '#ff4d4d';
    return '#86b896';
  }
}
