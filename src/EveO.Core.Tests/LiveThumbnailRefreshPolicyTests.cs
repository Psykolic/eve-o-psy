using EveOPreview.Services;
using FluentAssertions;
using Xunit;

namespace EveO.Tests.Services
{
	public class LiveThumbnailRefreshPolicyTests
	{
		[Fact]
		public void Test_ShouldRegister_SemMiniatura_SempreRegistra()
		{
			LiveThumbnailRefreshPolicy.ShouldRegister(
				hasThumbnail: false,
				isThumbnailValid: false,
				forceRefresh: false,
				preventPreviews: true).Should().BeTrue();
		}

		[Fact]
		public void Test_ShouldRegister_RegistroInvalido_ReRegistraMesmoSemRefreshForcado()
		{
			LiveThumbnailRefreshPolicy.ShouldRegister(
				hasThumbnail: true,
				isThumbnailValid: false,
				forceRefresh: false,
				preventPreviews: false).Should().BeTrue();

			LiveThumbnailRefreshPolicy.ShouldRegister(
				hasThumbnail: true,
				isThumbnailValid: false,
				forceRefresh: false,
				preventPreviews: true).Should().BeTrue();
		}

		[Fact]
		public void Test_ShouldRegister_PreventPreviewsComRefreshForcado_MantemRegistroAtual()
		{
			LiveThumbnailRefreshPolicy.ShouldRegister(
				hasThumbnail: true,
				isThumbnailValid: true,
				forceRefresh: true,
				preventPreviews: true).Should().BeFalse();
		}

		[Fact]
		public void Test_ShouldRegister_PreviewsAtivasComRefreshForcado_RegistraSubstituto()
		{
			LiveThumbnailRefreshPolicy.ShouldRegister(
				hasThumbnail: true,
				isThumbnailValid: true,
				forceRefresh: true,
				preventPreviews: false).Should().BeTrue();
		}

		[Fact]
		public void Test_ShouldRegister_RefreshNaoForcadoComRegistroValido_NaoFazNada()
		{
			LiveThumbnailRefreshPolicy.ShouldRegister(
				hasThumbnail: true,
				isThumbnailValid: true,
				forceRefresh: false,
				preventPreviews: false).Should().BeFalse();
		}

		[Fact]
		public void Test_ShouldPublishThumbnail_SoPublicaCandidatoValido()
		{
			LiveThumbnailRefreshPolicy.ShouldPublishThumbnail(
				hasCandidate: true,
				candidateIsValid: true).Should().BeTrue();

			LiveThumbnailRefreshPolicy.ShouldPublishThumbnail(
				hasCandidate: true,
				candidateIsValid: false).Should().BeFalse();

			LiveThumbnailRefreshPolicy.ShouldPublishThumbnail(
				hasCandidate: false,
				candidateIsValid: false).Should().BeFalse();
		}
	}
}
