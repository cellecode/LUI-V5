import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../../environments/environment';
import { DadosEmpresa } from '../models';
import { ToastService } from '../ui/toast.service';
import { mensagemDeErro } from './erros';

/** 12345678000190 → 12.345.678/0001-90 */
export function formatarCnpj(cnpj: string): string {
  const d = cnpj.replace(/\D/g, '').slice(0, 14);
  return d
    .replace(/^(\d{2})(\d)/, '$1.$2')
    .replace(/^(\d{2})\.(\d{3})(\d)/, '$1.$2.$3')
    .replace(/\.(\d{3})(\d)/, '.$1/$2')
    .replace(/(\d{4})(\d)/, '$1-$2');
}

/** Linhas de identificação da empresa para o cabeçalho dos documentos (vazio = não cadastrada). */
export function linhasEmpresa(e: DadosEmpresa | null): string[] {
  if (!e?.nome) return [];
  return [
    e.nome,
    e.cnpj ? `CNPJ ${formatarCnpj(e.cnpj)}` : '',
    e.endereco,
    [e.telefone, e.email].filter(Boolean).join(' · '),
  ].filter(Boolean);
}

/** Cabeçalho com os dados da empresa para os arquivos CSV. */
export function cabecalhoCsvEmpresa(e: DadosEmpresa | null): string {
  const linhas = linhasEmpresa(e);
  return linhas.length ? linhas.join('\r\n') + '\r\n\r\n' : '';
}

/**
 * Dados da empresa (nome, CNPJ, logo…). O administrador edita; todos os perfis leem,
 * porque eles aparecem em todos os documentos que podem ser baixados.
 */
@Injectable({ providedIn: 'root' })
export class EmpresaService {
  private readonly http = inject(HttpClient);
  private readonly toast = inject(ToastService);
  private readonly url = `${environment.apiUrl}/empresa`;

  readonly dados = signal<DadosEmpresa | null>(null);

  /** Carrega uma vez (ou de novo com `forcar`). */
  async carregar(forcar = false): Promise<DadosEmpresa | null> {
    if (this.dados() && !forcar) return this.dados();
    try {
      this.dados.set(await firstValueFrom(this.http.get<DadosEmpresa>(this.url)));
    } catch {
      // Sem os dados da empresa os documentos saem só com a marca LUI.
    }
    return this.dados();
  }

  async salvar(
    dados: Partial<DadosEmpresa>,
    sucesso = 'Dados da empresa salvos.',
  ): Promise<DadosEmpresa> {
    try {
      const e = await firstValueFrom(this.http.patch<DadosEmpresa>(this.url, dados));
      this.dados.set(e);
      this.toast.sucesso(sucesso);
      return e;
    } catch (e) {
      this.toast.erro(mensagemDeErro(e));
      throw e;
    }
  }
}
