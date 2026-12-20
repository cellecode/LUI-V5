import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Icone, NomeIcone } from '../../../icones';

interface NavItem {
  id: string;
  label: string;
  icon: NomeIcone;
}

const NAV_ITEMS: NavItem[] = [
  { id: 'inicio', label: 'Início', icon: 'Home' },
  { id: 'chat', label: 'Chat', icon: 'MessageCircle' },
  { id: 'acidente', label: 'Acidente', icon: 'AlertTriangle' },
  { id: 'atraso', label: 'Atraso', icon: 'Clock' },
  { id: 'perfil', label: 'Perfil', icon: 'User' },
];

@Component({
  selector: 'lui-bottom-nav',
  standalone: true,
  imports: [CommonModule, Icone],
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
    if (isActive) return 'var(--tm-neon)';
    if (isDanger) return 'var(--tm-perigo-m)';
    return 'var(--tm-texto-m-suave)';
  }
}
