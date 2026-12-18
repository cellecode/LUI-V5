import { Icone } from '../../../../icones';
import { Component, ElementRef, EventEmitter, Input, Output, ViewChild } from '@angular/core';
import { Anexo } from '../../../../shared/ui/anexo';
import { redimensionar } from '../../../../shared/util/imagem';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { PontoColeta } from '../../../../core/models';

@Component({
  selector: 'app-step-coleta',
  standalone: true,
  imports: [Icone, CommonModule, FormsModule, Anexo],
  templateUrl: './etapa-coleta.component.html',
  styleUrl: './etapa-coleta.component.scss',
})
export class EtapaColeta {
  /** Pontos da rota, definidos pelo back-end (`Operacao.pontosColeta`). */
  @Input() pontos: PontoColeta[] = [];
  @Input() pontosColetados: Set<number> = new Set();
  @Input() fotosPonto: Record<number, string> = {};
  @Input() observacoes: Record<number, string> = {};

  @Output() pontosColetadosChange = new EventEmitter<Set<number>>();
  @Output() fotosPontoChange = new EventEmitter<Record<number, string>>();
  @Output() observacoesChange = new EventEmitter<Record<number, string>>();

  get coletados(): number {
    return this.pontosColetados.size;
  }

  get total(): number {
    return this.pontos.length;
  }

  isColetado(id: number): boolean {
    return this.pontosColetados.has(id);
  }

  temFoto(id: number): boolean {
    return !!this.fotosPonto[id];
  }

  observacaoDe(id: number): string {
    return this.observacoes[id] || '';
  }

  @ViewChild('fotoInput') fotoInput!: ElementRef<HTMLInputElement>;
  private pontoDaFoto = 0;

  /** Abre a câmera (ou a galeria no desktop) para fotografar a caçamba do ponto. */
  capturarFoto(id: number) {
    this.pontoDaFoto = id;
    this.fotoInput.nativeElement.click();
  }

  async onFotoSelecionada(event: Event) {
    const input = event.target as HTMLInputElement;
    const arquivo = input.files?.[0];
    input.value = '';
    if (!arquivo || !arquivo.type.startsWith('image/')) return;
    try {
      const foto = await redimensionar(arquivo, 480, 0.6);
      this.fotosPontoChange.emit({ ...this.fotosPonto, [this.pontoDaFoto]: foto });
    } catch {
      // imagem ilegível: o motorista pode tentar outra
    }
  }

  onObservacaoChange(id: number, valor: string) {
    this.observacoesChange.emit({ ...this.observacoes, [id]: valor });
  }

  marcarColetado(id: number) {
    const next = new Set(this.pontosColetados);
    if (next.has(id)) {
      next.delete(id);
    } else {
      next.add(id);
    }
    this.pontosColetadosChange.emit(next);
  }
}
