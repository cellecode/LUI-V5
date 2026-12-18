import { TestBed } from '@angular/core/testing';
import { PESO_MAXIMO_KG, pesoValido } from '../../../../core/data/jornada.service';
import { EtapaChecklistRetorno } from './etapa-checklist-retorno.component';

describe('peso coletado no checklist de retorno', () => {
  it('pesoValido: maior que zero e dentro do limite', () => {
    expect(pesoValido(8540)).toBe(true);
    expect(pesoValido(PESO_MAXIMO_KG)).toBe(true);
    for (const v of [0, -1, PESO_MAXIMO_KG + 1, Number.NaN, null, undefined])
      expect(pesoValido(v)).toBe(false);
  });

  it('o campo aceita só dígitos e avisa o peso em toneladas', async () => {
    const fixture = TestBed.createComponent(EtapaChecklistRetorno);
    const emitidos: (number | null)[] = [];
    fixture.componentInstance.pesoColetadoKgChange.subscribe((v) => {
      emitidos.push(v);
      fixture.componentInstance.pesoColetadoKg = v;
    });
    fixture.detectChanges();

    const campo: HTMLInputElement = fixture.nativeElement.querySelector('#peso-coletado');
    campo.value = '8.540 kg';
    campo.dispatchEvent(new Event('input'));
    fixture.detectChanges();

    expect(campo.value).toBe('8540');
    expect(emitidos.at(-1)).toBe(8540);
    expect(fixture.nativeElement.querySelector('#peso-status').textContent).toContain(
      '8,54 toneladas',
    );

    campo.value = '';
    campo.dispatchEvent(new Event('input'));
    expect(emitidos.at(-1)).toBeNull();
  });
});
