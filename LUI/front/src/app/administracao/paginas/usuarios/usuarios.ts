import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { LucideCircleCheck, LucidePlus, LucideUsers, LucideX } from '@lucide/angular';
import { SetorFuncionario } from '../../../core/models';
import { AdministracaoService } from '../../administracao.service';
import { ROTULO_SETOR, SETORES } from '../../dados-admin';
import { CabecalhoSecao } from '../../ui/cabecalho-secao';
import { LuiBadge, LuiButton, LuiInput, LuiLabel } from '../../ui/ui';

type CampoFuncionario = 'nome' | 'matricula' | 'cpf';

const FORM_VAZIO = { nome: '', matricula: '', cpf: '', setor: '' as SetorFuncionario | '' };

@Component({
  selector: 'lui-usuarios',
  imports: [
    CabecalhoSecao,
    LuiBadge,
    LuiButton,
    LuiInput,
    LuiLabel,
    LucideCircleCheck,
    LucidePlus,
    LucideUsers,
    LucideX,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './usuarios.html',
})
export class Usuarios {
  protected readonly admin = inject(AdministracaoService);

  protected readonly setores = SETORES;
  protected readonly rotuloSetor = ROTULO_SETOR;
  protected readonly campos: { chave: CampoFuncionario; rotulo: string; dica: string }[] = [
    { chave: 'nome', rotulo: 'Nome completo', dica: 'Digite o nome completo do funcionário' },
    { chave: 'matricula', rotulo: 'Matrícula', dica: 'Matrícula usada no login' },
    { chave: 'cpf', rotulo: 'CPF', dica: 'Somente números (11 dígitos)' },
  ];

  protected readonly mostrarForm = signal(false);
  protected readonly salvando = signal(false);
  protected readonly form = signal({ ...FORM_VAZIO });
  protected readonly ativos = computed(() => this.admin.funcionarios().filter((f) => f.ativo).length);

  constructor() {
    this.admin.carregarFuncionarios();
  }

  protected alternarForm(): void {
    this.mostrarForm.update((valor) => !valor);
  }

  protected definirCampo(chave: CampoFuncionario, evento: Event): void {
    const valor = (evento.target as HTMLInputElement).value;
    this.form.update((atual) => ({ ...atual, [chave]: valor }));
  }

  protected definirSetor(setor: SetorFuncionario): void {
    this.form.update((atual) => ({ ...atual, setor }));
  }

  protected async salvar(): Promise<void> {
    const { nome, matricula, cpf, setor } = this.form();
    if (!nome.trim() || !matricula.trim() || !cpf.trim() || !setor || this.salvando()) return;
    this.salvando.set(true);
    const ok = await this.admin.adicionarFuncionario({
      nome: nome.trim(),
      matricula: matricula.trim(),
      cpf: cpf.replace(/\D/g, ''),
      setor,
    });
    this.salvando.set(false);
    if (!ok) return;
    this.form.set({ ...FORM_VAZIO });
    this.mostrarForm.set(false);
  }
}
