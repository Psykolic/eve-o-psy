using System;
using System.Drawing;
using EveOPreview.Configuration;
using EveOPreview.Services;

namespace EveOPreview.View
{
	sealed class LiveThumbnailView : ThumbnailView
	{
		#region Private fields
		private IDwmThumbnail _thumbnail;
		private Point _startLocation;
		private Point _endLocation;
		private IThumbnailConfiguration _config;
		#endregion

		public LiveThumbnailView(IWindowManager windowManager, IThumbnailConfiguration config, IThumbnailManager thumbnailManager)
			: base(windowManager, config, thumbnailManager)
		{
			this._startLocation = new Point(0, 0);
			this._endLocation = new Point(this.ClientSize);
			this._config = config;
		}

		protected override void RefreshThumbnail(bool forceRefresh)
		{
			IDwmThumbnail currentThumbnail = this._thumbnail;

			// Com as previews desativadas um refresh forçado mantém o registro atual:
			// descartá-lo sem registrar um substituto deixava a miniatura morta para
			// sempre (issue #20). Registro ausente ou inválido sempre é refeito.
			if (!LiveThumbnailRefreshPolicy.ShouldRegister(
				currentThumbnail != null,
				currentThumbnail != null && currentThumbnail.IsValid,
				forceRefresh,
				this.IsPreventPreviews()))
			{
				return;
			}

			// To prevent flickering the old broken thumbnail is removed AFTER the new shiny one is created
			if (!this.RegisterThumbnail())
			{
				// Registro novo falhou: mantém o atual em vez de publicar um substituto
				// inválido e descartar o que ainda funciona (issue #20).
				return;
			}

			if (!ReferenceEquals(currentThumbnail, this._thumbnail))
			{
				currentThumbnail?.Dispose();
			}
		}

		protected override void ResizeThumbnail(int baseWidth, int baseHeight, int highlightWidthTop, int highlightWidthRight, int highlightWidthBottom, int highlightWidthLeft)
		{
			if ((this._thumbnail == null) || !this._thumbnail.IsValid)
			{
				return; // Registro descartado: não há miniatura para redimensionar (issue #20)
			}

			var left = 0 + highlightWidthLeft;
			var top = 0 + highlightWidthTop;
			var right = baseWidth - highlightWidthRight;
			var bottom = baseHeight - highlightWidthBottom;

			if ((this._startLocation.X == left) && (this._startLocation.Y == top) && (this._endLocation.X == right) && (this._endLocation.Y == bottom))
			{
				return; // No update required
			}
			this._startLocation = new Point(left, top);
			this._endLocation = new Point(right, bottom);

			this._thumbnail.Move(left, top, right, bottom);
			this._thumbnail.Update();
		}

		private bool RegisterThumbnail()
		{
			IDwmThumbnail candidate = this.WindowManager.GetLiveThumbnail(this.Handle, this.Id);
			if (candidate != null)
			{
				if (!this.SourceRegion.IsEmpty)
				{
					candidate.SetSourceRegion(this.SourceRegion);
				}

				candidate.Move(this._startLocation.X, this._startLocation.Y, this._endLocation.X, this._endLocation.Y);
				candidate.Update();
			}

			return TryPublishThumbnail(ref this._thumbnail, candidate);
		}

		/// <summary>
		/// Publica o candidato só se ele tiver um registro válido; caso contrário o
		/// registro atual é mantido e o candidato é descartado (issue #20).
		/// </summary>
		internal static bool TryPublishThumbnail(ref IDwmThumbnail current, IDwmThumbnail candidate)
		{
			if (!LiveThumbnailRefreshPolicy.ShouldPublishThumbnail(candidate != null, candidate != null && candidate.IsValid))
			{
				candidate?.Dispose();
				return false;
			}

			current = candidate;
			return true;
		}

		protected override void OnSourceRegionChanged()
		{
			this.Refresh(true);
		}

		public override void Close()
		{
			this._thumbnail?.Dispose();
			this._thumbnail = null;

			base.Close();
		}
	}
}
