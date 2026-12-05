using EveOPreview.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace EveOPreview
{
	/// <summary>
	/// Captura de diagnóstico sob demanda (item da bandeja). Prima do ExceptionHandler:
	/// código direto, sem IoC, porque precisa funcionar mesmo com o aplicativo em estado
	/// ruim. Somente leitura: a captura não altera o estado do aplicativo.
	/// </summary>
	public static class DiagnosticsCapture
	{
		private const string DiagnosticsFolderName = "diagnosticos";
		private const int MetricsTailLines = 200;

		/// <summary>
		/// Estado interno do ThumbnailManager; o gerenciador se registra aqui na
		/// construção. Nulo quando nenhum gerenciador ainda foi criado.
		/// </summary>
		public static Func<string> ManagerSnapshotProvider;

		/// <summary>
		/// Caminho resolvido do log de métricas; nulo/vazio quando as métricas
		/// estão desligadas (definido pelo MetricsSetup).
		/// </summary>
		public static string MetricsSnapshotPath;

		/// <summary>
		/// Gera o dump, grava na subpasta de diagnósticos (pasta do aplicativo) e
		/// devolve o caminho. Retenção idêntica à dos crash logs: os 5 mais recentes.
		/// </summary>
		public static string Capture(string baseDirectory = null)
		{
			string directory = Path.Combine(baseDirectory ?? ExceptionHandler.GetLogDirectory(), DiagnosticsFolderName);

			string path = CrashLogNaming.NextPath(directory, DateTime.Now, ExceptionHandler.EnumerateCrashLogs(directory));

			File.WriteAllText(path, DiagnosticsCapture.BuildDump(), new UTF8Encoding(false));

			ExceptionHandler.PruneOldCrashLogs(directory);

			return path;
		}

		private static string BuildDump()
		{
			StringBuilder builder = new StringBuilder();

			builder.AppendLine("EVE-O Preview - diagnostico sob demanda");
			builder.AppendLine("=======================================");
			builder.AppendLine("Gerado (UTC): " + ExceptionHandler.FormatUtc(DateTime.UtcNow));
			builder.AppendLine("Versao do aplicativo: " + ExceptionHandler.GetApplicationVersion());
			builder.AppendLine("Runtime .NET: " + Environment.Version);
			builder.AppendLine("Arquitetura: " + RuntimeInformation.ProcessArchitecture);
			builder.AppendLine("Sistema: " + RuntimeInformation.OSDescription);
			builder.AppendLine("PID: " + Environment.ProcessId.ToString(CultureInfo.InvariantCulture));
			builder.AppendLine("Iniciado (UTC): " + ExceptionHandler.FormatUtc(ExceptionHandler.ProcessStartUtc));
			builder.AppendLine("Uptime: " + ExceptionHandler.FormatUptime(DateTime.UtcNow - ExceptionHandler.ProcessStartUtc));
			builder.AppendLine("Memoria de trabalho: " + ExceptionHandler.FormatWorkingSet());
			ExceptionHandler.AppendGuiResourceCounts(builder);
			builder.AppendLine();

			builder.AppendLine("== Estado do ThumbnailManager ==");
			builder.AppendLine(DiagnosticsCapture.SafeGet(
				() => DiagnosticsCapture.ManagerSnapshotProvider != null ? DiagnosticsCapture.ManagerSnapshotProvider() : null,
				"(sem gerenciador registrado)"));
			builder.AppendLine();

			builder.AppendLine("== Log de metricas (cauda de " + DiagnosticsCapture.MetricsTailLines.ToString(CultureInfo.InvariantCulture) + " linhas) ==");
			DiagnosticsCapture.AppendMetricsTail(builder);
			builder.AppendLine();

			builder.AppendLine("== Config (conteudo) ==");
			DiagnosticsCapture.AppendConfigContent(builder);
			builder.AppendLine();

			builder.AppendLine("== Operacoes recentes (AppOperationLog, mais antiga primeiro) ==");
			IReadOnlyList<OperationHistoryEntry> operations = AppOperationLog.Snapshot();
			if (operations.Count == 0)
			{
				builder.AppendLine("(nenhuma operacao registrada)");
			}
			else
			{
				foreach (OperationHistoryEntry operation in operations)
				{
					builder.AppendLine(
						ExceptionHandler.FormatUtc(operation.TimestampUtc)
						+ " "
						+ operation.Operation);
				}
			}

			return builder.ToString();
		}

		private static string SafeGet(Func<string> provider, string fallback)
		{
			try
			{
				string value = provider();
				return string.IsNullOrEmpty(value) ? fallback : value;
			}
			catch (Exception exception)
			{
				return fallback + " (" + exception.GetType().Name + ": " + exception.Message + ")";
			}
		}

		private static void AppendMetricsTail(StringBuilder builder)
		{
			string path = DiagnosticsCapture.MetricsSnapshotPath;

			try
			{
				if (string.IsNullOrEmpty(path) || !File.Exists(path))
				{
					builder.AppendLine("(metricas desligadas ou log indisponivel)");
					return;
				}

				string[] lines = File.ReadAllLines(path);

				builder.AppendLine("arquivo: " + path + " (" + lines.Length.ToString(CultureInfo.InvariantCulture) + " linhas)");

				int first = Math.Max(0, lines.Length - MetricsTailLines);
				for (int index = first; index < lines.Length; index++)
				{
					builder.AppendLine(lines[index]);
				}
			}
			catch (Exception exception)
			{
				builder.AppendLine("(falha ao ler o log de metricas: " + exception.GetType().Name + ": " + exception.Message + ")");
			}
		}

		private static void AppendConfigContent(StringBuilder builder)
		{
			string path = ExceptionHandler.GetConfigPath();

			builder.AppendLine("arquivo: " + path);

			try
			{
				if (!File.Exists(path))
				{
					builder.AppendLine("(config ausente)");
					return;
				}

				builder.AppendLine(File.ReadAllText(path));
			}
			catch (Exception exception)
			{
				builder.AppendLine("(falha ao ler a config: " + exception.GetType().Name + ": " + exception.Message + ")");
			}
		}
	}
}
