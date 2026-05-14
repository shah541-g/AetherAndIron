using System.Windows;
using AetherAndIron.Models;
using AetherAndIron.ViewModels;

namespace AetherAndIron.Views
{
    
    public partial class LoginWindow : Window
    {

        public LoginWindow()
        {

            InitializeComponent();

            var viewModel = new LoginViewModel();
            DataContext = viewModel;

            viewModel.LoginSucceeded += OnLoginSucceeded;
        }


        private void OnLoginSucceeded(User user)
        {
            Window nextWindow;

            if (user.Role == "SuperAdmin")
            {
                nextWindow = new AdminDashboardWindow(user);
            }
            else if (user.Role == "Admin")
            {
                nextWindow = new AdminDashboardWindow(user);  // Admin bhi yahan
            }
            else
            {
                nextWindow = new SalesDashboardWindow(user);  // Cashier POS pe jata hai
            }

            nextWindow.Show();
            this.Close();
        }
    }
}
