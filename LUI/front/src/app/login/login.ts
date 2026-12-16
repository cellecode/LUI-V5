import { ChangeDetectionStrategy, Component, inject, input, signal } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { LucideEye, LucideEyeOff, LucideShield } from '@lucide/angular';
import { NgOptimizedImage } from '@angular/common';
import { rotaInicial } from '../core/auth/auth.guards';
import { AuthService } from '../core/auth/auth.service';
import { mensagemDeErro } from '../core/data/erros';
import { TermosModal } from '../motorista/componentes/termos-modal/termos-modal';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, LucideEye, LucideEyeOff, LucideShield, NgOptimizedImage, TermosModal],
  templateUrl: './login.html',
  styleUrl: './login.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Login {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  /** Rota que o usuário tentou acessar antes do login (?retorno=). */
  readonly retorno = input<string>();

  // Estado de UI que não pertence ao form
  readonly showPassword = signal(false);
  readonly loading = signal(false);
  readonly showTerms = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    matricula: ['', Validators.required],
    senha: ['', Validators.required],
    lembrar: [false],
    privacidade: [false, Validators.requiredTrue],
  });

  togglePasswordVisibility(): void {
    this.showPassword.update(v => !v);
  }

  openTerms(): void {
    this.showTerms.set(true);
  }

  closeTerms(): void {
    this.showTerms.set(false);
  }

  async onSubmit(): Promise<void> {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.errorMessage.set(null);

    const { matricula, senha, lembrar } = this.form.getRawValue();

    try {
      const usuario = await this.authService.login(
        { matricula: matricula.trim(), senha },
        lembrar,
      );
      const destino = this.retorno();
      await this.router.navigateByUrl(
        destino && destino.startsWith('/') && !destino.startsWith('//')
          ? destino
          : rotaInicial(usuario.perfil),
      );
    } catch (e) {
      this.errorMessage.set(mensagemDeErro(e, 'Não foi possível autenticar. Tente novamente.'));
    } finally {
      this.loading.set(false);
    }
  }
}
