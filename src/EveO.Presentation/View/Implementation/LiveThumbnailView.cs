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
			// Sem registro, ou com refresh forçado e previews ativas, uma nova
			// miniatura substitui a atual. Com previews desativadas o refresh
			// forçado mantém o registro: descartá-lo sem substituto deixava a
			// view referenciando uma miniatura já liberada (issue #20).
			bool registerThumbnail = (this._thumbnail == null) || forceRefresh && ! this.IsPreventPreviews();

			// To prevent flickering the old broken thumbnail is removed AFTER the new shiny one is created
			IDwmThumbnail obsoleteThumbnail = registerThumbnail ? this._thumbnail : null;

			if (registerThumbnail)
			{
				this.RegisterThumbnail();
			}
			
			obsoleteThumbnail?.Dispose();
		}

		protected override void ResizeThumbnail(int baseWidth, int baseHeight, int highlightWidthTop, int highlightWidthRight, int highlightWidthBottom, int highlightWidthLeft)
		{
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

		private void RegisterThumbnail()
		{
			this._thumbnail = this.WindowManager.GetLiveThumbnail(this.Handle, this.Id);
			if (!this.SourceRegion.IsEmpty)
			{
				this._thumbnail.SetSourceRegion(this.SourceRegion);
			}

			this._thumbnail.Move(this._startLocation.X, this._startLocation.Y, this._endLocation.X, this._endLocation.Y);
			this._thumbnail.Update();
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
