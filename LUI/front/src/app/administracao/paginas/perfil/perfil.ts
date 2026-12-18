import { ChangeDetectionStrategy, Component, effect, inject, signal } from '@angular/core';
import {
  AbstractControl,
  NonNullableFormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { AuthService } from '../../../core/auth/auth.service';
import { EmpresaService, formatarCnpj } from '../../../core/data/empresa.service';
import { PerfilService } from '../../../core/data/perfil.service';
import { ConfirmacaoService } from '../../../core/ui/confirmacao.service';
import { ToastService } from '../../../core/ui/toast.service';
import { Anexo } from '../../../shared/ui/anexo';
import { Avatar } from '../../../shared/ui/avatar';
import { redimensionar } from '../../../shared/util/imagem';
import { CabecalhoPagina } from '../../../shared/ui/cabecalho-pagina';
import { Icone } from '../../../icones';

const TAMANHO_MAX_BYTES = 5 * 1024 * 1024;

function senhasIguais(grupo: AbstractControl): ValidationErrors | null {
  const nova = grupo.get('novaSenha')?.value as string | undefined;
  const confirmar = grupo.get('confirmar')?.value as string | undefined;
  return nova && confirmar && nova !== confirmar ? { diferentes: true } : null;
}

/** Mesma regra da API: confere os dígitos verificadores. */
function cnpjValidator(c: AbstractControl): ValidationErrors | null {
  const d = String(c.value ?? '').replace(/\D/g, '');
  if (!d) return null;
  if (d.length !== 14 || /^(\d)\1{13}$/.test(d)) return { cnpj: true };
  const dv = (base: string) => {
    const pesos =
      base.length === 12
        ? [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2]
        : [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    const r = pesos.reduce((s, p, i) => s + p * +base[i], 0) % 11;
    return r < 2 ? 0 : 11 - r;
  };
  const d1 = dv(d.slice(0, 12));
  const d2 = dv(d.slice(0, 12) + d1);
  return d.endsWith(`${d1}${d2}`) ? null : { cnpj: true };
}

/**
 * Perfil do administrador, com a mesma paleta e o mesmo visual dos perfis do tráfego e do
 * motorista: dados pessoais (sem conquistas)
 * e dados da empresa, que saem no cabeçalho de todos os documentos baixados.
 */
@Component({
  selector: 'lui-perfil-admin',
  imports: [ReactiveFormsModule, Anexo, Avatar, CabecalhoPagina, Icone],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './perfil.html',
})
export class PerfilAdministracao {
  protected readonly auth = inject(AuthService);
  protected readonly empresa = inject(EmpresaService);
  private readonly perfil = inject(PerfilService);
  private readonly toast = inject(ToastService);
  private readonly confirmacao = inject(ConfirmacaoService);
  private readonly fb = inject(NonNullableFormBuilder);

  protected readonly formatarCnpj = formatarCnpj;

  // ─── Dados pessoais ───
  protected readonly formNome = this.fb.group({
    nome: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(80)]],
  });
  protected readonly formSenha = this.fb.group(
    {
      senhaAtual: ['', Validators.required],
      novaSenha: ['', [Validators.required, Validators.minLength(6)]],
      confirmar: ['', Validators.required],
    },
    { validators: senhasIguais },
  );
  protected readonly salvandoNome = signal(false);
  protected readonly salvandoSenha = signal(false);
  protected readonly enviandoFoto = signal(false);
  protected readonly mostrarSenhas = signal(false);
  protected readonly dadosAbertos = signal(false);

  // ─── Empresa ───
  protected readonly formEmpresa = this.fb.group({
    nome: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(120)]],
    cnpj: ['', [Validators.required, cnpjValidator]],
    endereco: ['', Validators.maxLength(160)],
    telefone: ['', Validators.maxLength(30)],
    email: ['', [Validators.email, Validators.maxLength(120)]],
  });
  protected readonly salvandoEmpresa = signal(false);
  protected readonly enviandoLogo = signal(false);

  constructor() {
    effect(() => {
      const nome = this.auth.usuario()?.nome ?? '';
      if (!this.formNome.dirty) this.formNome.reset({ nome });
    });
    void this.empresa.carregar(true).then((e) => {
      if (e && !this.formEmpresa.dirty)
        this.formEmpresa.reset({
          nome: e.nome,
          cnpj: formatarCnpj(e.cnpj),
          endereco: e.endereco,
          telefone: e.telefone,
          email: e.email,
        });
    });
  }

  // ─── Dados pessoais ───
  protected async salvarNome(): Promise<void> {
    if (this.formNome.invalid) {
      this.formNome.markAllAsTouched();
      return;
    }
    this.salvandoNome.set(true);
    try {
      const u = await this.perfil.atualizar(
        { nome: this.formNome.getRawValue().nome.trim() },
        'Nome atualizado.',
      );
      this.formNome.reset({ nome: u.nome });
    } catch {
      // toast exibido pelo serviço
    } finally {
      this.salvandoNome.set(false);
    }
  }

  protected async alterarSenha(): Promise<void> {
    if (this.formSenha.invalid) {
      this.formSenha.markAllAsTouched();
      return;
    }
    const { senhaAtual, novaSenha } = this.formSenha.getRawValue();
    this.salvandoSenha.set(true);
    try {
      await this.perfil.alterarSenha(senhaAtual, novaSenha);
      this.formSenha.reset();
    } catch {
      // toast exibido pelo serviço
    } finally {
      this.salvandoSenha.set(false);
    }
  }

  protected erroSenha(campo: 'senhaAtual' | 'novaSenha' | 'confirmar'): boolean {
    const c = this.formSenha.controls[campo];
    return c.invalid && c.touched;
  }

  protected async escolherFoto(evento: Event): Promise<void> {
    const arquivo = this.arquivoDe(evento);
    if (!arquivo) return;
    this.enviandoFoto.set(true);
    try {
      const foto = await redimensionar(arquivo);
      await this.perfil.atualizar({ foto }, 'Foto atualizada.');
    } catch (e) {
      if (e instanceof Error && (e.message === 'imagem' || e.message === 'canvas'))
        this.toast.erro('Não foi possível ler a imagem.');
    } finally {
      this.enviandoFoto.set(false);
    }
  }

  protected async removerFoto(): Promise<void> {
    const ok = await this.confirmacao.perguntar({
      titulo: 'Remover foto?',
      mensagem: 'Suas iniciais serão exibidas no lugar da foto.',
      confirmar: 'Remover',
      perigo: true,
    });
    if (!ok) return;
    this.enviandoFoto.set(true);
    await this.perfil.atualizar({ foto: null }, 'Foto removida.').catch(() => undefined);
    this.enviandoFoto.set(false);
  }

  protected async sair(): Promise<void> {
    const ok = await this.confirmacao.perguntar({
      titulo: 'Sair da conta?',
      mensagem: 'Você precisará informar matrícula e senha para entrar novamente.',
      confirmar: 'Sair',
      perigo: true,
    });
    if (ok) await this.auth.logout();
  }

  // ─── Empresa ───
  /** Aplica a máscara 00.000.000/0000-00 enquanto digita. */
  protected mascararCnpj(evento: Event): void {
    const input = evento.target as HTMLInputElement;
    const formatado = formatarCnpj(input.value);
    if (formatado !== input.value) {
      input.value = formatado;
      this.formEmpresa.controls.cnpj.setValue(formatado);
    }
  }

  protected erroEmpresa(campo: 'nome' | 'cnpj' | 'email'): boolean {
    const c = this.formEmpresa.controls[campo];
    return c.invalid && c.touched;
  }

  protected async salvarEmpresa(): Promise<void> {
    if (this.formEmpresa.invalid) {
      this.formEmpresa.markAllAsTouched();
      return;
    }
    const v = this.formEmpresa.getRawValue();
    this.salvandoEmpresa.set(true);
    try {
      const e = await this.empresa.salvar({
        nome: v.nome.trim(),
        cnpj: v.cnpj.replace(/\D/g, ''),
        endereco: v.endereco.trim(),
        telefone: v.telefone.trim(),
        email: v.email.trim(),
      });
      this.formEmpresa.reset({
        nome: e.nome,
        cnpj: formatarCnpj(e.cnpj),
        endereco: e.endereco,
        telefone: e.telefone,
        email: e.email,
      });
    } catch {
      // toast exibido pelo serviço
    } finally {
      this.salvandoEmpresa.set(false);
    }
  }

  protected async escolherLogo(evento: Event): Promise<void> {
    const arquivo = this.arquivoDe(evento);
    if (!arquivo) return;
    if (!this.empresa.dados()?.nome) {
      this.toast.erro('Salve o nome e o CNPJ da empresa antes de enviar a logo.');
      return;
    }
    this.enviandoLogo.set(true);
    try {
      // PNG mantém o fundo transparente da logo.
      const logo = await redimensionar(arquivo, 400, 0.92, 'image/png');
      await this.empresa.salvar({ logo }, 'Logo atualizada.');
    } catch (e) {
      if (e instanceof Error && (e.message === 'imagem' || e.message === 'canvas'))
        this.toast.erro('Não foi possível ler a imagem.');
    } finally {
      this.enviandoLogo.set(false);
    }
  }

  protected async removerLogo(): Promise<void> {
    const ok = await this.confirmacao.perguntar({
      titulo: 'Remover a logo?',
      mensagem: 'Os documentos passam a mostrar só o nome e o CNPJ da empresa.',
      confirmar: 'Remover',
      perigo: true,
    });
    if (!ok) return;
    this.enviandoLogo.set(true);
    await this.empresa.salvar({ logo: null }, 'Logo removida.').catch(() => undefined);
    this.enviandoLogo.set(false);
  }

  private arquivoDe(evento: Event): File | null {
    const input = evento.target as HTMLInputElement;
    const arquivo = input.files?.[0] ?? null;
    input.value = '';
    if (!arquivo) return null;
    if (!arquivo.type.startsWith('image/')) {
      this.toast.erro('Escolha um arquivo de imagem (JPG, PNG ou WEBP).');
      return null;
    }
    if (arquivo.size > TAMANHO_MAX_BYTES) {
      this.toast.erro('A imagem deve ter no máximo 5 MB.');
      return null;
    }
    return arquivo;
  }
}
