using System;
using System.Threading;

namespace EveOPreview
{
	/// <summary>
	/// Mutex de instância única do aplicativo. Vive na Presentation para que o
	/// reinício (captura de diagnóstico → "reiniciar") consiga soltá-lo ANTES de
	/// abrir a nova instância — se soltar depois, a nova morre no screening.
	/// </summary>
	public static class SingleInstanceMutex
	{
		private const string MutexName = "EVE-O-Preview Single Instance Mutex";

		private static Mutex _mutex;

		/// <summary>
		/// Tenta se tornar a única instância. Devolve false quando outra
		/// instância já está em execução (o chamador deve encerrar).
		/// </summary>
		public static bool Acquire()
		{
			try
			{
				Mutex.OpenExisting(SingleInstanceMutex.MutexName);
				// Se OpenExisting não falhou, outra instância já está em execução.
				return false;
			}
			catch (UnauthorizedAccessException)
			{
				return false;
			}
			catch (Exception)
			{
				Mutex token = new Mutex(true, SingleInstanceMutex.MutexName, out bool acquired);

				if (!acquired)
				{
					return false;
				}

				SingleInstanceMutex._mutex = token;
				return true;
			}
		}

		/// <summary>Solta o mutex para permitir que uma nova instância inicie.</summary>
		public static void Release()
		{
			try
			{
				SingleInstanceMutex._mutex?.Dispose();
			}
			catch (Exception)
			{
				// O processo encerra logo em seguida; o OS limpa o mutex de qualquer forma.
			}

			SingleInstanceMutex._mutex = null;
		}
	}
}
