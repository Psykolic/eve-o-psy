# Plano — Localização pt-BR (tarefa 3: auditoria final de localização)

**Task:** eve-o-psy-20261202-ptbr-3 · **Projeto:** eve-o-psy · **Contexto do cockpit:** Spotlight não tem texto de UI (overlay transparente; o "glifo" do `DrawString` é ícone da fonte Segoe MDL2) e os resx de thumbnail são stubs vazios do template. A localização funcional está completa (T1 `b83cae5`, T2 `2b94e10`, T2b `8ecd473`). Esta tarefa é a **auditoria final**.

## Itens

1. **Avisos de config**: as mensagens exibidas quando o arquivo de configuração está inválido (o app abre com padrões, avisa o que corrigiu e guarda o arquivo em `.corrupt-<data>`) devem sair de recursos com pt-BR. Encontrar essas strings (provavelmente em `EveO.Core/Configuration` ou no presenter do MainForm) e localizá-las.
2. **Auditoria de varredura** (evidência no corpo do PR): percorrer `src/EveO.Presentation` e `src/Eve-O-Preview` listando qualquer string de usuário visível que ainda esteja fora de recursos — com justificativa por ocorrência (log técnico, dado do usuário, identificador) ou localização. A lista vai no corpo da PR como "auditoria final".
3. **Consistência de termos** (autônoma, sem mudar o que já está traduzido): mesma tradução para o mesmo conceito nas resx pt-BR existentes (ex.: cliente, grupo de ciclo, visor/preview). Só reportar divergências no corpo da PR — NÃO trocar termos já traduzidos (isso é T4, com o mantenedor).

## Fora do escopo

- Trocar traduções existentes (T4) · docs/README · novos satélites para resx stubs (não têm texto).

## Aceite

1. `./scripts/gate.sh` sai 0.
2. Mensagens de config corrompida em recursos, com pt-BR, e cobertas por teste se a infra de testes de config já existir (não criar mecanismo novo).
3. Corpo da PR contém a lista de auditoria (arquivo → ocorrência → ação/justificativa).
4. Zero alterações em traduções já existentes nas T1/T2/T2b (só adições, se houver).

## Restrições

- NÃO tocar em: `.csproj`, `.sln`, `Directory.Build.*`, `global.json`, `nuget.config`, `.github/`, `scripts/`.
- NÃO mudar comportamento além do idioma; gravação atômica do config intocada.
- Branch `agent/<task-id>`, PR no GitHub, corpo lista auditoria e mudanças.
