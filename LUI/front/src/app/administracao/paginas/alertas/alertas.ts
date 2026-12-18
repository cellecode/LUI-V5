import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { Icone } from '../../../icones';
import { AdministracaoService } from '../../administracao.service';
import { CabecalhoSecao } from '../../ui/cabecalho-secao';
import { LuiBadge, LuiButton } from '../../ui/ui';

@Component({
  selector: 'lui-alertas',
  imports: [Icone, CabecalhoSecao, DatePipe, LuiBadge, LuiButton],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './alertas.html',
})
export class Alertas {
  protected readonly admin = inject(AdministracaoService);

  constructor() {
    this.admin.carregarAcidentes();
  }
}
