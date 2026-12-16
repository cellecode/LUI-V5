import { cabecalhoCsvEmpresa } from '../../core/data/empresa.service';
import { DadosEmpresa, Viagem } from '../../core/models';
import { baixarArquivo, montarCsv } from '../util/arquivos';

const dataHora = (iso: string) =>
  new Date(iso).toLocaleString('pt-BR', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  });

function duracao(v: Viagem): string {
  const min = Math.round((new Date(v.fim).getTime() - new Date(v.inicio).getTime()) / 60000);
  return `${Math.floor(min / 60)}h${String(min % 60).padStart(2, '0')}`;
}

export function duracaoViagem(v: Viagem): string {
  return duracao(v);
}

const CABECALHO = [
  'Motorista',
  'Placa',
  'Tipo',
  'Rota',
  'Equipe da coleta',
  'Local de encerramento',
  'Início',
  'Fim',
  'Duração',
  'Distância (km)',
  'Peso coletado (kg)',
  'Observações',
];

const linha = (v: Viagem) => [
  v.motorista,
  v.placa,
  v.tipoVeiculo,
  v.rota,
  (v.agentes ?? []).join('; '),
  v.local,
  dataHora(v.inicio),
  dataHora(v.fim),
  duracao(v),
  v.distanciaKm,
  v.pesoColetadoKg,
  v.observacoes,
];

export function exportarViagens(lista: Viagem[], empresa: DadosEmpresa | null = null): void {
  const hoje = new Date().toISOString().slice(0, 10);
  baixarArquivo(
    `historico-viagens-${hoje}.csv`,
    cabecalhoCsvEmpresa(empresa) + montarCsv(CABECALHO, lista.map(linha)),
  );
}

export function textoCompartilhamento(v: Viagem): string {
  return `Viagem ${v.placa} — ${v.motorista}, rota ${v.rota}, ${dataHora(v.inicio)} a ${dataHora(v.fim)} (${v.distanciaKm} km).`;
}
