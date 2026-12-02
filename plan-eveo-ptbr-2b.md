# Plano — Localização pt-BR (tarefa 2b: fechamento do escopo da T2)

**Task:** eve-o-psy-20261202-ptbr-2b · **Projeto:** eve-o-psy · **Revisão da T2 (merged `2b94e10`)**: o aceite do núcleo passou, mas **as views de thumbnail não foram tocadas** e a varredura de MessageBox ficou incompleta. Esta tarefa fecha o restante. Reusar a infra de T1/T2 (`AppLanguage`, `AppStrings`, satélites resx) — nada novo de infraestrutura.

## Itens

1. **ThumbnailView / StaticThumbnailView / LiveThumbnailView / ThumbnailOverlay / StaticThumbnailImage**: textos fixos de UI para recursos com pt-BR (labels por cliente = dados do usuário, intocados).
2. **Varredura de literais**: em `src/EveO.Presentation` e `src/Eve-O-Preview` (exceto Designer auto-gerado onde `Localizable=false`), `MessageBox.Show("...")` e diálogos com texto hardcoded movem para recursos + pt-BR. Exceção aceitável: strings de log/diagnóstico técnico (não são UI).
3. **CycleGroupDialog** (diálogo de grupos de ciclo): aparece na lista de arquivos da T2 mas sem satélite próprio — garantir que todas as suas strings de UI saem de recursos com pt-BR.

## Fora do escopo

- Spotlight (T3) · glossário com o mantenedor (T4) · docs.

## Aceite

1. `./scripts/gate.sh` sai 0.
2. Os 5 arquivos de view de thumbnail citados não contêm mais literal de UI (strings via recursos) — exceto dados de usuário.
3. Nenhuma tradução alterada das T1/T2 (só adições).
4. Teste de roundtrip do config continua passando (não mexer no que não precisa).

## Restrições

- NÃO tocar em: `.csproj`, `.sln`, `Directory.Build.*`, `global.json`, `nuget.config`, `.github/`, `scripts/`.
- NÃO mudar comportamento além do idioma; gravação atômica do config intocada.
- Branch `agent/<task-id>`, PR no GitHub, corpo lista o que entrou.
