using System;
using System.Globalization;
using System.IO;
using Newtonsoft.Json.Linq;

namespace EveOPreview.Localization
{
	/// <summary>
	/// Idiomas que a interface aceita hoje. A cultura de UI e a única alterada:
	/// a <see cref="CultureInfo.CurrentCulture"/> (formatos de número e data) fica como está.
	/// </summary>
	public static class AppLanguage
	{
		public const string English = "en-US";

		public const string BrazilianPortuguese = "pt-BR";

		/// <summary>
		/// Traduz o valor gravado na configuração para uma cultura suportada.
		/// Qualquer coisa diferente de "pt-BR" (inclusive nulo ou vazio) cai em inglês.
		/// </summary>
		public static CultureInfo Resolve(string language)
		{
			bool isPortuguese = string.Equals(
				(language ?? string.Empty).Trim(),
				AppLanguage.BrazilianPortuguese,
				StringComparison.OrdinalIgnoreCase);

			return CultureInfo.GetCultureInfo(isPortuguese ? AppLanguage.BrazilianPortuguese : AppLanguage.English);
		}

		/// <summary>Valor canônico do idioma, pronto para ser gravado de volta no arquivo.</summary>
		public static string Normalize(string language)
		{
			return AppLanguage.Resolve(language).Name;
		}

		/// <summary>
		/// Aplica o idioma na thread atual e nas próximas. Chamar antes de construir as
		/// janelas: o <c>ResourceManager</c> resolve pela cultura de UI no momento da criação.
		/// </summary>
		public static void Apply(string language)
		{
			CultureInfo culture = AppLanguage.Resolve(language);

			CultureInfo.CurrentUICulture = culture;
			CultureInfo.DefaultThreadCurrentUICulture = culture;
		}

		/// <summary>
		/// Lê apenas a chave <c>Language</c> do arquivo de configuração, sem carregar o
		/// restante. Arquivo ausente, JSON inválido ou valor desconhecido resultam em
		/// "en-US" — o idioma nunca impede o aplicativo de abrir.
		/// </summary>
		public static string ReadFromConfigurationFile(string path)
		{
			try
			{
				if (string.IsNullOrEmpty(path) || !File.Exists(path))
				{
					return AppLanguage.English;
				}

				JObject parsed = JObject.Parse(File.ReadAllText(path));
				return AppLanguage.Normalize(parsed.Value<string>("Language"));
			}
			catch (Exception)
			{
				return AppLanguage.English;
			}
		}
	}
}
