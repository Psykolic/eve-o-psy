using EveOPreview.Services;
using EveOPreview.View;

namespace EveO.Tests.Windows;

/// <summary>
/// Issue #20: um candidato inválido não pode substituir o registro atual, e o
/// registro anterior só pode ser descartado depois de um substituto válido.
/// </summary>
public sealed class LiveThumbnailViewPublishTests
{
    [Fact]
    public void CandidatoInvalido_MantemRegistroAtualEDescartaCandidato()
    {
        var atual = new Mock<IDwmThumbnail>();
        atual.SetupGet(t => t.IsValid).Returns(true);
        var candidato = new Mock<IDwmThumbnail>();
        candidato.SetupGet(t => t.IsValid).Returns(false);

        IDwmThumbnail publicado = atual.Object;

        var resultado = LiveThumbnailView.TryPublishThumbnail(ref publicado, candidato.Object);

        resultado.Should().BeFalse();
        publicado.Should().BeSameAs(atual.Object);
        atual.Verify(t => t.Dispose(), Times.Never);
        candidato.Verify(t => t.Dispose(), Times.Once);
    }

    [Fact]
    public void CandidatoValido_SubstituiRegistroAtual()
    {
        var atual = new Mock<IDwmThumbnail>();
        atual.SetupGet(t => t.IsValid).Returns(true);
        var candidato = new Mock<IDwmThumbnail>();
        candidato.SetupGet(t => t.IsValid).Returns(true);

        IDwmThumbnail publicado = atual.Object;

        var resultado = LiveThumbnailView.TryPublishThumbnail(ref publicado, candidato.Object);

        resultado.Should().BeTrue();
        publicado.Should().BeSameAs(candidato.Object);
        // O descarte do anterior é feito por RefreshThumbnail, depois de publicar.
        atual.Verify(t => t.Dispose(), Times.Never);
        candidato.Verify(t => t.Dispose(), Times.Never);
    }

    [Fact]
    public void CandidatoAusente_MantemRegistroAtual()
    {
        var atual = new Mock<IDwmThumbnail>();
        atual.SetupGet(t => t.IsValid).Returns(true);

        IDwmThumbnail publicado = atual.Object;

        var resultado = LiveThumbnailView.TryPublishThumbnail(ref publicado, null!);

        resultado.Should().BeFalse();
        publicado.Should().BeSameAs(atual.Object);
        atual.Verify(t => t.Dispose(), Times.Never);
    }
}
