using System;
using System.Windows.Forms;
using Rebex.Security.Cryptography;

namespace Rebex.TinySftpServer
{
	static class Program
	{
		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main()
		{
			// purchase a license for https://www.rebex.net/file-server/
			// or get your 30-day trial key at https://www.rebex.net/support/trial/
			Rebex.Licensing.Key = LicenseKey.Value;

			// display an error dialog when an unhandled error occurs
			AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
			{
				var ex = e.ExceptionObject as Exception;
				string message = (ex != null) ? ex.Message : string.Concat(e.ExceptionObject);
				MessageBox.Show("Error: " + message, "Rebex Tiny SFTP Server", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
			};

			// unless running on FIPS-only OS, register plugins if needed
			if (!CryptoHelper.UseFipsAlgorithmsOnly)
			{
				// register plugin for ML-DSA and ML-KEM if not supported by the OS
				if (!AsymmetricKeyAlgorithm.IsSupported(AsymmetricKeyAlgorithmId.MLDsa, "mldsa44", 0))
				{
					AsymmetricKeyAlgorithm.Register(MLKem.Create);
					AsymmetricKeyAlgorithm.Register(MLDsa.Create);
				}

				// register plugin for X25519 if not supported by the OS
				if (!AsymmetricKeyAlgorithm.IsSupported(AsymmetricKeyAlgorithmId.ECDH, "x25519", 0))
				{
					AsymmetricKeyAlgorithm.Register(Curve25519.Create);
				}
			}

			// enable styles and run the application
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new MainForm());
		}
	}
}
