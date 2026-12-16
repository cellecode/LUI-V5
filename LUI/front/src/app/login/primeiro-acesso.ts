import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { LucideEye, LucideEyeOff } from '@lucide/angular';
import { rotaInicial } from '../core/auth/auth.guards';
import { AuthService } from '../core/auth/auth.service';
import { mensagemDeErro } from '../core/data/erros';
import { PerfilService } from '../core/data/perfil.service';

/** As duas senhas novas precisam ser iguais. */
function senhasIguais(grupo: AbstractControl): ValidationErrors | null {
  const nova = grupo.get('novaSenha')?.value as string;
  const confirmar = grupo.get('confirmar')?.value as string;
  return nova === confirmar ? null : { diferentes: true };
}

/**
 * Primeiro acesso: a senha provisória é o CPF. Antes de usar o app, a pessoa escolhe
 * a própria senha (8 a 128 caracteres, qualquer caractere). Visual do login do app.
 */
@Component({
  selector: 'app-primeiro-acesso',
  standalone: true,
  imports: [ReactiveFormsModule, LucideEye, LucideEyeOff],
  templateUrl: './primeiro-acesso.html',
  styleUrl: './login.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PrimeiroAcesso {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly perfis = inject(PerfilService);
  private readonly router = inject(Router);

  readonly mostrar = signal(false);
  readonly salvando = signal(false);
  readonly erro = signal<string | null>(null);
  readonly nome = computed(() => this.auth.usuario()?.nome.split(' ')[0] ?? '');

  readonly form = this.fb.nonNullable.group(
    {
      senhaAtual: ['', Validators.required],
      novaSenha: ['', [Validators.required, Validators.minLength(8), Validators.maxLength(128)]],
      confirmar: ['', Validators.required],
    },
    { validators: senhasIguais },
  );

  alternarVisibilidade(): void {
    this.mostrar.update((v) => !v);
  }

  async salvar(): Promise<void> {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.salvando.set(true);
    this.erro.set(null);
    const { senhaAtual, novaSenha } = this.form.getRawValue();
    try {
      await this.perfis.alterarSenha(senhaAtual, novaSenha);
      await this.router.navigateByUrl(rotaInicial(this.auth.perfil()));
    } catch (e) {
      this.erro.set(mensagemDeErro(e, 'Não foi possível salvar a nova senha.'));
    } finally {
      this.salvando.set(false);
    }
  }

  sair(): void {
    void this.auth.logout();
  }
}
