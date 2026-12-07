using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using EveOPreview.Configuration.Implementation;
using EveOPreview.Refresh;
using EveOPreview.Services;
using EveOPreview.View;
using MediatR;
using Moq;
using Xunit;

namespace EveO.Tests.Services
{
	/// <summary>
	/// Regressão da troca de personagem: a config de spotlight e a label são do personagem,
	/// não da janela. Antes, cada mudança de título movia a config do nome antigo para o novo.
	/// Com vários clientes na seleção de personagem ao mesmo tempo, todos passavam pela mesma
	/// chave "EVE", e a config de um personagem ia parar em outro ou se perdia.
	/// </summary>
	public sealed class ThumbnailManagerCharacterSwapTests
	{
		private delegate void GetUpdatedProcessesCallback(
			out ICollection<IProcessInfo> added,
			out ICollection<IProcessInfo> updated,
			out ICollection<IProcessInfo> removed);

		private static readonly IntPtr ClienteUm = new IntPtr(1);
		private static readonly IntPtr ClienteDois = new IntPtr(2);

		private const string Abigail = "EVE - AbigailFM";
		private const string Adam = "EVE - AdamFM";
		private const string Echo = "EVE - AD-Echo";
		private const string Foxtrot = "EVE - AD-Foxtrot";
		private const string SelecaoDePersonagem = "EVE";

		private ICollection<IProcessInfo> _added = new List<IProcessInfo>();
		private ICollection<IProcessInfo> _updated = new List<IProcessInfo>();

		[Fact]
		public void TrocaDePersonagemEmGrupo_NaoMoveNemApagaAConfigDosPersonagens()
		{
			ThumbnailConfiguration config = CriarConfiguracao();
			ThumbnailManager manager = this.CriarManager(config);

			this.Atualizar(manager, added: new[] { (ClienteUm, Abigail), (ClienteDois, Adam) });

			// Desloga os dois juntos, loga dois AD, desloga de novo e volta em outra ordem.
			this.Atualizar(manager, updated: new[] { (ClienteUm, SelecaoDePersonagem), (ClienteDois, SelecaoDePersonagem) });
			this.Atualizar(manager, updated: new[] { (ClienteUm, Echo), (ClienteDois, Foxtrot) });
			this.Atualizar(manager, updated: new[] { (ClienteUm, SelecaoDePersonagem), (ClienteDois, SelecaoDePersonagem) });
			this.Atualizar(manager, updated: new[] { (ClienteUm, Adam), (ClienteDois, Abigail) });

			Assert.Equal(new[] { Abigail, Adam }, config.SpotlightClients);

			Assert.Equal(new Point(2132, -1), config.GetSpotlightLocation(Abigail, Point.Empty));
			Assert.Equal(new Size(215, 137), config.GetSpotlightSize(Abigail, Size.Empty));
			Assert.Equal(new Rectangle(660, 338, 847, 540), config.GetSpotlightRegion(Abigail));
			Assert.Equal(new Point(2132, 134), config.GetSpotlightLocation(Adam, Point.Empty));

			Assert.Equal("Abigail", config.GetClientLabel(Abigail));
			Assert.Equal("Adam", config.GetClientLabel(Adam));

			foreach (string outro in new[] { Echo, Foxtrot, SelecaoDePersonagem })
			{
				Assert.Equal(Point.Empty, config.GetSpotlightLocation(outro, Point.Empty));
				Assert.Equal(Rectangle.Empty, config.GetSpotlightRegion(outro));
				Assert.Equal(string.Empty, config.GetClientLabel(outro));
			}

			// Cada cliente mostra o spotlight do personagem que está logado nele agora.
			Dictionary<IntPtr, IThumbnailView> spotlights = SpotlightViews(manager);
			Assert.Equal(Adam, spotlights[ClienteUm].Title);
			Assert.Equal(new Point(2132, 134), spotlights[ClienteUm].ThumbnailLocation);
			Assert.Equal(Abigail, spotlights[ClienteDois].Title);
			Assert.Equal(new Point(2132, -1), spotlights[ClienteDois].ThumbnailLocation);
		}

		[Fact]
		public void PersonagemSemSpotlight_NaoHerdaOSpotlightDoAnterior()
		{
			ThumbnailConfiguration config = CriarConfiguracao();
			ThumbnailManager manager = this.CriarManager(config);

			this.Atualizar(manager, added: new[] { (ClienteUm, Abigail) });
			this.Atualizar(manager, updated: new[] { (ClienteUm, SelecaoDePersonagem) });
			this.Atualizar(manager, updated: new[] { (ClienteUm, Echo) });

			Assert.False(SpotlightViews(manager).ContainsKey(ClienteUm));
			Assert.DoesNotContain(Echo, config.SpotlightClients);
		}

