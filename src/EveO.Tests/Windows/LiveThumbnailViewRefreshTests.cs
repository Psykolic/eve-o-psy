using System.Reflection;
using EveOPreview.Configuration.Implementation;
using EveOPreview.Services;
using EveOPreview.View;
using Moq;

namespace EveO.Tests.Windows;

/// <summary>
/// Regressão da issue #20: um refresh forçado com as previews desativadas
/// descartava o registro DWM atual sem registrar substituto, e a view continuava
/// referenciando uma miniatura já liberada. O teste chama o RefreshThumbnail real
/// da <see cref="LiveThumbnailView"/> para exercitar a lógica de descarte.
/// </summary>
public sealed class LiveThumbnailViewRefreshTests
{
    [Fact]
    public void RefreshForcadoComPreventPreviews_MantemRegistroAtualSemDescartar()
    {
        var config = new ThumbnailConfiguration { PreventPreviews = true };
        var registro = new Mock<IDwmThumbnail>(MockBehavior.Loose);
        var windowManager = new Mock<IWindowManager>(MockBehavior.Loose);
        windowManager
            .Setup(m => m.GetLiveThumbnail(It.IsAny<IntPtr>(), It.IsAny<IntPtr>()))
            .Returns(registro.Object);

        using var view = NovaView(windowManager.Object, config);
        RefreshThumbnail(view, forceRefresh: false);

        // Antes da correção este refresh descartava o registro sem substituto.
        RefreshThumbnail(view, forceRefresh: true);

        windowManager.Verify(
            m => m.GetLiveThumbnail(It.IsAny<IntPtr>(), It.IsAny<IntPtr>()),
            Times.Once);
        registro.Verify(t => t.Dispose(), Times.Never);
        Assert.Same(registro.Object, MiniaturaAtual(view));
    }

    [Fact]
    public void RefreshForcadoComPreviewAtiva_SubstituiEDescartaAnterior()
    {
        var config = new ThumbnailConfiguration { PreventPreviews = false };
        var anterior = new Mock<IDwmThumbnail>(MockBehavior.Loose);
        var substituto = new Mock<IDwmThumbnail>(MockBehavior.Loose);
        var windowManager = new Mock<IWindowManager>(MockBehavior.Loose);
        windowManager
            .SetupSequence(m => m.GetLiveThumbnail(It.IsAny<IntPtr>(), It.IsAny<IntPtr>()))
            .Returns(anterior.Object)
            .Returns(substituto.Object);

        using var view = NovaView(windowManager.Object, config);
        RefreshThumbnail(view, forceRefresh: false);

        RefreshThumbnail(view, forceRefresh: true);

        windowManager.Verify(
            m => m.GetLiveThumbnail(It.IsAny<IntPtr>(), It.IsAny<IntPtr>()),
            Times.Exactly(2));
        anterior.Verify(t => t.Dispose(), Times.Once);
        substituto.Verify(t => t.Dispose(), Times.Never);
        Assert.Same(substituto.Object, MiniaturaAtual(view));
    }

    [Fact]
    public void InicializacaoRegistraEAposRefreshNaoForcadoNaoMexeNoRegistro()
    {
        var config = new ThumbnailConfiguration { PreventPreviews = true };
        var registro = new Mock<IDwmThumbnail>(MockBehavior.Loose);
        var windowManager = new Mock<IWindowManager>(MockBehavior.Loose);
        windowManager
            .Setup(m => m.GetLiveThumbnail(It.IsAny<IntPtr>(), It.IsAny<IntPtr>()))
            .Returns(registro.Object);

        using var view = NovaView(windowManager.Object, config);

        // Inicialização: sem miniatura o refresh forçado registra normalmente,
        // mesmo com as previews desativadas.
        RefreshThumbnail(view, forceRefresh: true);
        RefreshThumbnail(view, forceRefresh: false);

        windowManager.Verify(
            m => m.GetLiveThumbnail(It.IsAny<IntPtr>(), It.IsAny<IntPtr>()),
            Times.Once);
        registro.Verify(t => t.Dispose(), Times.Never);
        Assert.Same(registro.Object, MiniaturaAtual(view));
    }

    private static LiveThumbnailView NovaView(IWindowManager windowManager, ThumbnailConfiguration config)
    {
        return new LiveThumbnailView(
            windowManager,
            config,
            new Mock<IThumbnailManager>(MockBehavior.Loose).Object);
    }

    private static void RefreshThumbnail(LiveThumbnailView view, bool forceRefresh)
    {
        typeof(LiveThumbnailView)
            .GetMethod("RefreshThumbnail", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(view, new object[] { forceRefresh });
    }

    private static IDwmThumbnail? MiniaturaAtual(LiveThumbnailView view)
    {
        return (IDwmThumbnail?)typeof(LiveThumbnailView)
            .GetField("_thumbnail", BindingFlags.Instance | BindingFlags.NonPublic)!
            .GetValue(view);
    }
}
