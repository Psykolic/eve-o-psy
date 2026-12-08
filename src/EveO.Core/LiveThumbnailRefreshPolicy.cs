namespace EveOPreview.Services
{
	/// <summary>
	/// Regras puras de atualização da miniatura DWM (issue #20).
	/// Ficam em EveO.Core para serem testáveis no Linux, sem WinForms.
	/// </summary>
	public static class LiveThumbnailRefreshPolicy
	{
		/// <summary>
		/// Indica se um refresh deve registrar uma nova miniatura no DWM.
		/// Sem miniatura ou com o registro inválido sempre registra; com um
		/// registro válido só um refresh forçado registra — e nunca quando as
		/// previews estão desativadas, caso em que o registro atual é mantido.
		/// </summary>
		public static bool ShouldRegister(bool hasThumbnail, bool isThumbnailValid, bool forceRefresh, bool preventPreviews)
		{
			if (!hasThumbnail || !isThumbnailValid)
			{
				return true;
			}

			return forceRefresh && !preventPreviews;
		}

		/// <summary>
		/// Indica se a miniatura recém-registrada pode substituir a atual. Um candidato
		/// ausente ou inválido nunca substitui: manter o registro anterior evita deixar
		/// a miniatura morta quando o registro novo falha (issue #20).
		/// </summary>
		public static bool ShouldPublishThumbnail(bool hasCandidate, bool candidateIsValid)
		{
			return hasCandidate && candidateIsValid;
		}
	}
}
