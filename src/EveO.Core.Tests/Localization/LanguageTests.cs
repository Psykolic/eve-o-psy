using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using EveOPreview.Configuration;
using EveOPreview.Configuration.Implementation;
using EveOPreview.Localization;

namespace EveO.Core.Tests.Localization;

/// <summary>
/// O idioma da interface vem do arquivo de configuração. "pt-BR" troca os textos
/// localizados; qualquer outro valor cai em "en-US" sem exceção nem aviso.
/// </summary>
public sealed class LanguageTests : IDisposable
{
    private readonly string _dir;
    private readonly StubAppConfig _appConfig;

    public LanguageTests()
    {
        _dir = Path.Combine(Path.GetTempPath(), "eveo-language-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
        _appConfig = new StubAppConfig { ConfigFileName = Path.Combine(_dir, "EVE-O-Preview.json") };
    }

    private ConfigurationStorage CreateStorage(ThumbnailConfiguration config)
        => new(_appConfig, config, new ConfigurationValidator());

    [Fact]
    public void IdiomaPtBr_RetornaTextoEmPortuguesEPersisteNoArquivo()
    {
        File.WriteAllText(_appConfig.ConfigFileName, "{ \"Language\": \"pt-BR\" }");
        var config = new ThumbnailConfiguration();

        var result = CreateStorage(config).Load();

        Assert.True(result.IsValid, result.Summary());
        Assert.Equal(AppLanguage.BrazilianPortuguese, config.Language);

        CultureInfo previousUiCulture = CultureInfo.CurrentUICulture;
        CultureInfo previousDefaultUiCulture = CultureInfo.DefaultThreadCurrentUICulture;
        CultureInfo previousCulture = CultureInfo.CurrentCulture;

        try
        {
            AppLanguage.Apply(config.Language);

            Assert.Equal(AppLanguage.BrazilianPortuguese, CultureInfo.CurrentUICulture.Name);
            // Só a cultura de UI muda; formatos de número/data continuam os do sistema.
            Assert.Equal(previousCulture, CultureInfo.CurrentCulture);

            string portuguese = AppStrings.ResourceManager.GetString("ExceptionHandler.ExceptionMessage");
            string english = AppStrings.ResourceManager.GetString(
                "ExceptionHandler.ExceptionMessage",
                AppLanguage.Resolve(AppLanguage.English));

            Assert.Equal(
                "O EVE-O-Preview encontrou um problema e precisa ser fechado. As informações adicionais foram salvas no arquivo de log de falha.",
                portuguese);
            Assert.NotEqual(english, portuguese);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previousUiCulture;
            CultureInfo.DefaultThreadCurrentUICulture = previousDefaultUiCulture;
        }

        // Fechar e abrir de novo: a gravação atômica mantém a escolha do usuário.
        CreateStorage(config).Save();
        var reloaded = new ThumbnailConfiguration();
        CreateStorage(reloaded).Load();

        Assert.Equal(AppLanguage.BrazilianPortuguese, reloaded.Language);
    }

    [Fact]
    public void IdiomaSelecionavel_PersisteIdaEVoltaSemPerderOutrosCampos()
    {
        var config = new ThumbnailConfiguration
        {
            Language = AppLanguage.English,
            MinimizeToTray = true,
            ThumbnailZoomFactor = 3
        };

        CreateStorage(config).Save();

        var english = new ThumbnailConfiguration();
        CreateStorage(english).Load();
        Assert.Equal(AppLanguage.English, english.Language);

        // en-US -> pt-BR
        english.Language = AppLanguage.BrazilianPortuguese;
        CreateStorage(english).Save();

        var portuguese = new ThumbnailConfiguration();
        CreateStorage(portuguese).Load();
        Assert.Equal(AppLanguage.BrazilianPortuguese, portuguese.Language);
        Assert.True(portuguese.MinimizeToTray);
        Assert.Equal(3, portuguese.ThumbnailZoomFactor);

        // pt-BR -> en-US: os demais campos continuam intactos.
        portuguese.Language = AppLanguage.English;
        CreateStorage(portuguese).Save();

        var englishAgain = new ThumbnailConfiguration();
        CreateStorage(englishAgain).Load();
        Assert.Equal(AppLanguage.English, englishAgain.Language);
        Assert.True(englishAgain.MinimizeToTray);
        Assert.Equal(3, englishAgain.ThumbnailZoomFactor);
    }

    [Fact]
    public void IdiomaInvalido_CarregaEmInglesSemExcecao()
    {
        File.WriteAllText(_appConfig.ConfigFileName, "{ \"Language\": \"klingon\" }");
        var config = new ThumbnailConfiguration();

        Exception error = Record.Exception(() => CreateStorage(config).Load());

        Assert.Null(error);
        Assert.Equal(AppLanguage.English, config.Language);
        Assert.Equal(AppLanguage.English, AppLanguage.ReadFromConfigurationFile(_appConfig.ConfigFileName));

        string english = AppStrings.ResourceManager.GetString(
            "ExceptionHandler.ExceptionMessage",
            AppLanguage.Resolve(config.Language));

        Assert.Equal(
            "EVE-O-Preview has encountered a problem and needs to close. Additional information has been saved in the crash log file.",
            english);
    }

    [Fact]
    public void AvisoDeConfigCorrompida_SaiLocalizado()
    {
        CultureInfo previousUiCulture = CultureInfo.CurrentUICulture;
        try
        {
            const string jsonInvalido = "{ \"ThumbnailRefreshPeriod\": 500, ";

            CultureInfo.CurrentUICulture = AppLanguage.Resolve(AppLanguage.BrazilianPortuguese);
            File.WriteAllText(_appConfig.ConfigFileName, jsonInvalido);
            string portugues = CreateStorage(new ThumbnailConfiguration()).Load().Summary();

            CultureInfo.CurrentUICulture = AppLanguage.Resolve(AppLanguage.English);
            File.WriteAllText(_appConfig.ConfigFileName, jsonInvalido);
            string ingles = CreateStorage(new ThumbnailConfiguration()).Load().Summary();

            Assert.Contains("JSON inválido", portugues);
            Assert.Contains("original guardado em", portugues);
            Assert.Contains("invalid JSON", ingles);
            Assert.Contains("original saved as", ingles);
            Assert.DoesNotContain("inválido", ingles);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previousUiCulture;
        }
    }

    [Fact]
    public void AvisoDeValorForaDaFaixa_SaiLocalizado()
    {
        CultureInfo previousUiCulture = CultureInfo.CurrentUICulture;
        try
        {
            var config = new ThumbnailConfiguration { ThumbnailZoomFactor = 50 };
            var validator = new ConfigurationValidator();

            CultureInfo.CurrentUICulture = AppLanguage.Resolve(AppLanguage.BrazilianPortuguese);
            string portugues = validator.Validate(config).Summary();

            // Números do config aparecem como no JSON, sem separador de milhar.
            string portuguesComMilhar = validator.Validate(
                new ThumbnailConfiguration { ThumbnailResizeTimeoutPeriod = 60000 }).Summary();

            CultureInfo.CurrentUICulture = AppLanguage.Resolve(AppLanguage.English);
            string ingles = validator.Validate(config).Summary();

            Assert.Contains(nameof(ThumbnailConfiguration.ThumbnailZoomFactor), portugues);
            Assert.Contains("fora da faixa", portugues);
            Assert.Contains("será ajustado para", portugues);
            Assert.Contains("60000", portuguesComMilhar);
            Assert.DoesNotContain("60.000", portuguesComMilhar);
            Assert.Contains("outside the range", ingles);
            Assert.Contains("will be adjusted to", ingles);
            Assert.DoesNotContain("fora da faixa", ingles);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previousUiCulture;
        }
    }

    [Fact]
    public void GlossarioPtBr_RealcaClienteAtivoESegueComDestaqueParaSpotlight()
    {
        // Os textos do MainForm vivem no satélite do Presentation, que o Core.Tests
        // não referencia; a decisão de glossário é travada lendo o resx de origem.
        string sourceRoot = LocalizedResxSourceRoot();
        string mainForm = Path.Combine(
            sourceRoot,
            "EveO.Presentation",
            "View",
            "Implementation",
            "MainForm.pt-BR.resx");

        Assert.Equal("Realçar cliente ativo", ResxValue(mainForm, "EnableActiveClientHighlightCheckBox.Text"));
        Assert.Equal("Destaque", ResxValue(mainForm, "SpotlightTabPage.Text"));

        // "Destacar" fica reservado ao conceito de destaque (spotlight).
        foreach (string resx in Directory.GetFiles(sourceRoot, "*.pt-BR.resx", SearchOption.AllDirectories))
        {
            Assert.DoesNotContain("Destacar", File.ReadAllText(resx));
        }
    }

    private static string LocalizedResxSourceRoot()
    {
        DirectoryInfo directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null)
        {
            string candidate = Path.Combine(directory.FullName, "src");
            if (Directory.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Pasta 'src' do repositório não encontrada a partir de " + AppContext.BaseDirectory);
    }

    private static string ResxValue(string path, string name)
    {
        XDocument document = XDocument.Load(path);
        XElement data = document.Root?.Elements("data").Single(element => (string)element.Attribute("name") == name);

        return data?.Element("value")?.Value;
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(_dir, true);
        }
        catch (IOException)
        {
        }
    }

    private sealed class StubAppConfig : IAppConfig
    {
        public string ConfigFileName { get; set; } = string.Empty;

        public bool MetricsEnabled { get; set; }

        public string MetricsSnapshotPath { get; set; }
    }
}
