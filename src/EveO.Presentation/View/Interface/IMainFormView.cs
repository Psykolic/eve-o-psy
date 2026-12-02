using System;
using System.Collections.Generic;
using EveOPreview.Configuration;
using System.Drawing;

namespace EveOPreview.View
{
	/// <summary>
	/// Main view interface
	/// Presenter uses it to access GUI properties
	/// </summary>
	public interface IMainFormView : IView
	{
		bool MinimizeToTray { get; set; }

		/// <summary>Tema escuro da janela (fase 3 do layout).</summary>
		bool DarkTheme { get; set; }

		/// <summary>Idioma da interface ("en-US"/"pt-BR"); passa a valer no próximo início.</summary>
		string Language { get; set; }

		double ThumbnailOpacity { get; set; }
		double SpotlightOpacity { get; set; }
		IList<string> SpotlightClients { get; }
		string SelectedSpotlightClient { get; }

		bool EnableClientLayoutTracking { get; set; }
		bool HideActiveClientThumbnail { get; set; }
		bool MinimizeInactiveClients { get; set; }
		bool HideCaptionOnClients { get; set; }
		ViewAnimationStyle WindowsAnimationStyle { get; set; }
        bool ShowThumbnailsAlwaysOnTop { get; set; }
		bool PreventPreviews { get; set; }
		bool HideThumbnailsOnLostFocus { get; set; }
		bool EnablePerClientThumbnailLayouts { get; set; }

		Size ThumbnailSize { get; set; }
		bool KeepAspectRatio { get; set; }

		bool EnableThumbnailZoom { get; set; }
		int ThumbnailZoomFactor { get; set; }
		ViewZoomAnchor ThumbnailZoomAnchor { get; set; }
		ViewZoomAnchor OverlayLabelAnchor { get; set; }
		ViewZoomAnchor CycleGroupIndicatorAnchor { get; set; }

		bool ShowThumbnailOverlays { get; set; }
		bool ShowThumbnailFrames { get; set; }

		bool LockThumbnailLocation { get; set; }
		bool ThumbnailSnapToGrid { get; set; }
		int ThumbnailSnapToGridSizeX { get; set; }
		int ThumbnailSnapToGridSizeY { get; set; }

		bool EnableActiveClientHighlight { get; set; }
		Color ActiveClientHighlightColor { get; set; }
		Color PreventPreviewColor { get; set; }
		Color OverlayLabelColor { get; set; }
		Font OverlayLabelFont { get; set; }

		string IconName { get; set; }

		void SetDocumentationUrl(string url);
		void SetVersionInfo(string version);
		void SetThumbnailSizeLimitations(Size minimumSize, Size maximumSize);

		void Minimize();

		void AddThumbnails(IList<IThumbnailDescription> thumbnails);
		void RemoveThumbnails(IList<IThumbnailDescription> thumbnails);

		/// <summary>Preenche o editor de label da aba de clientes.</summary>
		void SetClientLabels(IReadOnlyDictionary<string, string> labels);
		void SetSpotlightClients(IEnumerable<string> clients);
		void SetSpotlightHotkeyInfo(string hotkeyInfo);
		void SetSpotlightRegionInfo(string title, Rectangle region);
		void RefreshZoomSettings();

		/// <summary>Avisa que a configuração foi corrigida no carregamento.</summary>
		void ShowConfigurationWarning(string details);

		Action ApplicationExitRequested { get; set; }
		Action FormActivated { get; set; }
		Action FormMinimized { get; set; }
		Action<ViewCloseRequest> FormCloseRequested { get; set; }
		Action ApplicationSettingsChanged { get; set; }
		Action ThumbnailsSizeChanged { get; set; }
		Action<string> ThumbnailStateChanged { get; set; }

		/// <summary>Usuário editou a label do cliente selecionado (título, texto).</summary>
		Action<string, string> ClientLabelChanged { get; set; }

		Action SpotlightClientsChanged { get; set; }
		Action<string> SpotlightClientSelected { get; set; }
		Action<string> ClearSpotlightRegionRequested { get; set; }
		Action DocumentationLinkActivated { get; set; }

		/// <summary>Usuário pediu para abrir o arquivo de configuração no editor.</summary>
		Action OpenConfigurationFileRequested { get; set; }

		/// <summary>Preenche a aba "Grupos" com o que está configurado.</summary>
		void SetCycleGroups(IReadOnlyList<CycleGroupSummary> groups);

		/// <summary>Usuário quer editar o grupo (duplo clique ou botão Editar).</summary>
		Action<int> EditCycleGroupRequested { get; set; }

		/// <summary>Usuário quer limpar o grupo.</summary>
		Action<int> ClearCycleGroupRequested { get; set; }

		/// <summary>Usuário quer configurar um grupo vazio.</summary>
		Action CreateCycleGroupRequested { get; set; }

		/// <summary>Abre o diálogo de edição; devolve null quando cancelado.</summary>
		CycleGroupEditModel EditCycleGroup(CycleGroupEditModel model);

		/// <summary>Mensagem curta (ex.: atalho repetido).</summary>
		void ShowGroupMessage(string message);
	}
}