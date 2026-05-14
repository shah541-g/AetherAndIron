using System.Windows;
using AetherAndIron.Data;
using Microsoft.EntityFrameworkCore;

namespace AetherAndIron
{

    public partial class App : Application
    {

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {

                using var db = new AetherDbContext();


                db.Database.Migrate();
            }
            catch (Exception ex)
            {

                MessageBox.Show(
                    $"⚗ The Vault is Sealed!\n\n" +
                    $"Cannot connect to the SQL Server database.\n\n" +
                    $"Please ensure:\n" +
                    $"• SQL Server is running\n" +
                    $"• The connection string in AetherDbContext is correct\n" +
                    $"• The AetherAndIron database exists or the account has CREATE DATABASE permission\n\n" +
                    $"Technical Details:\n{ex.Message}",
                    "Database Connection Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Shutdown(1); // Exit code 1 = error
            }
        }
    }
}
