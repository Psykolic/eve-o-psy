using System.Globalization;
using System.Resources;

namespace EveOPreview.Localization
{
	/// <summary>
	/// Textos de interface que precisam existir no Core para serem testados no gate
	/// (mensagens do handler de exceção, usado antes de a UI estar disponível).
	/// </summary>
	public static class AppStrings
	{
		private const string ResourceBaseName = "EveOPreview.Localization.AppStrings";

		public static ResourceManager ResourceManager { get; } =
			new ResourceManager(ResourceBaseName, typeof(AppStrings).Assembly);

		public static string ExceptionMessage => AppStrings.GetString("ExceptionHandler.ExceptionMessage");

		public static string CrashLogLabel => AppStrings.GetString("ExceptionHandler.CrashLogLabel");

		private static string GetString(string name)
		{
			// Sem tradução: devolve a chave em vez de null para nunca sumir com o texto.
			return AppStrings.ResourceManager.GetString(name, CultureInfo.CurrentUICulture) ?? name;
		}
	}
}
