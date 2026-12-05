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

		public static string DiagnosticsCapturedMessage => AppStrings.GetString("Diagnostics.CapturedMessage");

		public static string DiagnosticsRestartQuestion => AppStrings.GetString("Diagnostics.RestartQuestion");

		public static string DiagnosticsCaptureFailed => AppStrings.GetString("Diagnostics.CaptureFailed");

		/// <summary>Chave exibida antes da mensagem de config não carregada.</summary>
		public static string ConfigurationSection => AppStrings.GetString("Configuration.Section");

		public static string ConfigurationNotLoaded => AppStrings.GetString("Configuration.NotLoaded");

		public static string ConfigurationReadFailed => AppStrings.GetString("Configuration.ReadFailed");

		public static string ConfigurationInvalidJson => AppStrings.GetString("Configuration.InvalidJson");

		public static string ConfigurationQuarantinedSuffix => AppStrings.GetString("Configuration.QuarantinedSuffix");

		public static string ConfigurationUnexpectedType => AppStrings.GetString("Configuration.UnexpectedType");

		public static string ConfigurationValueOutOfRange => AppStrings.GetString("Configuration.ValueOutOfRange");

		public static string ConfigurationPercentOutOfRange => AppStrings.GetString("Configuration.PercentOutOfRange");

		public static string ConfigurationUpstreamImportedSingle => AppStrings.GetString("Configuration.UpstreamImportedSingle");

		public static string ConfigurationUpstreamImportedMany => AppStrings.GetString("Configuration.UpstreamImportedMany");

		/// <summary>
		/// Formata um texto de recurso sem separador de milhar: os números citados são os
		/// do arquivo de configuração e precisam bater com o JSON em qualquer idioma.
		/// </summary>
		public static string Format(string format, params object[] args)
		{
			return string.Format(CultureInfo.InvariantCulture, format, args);
		}

		private static string GetString(string name)
		{
			// Sem tradução: devolve a chave em vez de null para nunca sumir com o texto.
			return AppStrings.ResourceManager.GetString(name, CultureInfo.CurrentUICulture) ?? name;
		}
	}
}
