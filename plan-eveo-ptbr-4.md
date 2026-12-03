# Plano — T4: ajuste de glossário (Highlight → Realçar)

**Task:** eve-o-psy-20261202-ptbr-4 · **Projeto:** eve-o-psy · Decisão do mantenedor em 03/12 (T4 de glossário): manter todos os termos como traduzidos, **exceto** o conceito de *Highlight* (realce do cliente ativo), que hoje usa "Destacar" e conflita com *Spotlight* ("Destaque").

## Itens

1. Nas resx pt-BR (`Resources.pt-BR.resx` do Presentation e qualquer outra), trocar o verbo do conceito *highlight*: "Destacar cliente ativo" → **"Realçar cliente ativo"**. Verificar ocorrências irmãs do mesmo conceito (ex.: título/tooltip da cor de realce) e aplicar "Realçar/Realce" neles.
2. **Manter** "Destaque" onde o conceito é *Spotlight* (aba, lista, "cliente em destaque") — NÃO tocar.
3. Atualizar o `LanguageTests` (ou teste de idioma existente) para travar a decisão: pt-BR contém "Realçar cliente ativo" e não contém "Destacar cliente ativo".

## Fora do escopo

- Qualquer outro termo (o restante do glossário foi aprovado como está).

## Aceite

1. `./scripts/gate.sh` sai 0.
2. Grep: nenhum "Destacar" em resx pt-BR (só "Realçar" para highlight e "Destaque" para spotlight).
3. Teste de idioma atualizado e passando.

## Restrições

- NÃO tocar em `.csproj`, `.sln`, `.github/`, `scripts/`. NÃO alterar traduções além do conceito highlight.
- Branch `agent/<task-id>`, PR no GitHub.
