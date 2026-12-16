import { Injectable, inject } from '@angular/core';
import { Router } from '@angular/router';
import { EmpresaService } from '../../core/data/empresa.service';
import { Viagem } from '../../core/models';
import { ToastService } from '../../core/ui/toast.service';
import { compartilhar } from '../util/arquivos';
import { textoCompartilhamento } from './relatorio';
import { baixarRelatorioPdf } from './relatorio-pdf';

/** Ações comuns à lista e ao detalhe de viagens. */
@Injectable({ providedIn: 'root' })
export class AcoesViagem {
  private readonly toast = inject(ToastService);
  private readonly router = inject(Router);
  private readonly empresa = inject(EmpresaService);

  /** Abre o relatório em PDF (na janela de impressão, escolher "Salvar como PDF"). */
  async baixar(v: Viagem): Promise<void> {
    try {
      await baixarRelatorioPdf(v, await this.empresa.carregar(true));
    } catch {
      this.toast.erro('Não foi possível gerar o PDF da viagem.');
    }
  }

  async compartilhar(v: Viagem): Promise<void> {
    const url = new URL(
      this.router.serializeUrl(this.router.createUrlTree(['/historico', v.id])),
      location.origin,
    ).href;
    const r = await compartilhar({
      titulo: `Viagem ${v.placa}`,
      texto: textoCompartilhamento(v),
      url,
    });
    if (r === 'copiado') this.toast.sucesso('Link da viagem copiado para a área de transferência.');
    if (r === 'indisponivel') this.toast.erro('Não foi possível compartilhar neste dispositivo.');
  }
}
