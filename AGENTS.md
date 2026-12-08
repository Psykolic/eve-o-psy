# AGENTS.md — regras para agentes no EVE-O Preview

Produto: EVE-O Preview (WinForms, .NET 8, GPL-3.0). Idioma de resposta: pt-BR.

## Build e verificação

```bash
./scripts/gate.sh    # restore + build Release + testes de núcleo — contrato único
```

CI canônica: `.forgejo/workflows/ci.yml` no Forgejo (`ess-linux` gate + pacote;
`ess-windows` build + testes). O GitHub é espelho público; o
`.github/workflows` antigo não é a esteira.

## Regras duras

1. **Branch + PR + CI verde + merge.** Nunca `push` direto em `main`.
2. **Nada de segredo** em código, commit, log ou issue. Aponte o caminho, nunca o valor.
3. NÃO editar sem issue específica: `*.csproj`, `*.sln`, `Directory.Build.*`,
   `global.json`, `nuget.config`, `.github/`, `.forgejo/` (CI), `scripts/`.
4. **Release** (tag, binário, publicação) só com autorização explícita do mantenedor.
5. O app **cumpre o propósito**: funcionalidade nova exige decisão do mantenedor
   (documentada na issue/plano). Melhoria com dor medida; depois, cosmético.
6. Config do app: gravação atômica (`.tmp` + replace), versão anterior em `.bak`.
   Não quebrar esse contrato.
7. Não abrir janelas nem rodar o app na máquina do mantenedor sem pedido expresso.

## Estilo

- Seguir o estilo do arquivo que está sendo tocado (nomeação, organização).
- Strings de UI novas: usar `Properties/Resources.resx` (ver plano de localização
  pt-BR em andamento) — não deixar string hardcoded quando houver recurso.
- Testes: núcleo em `EveO.Core.Tests` (rodam no gate); desktop em `EveO.Tests`.