		private static ThumbnailConfiguration CriarConfiguracao()
		{
			var config = new ThumbnailConfiguration();
			foreach (PropertyInfo propriedade in typeof(ThumbnailConfiguration).GetProperties())
			{
				if (propriedade.PropertyType == typeof(List<string>) && propriedade.Name.EndsWith("Hotkeys", StringComparison.Ordinal))
				{
					propriedade.SetValue(config, new List<string>());
				}
			}

			config.SpotlightClients.Add(Abigail);
			config.SetSpotlightLocation(Abigail, new Point(2132, -1));
			config.SetSpotlightSize(Abigail, new Size(215, 137));
			config.SetSpotlightRegion(Abigail, new Rectangle(660, 338, 847, 540));
			config.SetClientLabel(Abigail, "Abigail");

			config.SpotlightClients.Add(Adam);
			config.SetSpotlightLocation(Adam, new Point(2132, 134));
			config.SetSpotlightSize(Adam, new Size(215, 137));
			config.SetSpotlightRegion(Adam, new Rectangle(660, 338, 847, 540));
			config.SetClientLabel(Adam, "Adam");

			return config;
		}

		private ThumbnailManager CriarManager(ThumbnailConfiguration config)
		{
			var monitor = new Mock<IProcessMonitor>(MockBehavior.Loose);
			monitor
				.Setup(m => m.GetUpdatedProcesses(out It.Ref<ICollection<IProcessInfo>>.IsAny, out It.Ref<ICollection<IProcessInfo>>.IsAny, out It.Ref<ICollection<IProcessInfo>>.IsAny))
				.Callback(new GetUpdatedProcessesCallback((out ICollection<IProcessInfo> added, out ICollection<IProcessInfo> updated, out ICollection<IProcessInfo> removed) =>
				{
					added = this._added;
					updated = this._updated;
					removed = new List<IProcessInfo>();
				}));

			var fabrica = new Mock<IThumbnailViewFactory>(MockBehavior.Loose);
			fabrica
				.Setup(f => f.Create(It.IsAny<IntPtr>(), It.IsAny<string>(), It.IsAny<Size>()))
				.Returns((IntPtr id, string title, Size size) =>
				{
					var view = new Mock<IThumbnailView>(MockBehavior.Loose);
					view.SetupAllProperties();
					view.Object.Id = id;
					view.Object.Title = title;
					view.Object.ThumbnailSize = size;
					return view.Object;
				});

			return new ThumbnailManager(
				new Mock<IMediator>(MockBehavior.Loose).Object,
				config,
				monitor.Object,
				new Mock<IWindowManager>(MockBehavior.Loose).Object,
				fabrica.Object,
				Mock.Of<IClientChangeSignal>(),
				Mock.Of<IWindowEventSource>());
		}

		private void Atualizar(
			ThumbnailManager manager,
			(IntPtr Handle, string Title)[]? added = null,
			(IntPtr Handle, string Title)[]? updated = null)
		{
			this._added = Processos(added);
			this._updated = Processos(updated);

			MethodInfo? metodo = typeof(ThumbnailManager).GetMethod("UpdateThumbnailsListCore", BindingFlags.Instance | BindingFlags.NonPublic);
			Assert.NotNull(metodo);
			((Task)metodo!.Invoke(manager, new object[] { CancellationToken.None })!).GetAwaiter().GetResult();
		}

		private static List<IProcessInfo> Processos((IntPtr Handle, string Title)[]? itens)
		{
			var processos = new List<IProcessInfo>();
			foreach ((IntPtr handle, string title) in itens ?? Array.Empty<(IntPtr, string)>())
			{
				var processo = new Mock<IProcessInfo>();
				processo.SetupGet(p => p.Handle).Returns(handle);
				processo.SetupGet(p => p.Title).Returns(title);
				processos.Add(processo.Object);
			}

			return processos;
		}

		private static Dictionary<IntPtr, IThumbnailView> SpotlightViews(ThumbnailManager manager)
		{
			FieldInfo? campo = typeof(ThumbnailManager).GetField("_spotlightViews", BindingFlags.Instance | BindingFlags.NonPublic);
			Assert.NotNull(campo);
			return (Dictionary<IntPtr, IThumbnailView>)campo!.GetValue(manager)!;
		}
	}
}
