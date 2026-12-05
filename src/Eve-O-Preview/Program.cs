using System;
using System.Windows.Forms;
using EveOPreview.Configuration;
using EveOPreview.Localization;
using EveOPreview.Presenters;
using EveOPreview.Services;
using EveOPreview.View;

namespace EveOPreview
{
	static class Program
	{
		/// <summary>The main entry point for the application.</summary>
		[STAThread]
		static void Main()
		{
			// Screening de instância única (SingleInstanceMutex); false significa
			// que outra instância já está em execução e não há nada a fazer.
			if (!SingleInstanceMutex.Acquire())
			{
				return;
			}

			ExceptionHandler handler = new ExceptionHandler();
			handler.SetupExceptionHandlers();

			IApplicationController controller = CompositionRoot.Create();

			// Antes de qualquer janela: o ResourceManager resolve pela CurrentUICulture
			// no momento em que o formulário é construído.
			Program.ApplyLanguage(controller);

			Program.InitializeWinForms();

			Application.SetCompatibleTextRenderingDefault(false);

			controller.Run<MainFormPresenter>();
		}

		private static void ApplyLanguage(IApplicationController controller)
		{
			try
			{
				IConfigurationStorage storage = controller.Create<IConfigurationStorage>();
				AppLanguage.Apply(AppLanguage.ReadFromConfigurationFile(storage.GetConfigurationFilePath()));
			}
			catch (Exception)
			{
				// Qualquer falha ao ler o idioma não impede o aplicativo de abrir.
				AppLanguage.Apply(AppLanguage.English);
			}
		}

		private static void InitializeWinForms()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
#if WINDOWS
			Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
#endif
		}

	}
}
