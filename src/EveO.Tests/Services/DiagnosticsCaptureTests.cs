using EveOPreview;

namespace EveO.Tests.Services;

/// <summary>
/// Captura de diagnóstico sob demanda (issue #17): o dump precisa gravar as
/// seções esperadas, tolerar métricas desligadas e respeitar a retenção de 5.
/// </summary>
public sealed class DiagnosticsCaptureTests
{
    [Fact]
    public void Capture_GravaDumpComSecoesEsperadas()
    {
        string baseDirectory = Path.Combine(Path.GetTempPath(), "eveo-diag-" + Guid.NewGuid().ToString("N"));
        string metricsPath = Path.Combine(baseDirectory, "metrics.log");
        try
        {
            Directory.CreateDirectory(baseDirectory);
            File.WriteAllLines(metricsPath, new[] { "linha1", "linha2" });
            DiagnosticsCapture.MetricsSnapshotPath = metricsPath;
            DiagnosticsCapture.ManagerSnapshotProvider = () => "views=0 spotlights=0";

            string path = DiagnosticsCapture.Capture(baseDirectory);

            Assert.True(File.Exists(path));
            string content = File.ReadAllText(path);
            Assert.Contains("Estado do ThumbnailManager", content);
            Assert.Contains("views=0 spotlights=0", content);
            Assert.Contains("linha1", content);
            Assert.Contains("Operacoes recentes", content);
            Assert.Contains("Config (conteudo)", content);
        }
        finally
        {
            DiagnosticsCapture.ManagerSnapshotProvider = null!;
            DiagnosticsCapture.MetricsSnapshotPath = null!;
            try { Directory.Delete(baseDirectory, true); } catch { }
        }
    }

    [Fact]
    public void Capture_MetricasDesligadas_RegistraSecoesIndisponiveis()
    {
        string baseDirectory = Path.Combine(Path.GetTempPath(), "eveo-diag-" + Guid.NewGuid().ToString("N"));
        try
        {
            DiagnosticsCapture.MetricsSnapshotPath = null!;
            DiagnosticsCapture.ManagerSnapshotProvider = null!;

            string path = DiagnosticsCapture.Capture(baseDirectory);

            string content = File.ReadAllText(path);
            Assert.Contains("metricas desligadas ou log indisponivel", content);
            Assert.Contains("(sem gerenciador registrado)", content);
        }
        finally
        {
            DiagnosticsCapture.ManagerSnapshotProvider = null!;
            DiagnosticsCapture.MetricsSnapshotPath = null!;
            try { Directory.Delete(baseDirectory, true); } catch { }
        }
    }

    [Fact]
    public void Capture_Retencao_MantemSomenteOsCincoMaisRecentes()
    {
        string baseDirectory = Path.Combine(Path.GetTempPath(), "eveo-diag-" + Guid.NewGuid().ToString("N"));
        string diagnosticsDirectory = Path.Combine(baseDirectory, "diagnosticos");
        try
        {
            for (int i = 0; i < 6; i++)
            {
                DiagnosticsCapture.Capture(baseDirectory);
            }

            Assert.Equal(5, Directory.EnumerateFiles(diagnosticsDirectory, "EVE-O-Preview-*.log").Count());
        }
        finally
        {
            DiagnosticsCapture.ManagerSnapshotProvider = null!;
            DiagnosticsCapture.MetricsSnapshotPath = null!;
            try { Directory.Delete(baseDirectory, true); } catch { }
        }
    }
}
