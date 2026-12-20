import { ChangeDetectionStrategy, Component, input } from '@angular/core';

/** Cabeçalho de cada tela (o `SectionHead` do original); o botão de ação entra por projeção. */
@Component({
  selector: 'lui-cabecalho-secao',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="admin-section-head">
      <!-- Folhagem do modelo do Figma: só aparece no tema claro (ver administracao.css). -->
      <svg
        class="admin-section-folhagem"
        aria-hidden="true"
        viewBox="0 0 466 245"
        fill="none"
        preserveAspectRatio="xMaxYMax meet"
      >
        <circle cx="323" cy="122" r="91" fill="#e5ebaf" />
        <circle
          cx="323"
          cy="122"
          r="103"
          stroke="currentColor"
          stroke-opacity=".51"
          stroke-dasharray="2 5"
        />
        <g stroke="currentColor" stroke-opacity=".74" stroke-width="1.15">
          <path
            d="M326 251Q278 160 187 61 M304 248Q363 218 435 116 M249 245Q225 118 79 163 M318 225Q357 165 398 118 M275 170 173 111 M258 145Q291 104 310 41 M143 145 76 209"
          />
          @for (folha of folhas; track folha; let i = $index) {
            <path [attr.d]="folha" [attr.fill]="coresFolhas[i % 4]" fill-opacity=".87" />
          }
          <path
            d="M316 224 241 96m77 129 81-109m-124 54-102-59m85 34 51-106m-90 68-78-63m72 55 10-85m133 196-17-76m48 36 58-65m-272 38-89-17m59 19-72 70m34-60-64 17"
          />
        </g>
        <g fill="#677d51">
          <circle cx="127" cy="79" r="2" />
          <circle cx="412" cy="45" r="2.5" />
          <circle cx="434" cy="199" r="2" />
          <circle cx="101" cy="109" r="1.5" />
        </g>
      </svg>
      <div>
        <p class="admin-eyebrow">{{ eyebrow() }}</p>
        <h1 class="admin-section-title">{{ titulo() }}</h1>
        <p class="admin-section-copy">{{ texto() }}</p>
      </div>
      <ng-content />
    </div>
  `,
  host: { style: 'display: contents' },
})
export class CabecalhoSecao {
  readonly eyebrow = input.required<string>();
  readonly titulo = input.required<string>();
  readonly texto = input.required<string>();

  protected readonly coresFolhas = ['#8f9e69', '#b4c58f', '#d9e4b1', '#a2b681'];
  protected readonly folhas = [
    'M316 224Q220 175 231 80Q301 99 316 224Z',
    'M318 225Q319 124 413 104Q402 200 318 225Z',
    'M275 170Q186 158 152 95Q231 91 275 170Z',
    'M258 145Q248 53 315 21Q335 91 258 145Z',
    'M219 107Q155 91 123 32Q191 31 219 107Z',
    'M213 99Q191 33 221 1Q257 39 213 99Z',
    'M356 210Q355 156 338 121Q311 150 356 210Z',
    'M387 170Q397 110 454 91Q448 147 387 170Z',
    'M173 143Q100 161 62 123Q124 97 173 143Z',
    'M143 145Q128 214 57 228Q72 173 143 145Z',
    'M105 155Q56 151 26 172Q63 196 105 155Z',
  ];
}
