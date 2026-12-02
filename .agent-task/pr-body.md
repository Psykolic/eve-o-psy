# pt-BR T3: auditoria final (avisos de config + varredura de literais)

Tarefa: `eve-o-psy-20261202-ptbr-3` (classe normal).

## O que entrou

- Avisos de configuração corrompida/ajustada (`ConfigurationStorage`,
  `ConfigurationValidator`, `UpstreamConfigurationImport`) deixam de ser literais em
  pt-BR no Core e passam a sair de `EveO.Core/Localization/AppStrings.resx`
  (en-US neutro) + `AppStrings.pt-BR.resx` (satélite). Em pt-BR o texto é o mesmo de
  antes; em en-US o aviso agora aparece em inglês.
- Números citados nos avisos continuam iguais aos do JSON (sem separador de milhar),
  em qualquer idioma.
- Testes: dois novos casos em `LanguageTests` comparam as mensagens em pt-BR e en-US;
  a asserção de `ConfigurationStorageBackupTests` deixou de depender do idioma e a de
  `UpstreamConfigurationImportTests` fixa a cultura pt-BR.
- Nenhuma tradução existente de T1/T2/T2b foi alterada — só adições às resx.

## Auditoria final

### 1. Avisos de configuração — corrigidos nesta PR

| Arquivo | Ocorrência | Ação |
|---|---|---|
| `src/EveO.Core/Configuration/Implementation/ConfigurationStorage.cs:47` | "não foi possível ler (...)" | recurso `Configuration.ReadFailed` |
| `ConfigurationStorage.cs:63-67` | "JSON inválido (...); padrões mantidos" + " — original guardado em X" | `Configuration.InvalidJson` + `Configuration.QuarantinedSuffix` |
| `ConfigurationStorage.cs:81` | "valor com tipo inesperado (...); mantido o anterior" | `Configuration.UnexpectedType` |
| `src/EveO.Core/Configuration/Implementation/ConfigurationValidator.cs:18` | "configuração: não foi carregada" | `Configuration.Section` + `Configuration.NotLoaded` |
| `ConfigurationValidator.cs:75-77` | "N fora da faixa A–B; será ajustado para C" | `Configuration.ValueOutOfRange` |
| `ConfigurationValidator.cs:89-91` | "N% fora da faixa A–B%; será ajustado" | `Configuration.PercentOutOfRange` |
| `src/EveO.Core/Configuration/Implementation/UpstreamConfigurationImport.cs:68-70` | "1 grupo de ciclo importado..." / "N grupos de ciclo importados..." | `Configuration.UpstreamImportedSingle/Many` |

O diálogo em si (`MainForm.ShowConfigurationWarning`) já usava
`Resources.ConfigWarningIntro/Outro` (T2); agora o corpo (`details`) também é localizado.

### 2. Varredura `src/EveO.Presentation` e `src/Eve-O-Preview`

| Arquivo:linha | Literal (resumo) | Classificação / ação |
|---|---|---|
| `EveO.Presentation/Services/Implementation/ThumbnailManager.cs` (545, 557, 731, 779, 783, 867, 1064, 1146, 1518, 1545, 1629) | mensagens de `AppOperationLog`/`Trace` ("view criada", "resize", "exceção assíncrona suprimida") | log técnico, não é UI — sem ação |
| `ThumbnailManager.cs:165` | `"{operation} deve ser executado na thread de UI ..."` | `InvalidOperationException` de invariante de programação, não é UI — sem ação |
| `EveO.Presentation/ApplicationBase/ExceptionHandler.cs:157-176, 202, 256-277, 310-315` | corpo do crash log ("EVE-O Preview - crash log", "Gerado (UTC):", "Excecao:") | arquivo de diagnóstico técnico; o MessageBox do handler já é localizado (T1) — sem ação; anotado como pendência de decisão em §5 |
| `EveO.Presentation/View/Implementation/MainForm.cs:109, 112` | `" / "` entre atalhos | separador de dados do usuário — sem ação |
| `MainForm.cs:236-243, 299` | glifos `\uE713`… e fonte "Segoe MDL2 Assets" | ícones/fonte, não texto — sem ação |
| `MainForm.cs:413` | `DEFAULT_CLIENT_TITLE = "EVE"` | prefixo do título de janela do cliente EVE — identificador, sem ação |
| `MainForm.cs:435` | `DisplayMember = "Title"` | nome de propriedade — sem ação |
| `MainForm.cs:452-453` | "English" / "Português (Brasil)" | endônimos do seletor de idioma (intencional: cada idioma no próprio idioma) — sem ação |
| `MainForm.cs:551` | `_iconName = "IconOriginal"` | chave de recurso/identificador — sem ação |
| `MainForm.cs:1021` | `hotkeyInfo.Replace("Control+", "Ctrl+")` | formatação de dado do usuário (atalho) — sem ação |
| `MainForm.cs:1062-1063` | coordenadas X, Y, largura, altura | dado numérico — sem ação |
| `MainForm.cs:1121, 901, 906` | versão/URL/documentação preenchidas em runtime | dado de build/configuração — sem ação |
| `EveO.Presentation/View/Implementation/CycleGroupDialog.cs:152` | `Replace("Ctrl+", "Control+")` | normalização do atalho digitado — dado do usuário, sem ação |
| `EveO.Presentation/Presenters/Implementation/MainFormPresenter.cs:20, 256, 260, 131` | `FORUM_URL`, "abrir configuracao…", "falha ao encerrar…" | URL e log técnico — sem ação |
| `MainFormPresenter.cs:580-584` | "Windows"/"Linux" no texto de versão | nome de plataforma — sem ação |
| `EveO.Presentation/View/Implementation/*.Designer.cs` | textos fixos de controles | fallback do designer: `resources.ApplyResources(...)` sobrescreve com `MainForm.resx`/`MainForm.pt-BR.resx`; não aparece em nenhum idioma — sem ação |
| `MainForm.pt-BR.resx` (`VersionLabel.Text`, `DocumentationLink.Text`) | "1.0.0", texto placeholder | sobrescritos em runtime pelo presenter — não são exibidos; sem ação |
| `Eve-O-Preview/Program.cs:15` | nome do Mutex | identificador de sistema — sem ação |
| `Eve-O-Preview/AboutBox.cs:46, 54` | URLs dos fóruns | dado — sem ação |
| `Eve-O-Preview/AboutBox.cs:20-41` | descrição em RTF (inglês fixo) | **UI fora de recurso** — pendência em §5 (texto longo de produto, decisão do mantenedor) |
| `Eve-O-Preview/AboutBox.Designer.cs` | rótulos fixos | sobrescritos por `AboutBox.resx`/`AboutBox.pt-BR.resx` via `ApplyResources`; sem ação |

