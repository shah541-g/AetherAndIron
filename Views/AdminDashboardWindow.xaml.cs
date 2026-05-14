using AetherAndIron.ViewModels;
using System.Windows;

namespace AetherAndIron.Views
{
    public partial class AdminDashboardWindow : Window
    {
        public AdminDashboardWindow(AetherAndIron.Models.User currentUser)
        {
            InitializeComponent();
            var vm = new AdminDashboardViewModel(currentUser);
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