import { LinhaEscala } from '../models';
import { ehMinhaLinha } from './minha-escala.service';

const linha = (condutorId: number | null, condutor: string): LinhaEscala => ({
  fiscal: '',
  condutorId,
  condutor,
  placa: 'ABC-1234',
  tipoVeiculo: 'Truck 12t',
  setor: '',
  destinacao: '',
  saida: '06:00',
  chegada: '12:00',
  peso1: null,
  peso2: null,
});

describe('ehMinhaLinha', () => {
  it('liga pela chave: o nome do motorista pode mudar sem perder a escala', () => {
    expect(ehMinhaLinha(linha(7, 'Nome Antigo'), '7', 'Nome Novo')).toBe(true);
    // A API devolve o id do usuário como número.
    expect(ehMinhaLinha(linha(7, 'Nome Antigo'), 7, 'Nome Novo')).toBe(true);
  });

  it('com chave, outro motorista de mesmo nome não pega a linha', () => {
    expect(ehMinhaLinha(linha(7, 'José Silva'), '8', 'José Silva')).toBe(false);
  });

  it('linha antiga sem chave ainda compara pelo nome', () => {
    expect(ehMinhaLinha(linha(null, 'JOSE SILVA'), '8', 'José Silva')).toBe(true);
    expect(ehMinhaLinha(linha(null, 'Kelvin'), '8', 'José Silva')).toBe(false);
  });
});