Nenhum `MessageBox.Show` com literal restou: os três pontos usam recursos
(`ExceptionHandler` → `AppStrings`, `MainForm.ShowGroupMessage` →
`Resources.GroupsDialogTitle`, `ShowConfigurationWarning` → `Resources.ConfigWarning*`).

### 3. Textos do Core que chegam à UI

| Arquivo:linha | Literal | Classificação / ação |
|---|---|---|
| `EveO.Core/Configuration/CycleGroupEditor.cs:67, 72, 81, 87` | "grupo N (avançar/voltar)", "X está repetido…", "X já é usado pelo…" | **UI**: exibidos em `ShowGroupMessage(Resources.GroupConflictWarning + ...)`; hardcoded em pt-BR — pendência em §5 |
| `EveO.Core/Configuration/CycleGroupSummary.cs:43-49, 53-54` | "avançar: … | voltar: …", "grupo N: …" | não é UI: `HotkeyText`/`ToString` só aparecem em teste/log; a tela usa `MainForm.DescribeGroup` com `Resources.GroupDescription` — sem ação |
| `EveO.Core/Configuration/Implementation/UpstreamConfigurationImport.cs:20` | `NoticeKey = "importação"` | constante sem uso, não exibida — sem ação |
| `EveO.Core/Diagnostics/EveOMetrics.cs:23` | descrição da métrica "Duração de um ciclo…" | metadado de métrica (desenvolvedor), não é UI — sem ação |
| `EveO.Core/Diagnostics/MetricsSnapshotWriter.cs:22` | "caminho do snapshot é obrigatório" | `ArgumentException` de programação — sem ação |

Sem pendências em `Eve-O-Mock` (fora do escopo desta varredura).

### 4. Consistência de termos (só relatório — T4 decide)

- **miniatura** (abas/opções) vs **prévia** (janela/overlay): espelha a distinção do
  en-US (`Thumbnail` para a configuração, `Preview` para a janela). Não é divergência
  de tradução; sem ação.
- **Retroceder** (`CycleGroupBackwardLabel`) vs **voltar** (`CycleGroupEditor`,
  hardcoded) para o mesmo conceito. Recomendação para o T4: unificar em "Retroceder"
  ao localizar as mensagens do editor de grupo.
- **Grupo {0}** (título do diálogo) vs **grupo de ciclo** (demais textos): o en-US
  também usa "Group {0}" no título, então a pt-BR é fiel à origem; candidato a
  padronização no T4, não a correção agora.
- **Destaque** para Spotlight, **Sobreposição** para Overlay e **cliente** aparecem
  com a mesma tradução em todas as resx — consistente.

### 5. Pendências registradas (fora do escopo desta tarefa)

1. `CycleGroupEditor.FindHotkeyConflicts` monta avisos de conflito de atalho em pt-BR
   fixo, exibidos no diálogo de grupo. Corrigir exige escolher termos (T4) e mexer nos
   testes de conflito — não entra aqui para não alterar tradução existente.
2. `AboutBox` sobrescreve `richTextBoxDescription.Text` (localizado nas resx) com um RTF
   em inglês fixo; o corpo do "Sobre" é sempre inglês. Localizar esse texto é decisão
   de produto/T4.
3. Corpo do crash log em pt-BR fixo (`ExceptionHandler`): arquivo técnico anexado em
   issues; decidir com o mantenedor se deve seguir o idioma da UI.

## Verificação

`./scripts/gate.sh` → restore + build Release + 211 testes de núcleo, tudo verde.
