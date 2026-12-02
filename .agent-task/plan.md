# Plano — Localização pt-BR do EVE-O Preview (tarefa 1 de N)

**Task:** eve-o-psy-20261202-ptbr-1 · **Projeto:** eve-o-psy · **Autorizada pelo mantenedor em 02/12** (diretriz de 22/11: funcionalidade nova exige decisão explícita do mantenedor — dada).

## Objetivo desta tarefa

Criar a **infraestrutura de localização** e aplicar pt-BR na **primeira leva** de superfícies de UI. Não é a tradução total do app.

## Decisões de projeto

1. Mecanismo: assemblies satélite do WinForms — arquivos `.pt-BR.resx` ao lado dos `.resx` existentes + `CurrentUICulture` definida antes da criação do MainForm. Zero dependência nova.
2. Config: nova chave `Language` no arquivo de configuração (valores `"en-US"` padrão | `"pt-BR"`). Valor inválido/ausente → `en-US` silenciosamente (o padrão do app para config inválida é resetar com aviso; aqui o campo é simples: ignora inválido e usa padrão).
3. A cultura aplica-se a UI (CurrentUICulture). CurrentCulture (formatos numéricos/data) **não** muda — evitar efeitos colaterais.
4. Inglês permanece fallback natural (resx base). Nenhuma string deve sumir em nenhum idioma.

## Escopo desta tarefa (primeira leva)

- `MainForm` (janela principal: menus, títulos, labels)
- `AboutBox` (sobre)
- Mensagens de `ExceptionHandler` (diálogos de erro comuns) via `Resources.resx` (mover strings hardcoded para recursos, pt-BR incluído)

**Fora do escopo** (tarefas futuras): ThumbnailView/Overlay, Settings avançado, Spotlight, demais diálogos.

## Aceite (o gate valida)

1. `./scripts/gate.sh` sai 0 (restore + build Release + testes de núcleo).
2. **Teste novo**: com `Language = "pt-BR"`, o ResourceManager retorna a string pt-BR de uma chave conhecida; com `en-US` (ou ausente), retorna a inglesa.
3. **Teste novo**: config com `Language` inválido carrega em `en-US` sem exceção.
4. Persistência: fechar/abrir mantém `Language` (a gravação do config é atômica — padrão do repo, não alterar).
5. `MainForm.resx` e `AboutBox.resx` tornam-se localizáveis (`Localizable=true`) e ganham `.pt-BR.resx` correspondentes com traduções reais (não placeholder).

## Restrições

- NÃO tocar em: `.csproj`, `.sln`, `Directory.Build.*`, `global.json`, `nuget.config`, `.github/`, `scripts/`.
- NÃO mudar comportamento além do idioma; NÃO refatorar além do necessário para extrair strings.
- Commits: branch `agent/<task-id>`, PR no **GitHub** (repo canônico). Corpo do PR lista o que entrou e o que ficou para as próximas tarefas.

## Para as tarefas seguintes (não executar agora)

T2: Settings dialog + diálogos secundários · T3: Thumbnails/Overlay/Spotlight · T4: revisão de termos (glossário EVE: "cliente", "visor", "grupo de ciclo") com o dono.
