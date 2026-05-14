using AetherAndIron.ViewModels;
using System.Windows;

namespace AetherAndIron.Views
{
    public partial class SalesDashboardWindow : Window
    {
        public SalesDashboardWindow(AetherAndIron.Models.User currentUser)
        {
            InitializeComponent();
            var vm = new SalesDashboardViewModel(currentUser);
            DataContext = vm;

            // Handle Logout
            vm.LogoutRequested += () => {
                var login = new LoginWindow();
                login.Show();
                this.Close();
            };
        }
    }
}