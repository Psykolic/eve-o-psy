# Plano — Localização pt-BR do EVE-O Preview (tarefa 2 de N)

**Task:** eve-o-psy-20261202-ptbr-2 · **Projeto:** eve-o-psy · Continuação direta da T1 (merged como `b83cae5`) — reusar a infra criada lá (`AppLanguage`, `AppStrings`), sem refazer.

## Objetivo desta tarefa

Cobrir a **área de configurações do MainForm** (abas General/Grupos etc.), o **toggle de idioma visível ao usuário**, os **MessageBox restantes** e as **views de thumbnail**. Não é a tradução de tudo (T3/T4 ficam).

## Itens

1. **Toggle de idioma na UI**: controle no grupo General das configurações (`Idioma/Language`, valores en-US/pt-BR), persistido pela config existente, lendo/escrevendo via `AppLanguage`/`Language` da T1. Efeito no próximo início do app — o próprio UI avisa "reinicie para aplicar" (texto traduzido).
2. **Strings restantes do `MainForm.cs`**: todo `MessageBox.Show(...)` com texto hardcoded passa para recursos (`AppStrings` ou resx do form, o que já estiver em uso no arquivo) — en-US base + pt-BR.
3. **Abas/painéis de configuração do MainForm**: labels de campos, botões, tooltips e títulos de grupo (General, Grupos de ciclo, Refresh etc.) para pt-BR nos resx.
4. **Views de thumbnail**: textos fixos de UI em `ThumbnailView`/`ThumbnailOverlay` (não confundir com *labels por cliente*, que são dados do usuário e NÃO devem ser traducidos/alterados).

## Fora do escopo

- `Spotlight` e janelas especiais (T3) · revisão de glossário com o mantenedor (T4) · docs/README.

## Aceite (o gate valida)

1. `./scripts/gate.sh` sai 0.
2. Teste novo (ou extensão do `LanguageTests`): o `AppLanguage`/config expõe idioma selecionável e persiste ida-e-volta (en-US → pt-BR → en-US) sem perder outros campos do config (o roundtrip do config é testado no repo — não quebrá-lo).
3. `grep`-equivalente: nenhum `MessageBox.Show("` com literal em `MainForm.cs` (strings via recursos).
4. Os satélites `.pt-BR.resx` novos têm traduções reais (não placeholder, não duplicatas do en-US).

## Restrições

- NÃO tocar em: `.csproj`, `.sln`, `Directory.Build.*`, `global.json`, `nuget.config`, `.github/`, `scripts/`.
- NÃO mudar comportamento além do idioma e do toggle. A gravação atômica do config (`.tmp` + `.bak`) é contrato — intocada.
- NÃO traduzir/alterar os *labels por cliente* (dados do usuário).
- Commits: branch `agent/<task-id>`, PR no GitHub. Corpo do PR lista o que entrou.
