using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using AetherAndIron.Data;
using AetherAndIron.Helpers;
using AetherAndIron.Models;
using Microsoft.EntityFrameworkCore;

namespace AetherAndIron.ViewModels
{
    public class LoginViewModel : BaseViewModel, IDataErrorInfo
    {
        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isLoading;

        public string Username { get => _username; set => SetProperty(ref _username, value); }
        public string Password { get => _password; set => SetProperty(ref _password, value); }
        public string ErrorMessage { get => _errorMessage; set => SetProperty(ref _errorMessage, value); }
        public bool IsLoading { get => _isLoading; set => SetProperty(ref _isLoading, value); }

        public ICommand LoginCommand { get; }
        public event Action<User>? LoginSucceeded;




        public LoginViewModel()
        {
            
            LoginCommand = new RelayCommand(
                execute: parameter => ExecuteLoginAsync(parameter),
                canExecute: _ => !IsLoading);
        }



        private async void ExecuteLoginAsync(object parameter)
        {
            var passwordBox = parameter as System.Windows.Controls.PasswordBox;
            string actualPassword = passwordBox?.Password ?? string.Empty;

            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(actualPassword))
            {
                ErrorMessage = "Please correct the highlighted fields.";
                return;
            }

            IsLoading = true;
            ErrorMessage = string.Empty;

            try
            {
                using var db = new AetherDbContext();

                var user = await db.Users
                    .FirstOrDefaultAsync(u => u.Username.ToLower() == Username.ToLower());


                if (user == null || !PasswordHasher.Verify(actualPassword, user.Password))
                {
                    ErrorMessage = "⚗ Invalid credentials. The vault remains sealed.";
                    return;
                }

                LoginSucceeded?.Invoke(user);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Database error: {ex.Message}";
            }
            finally { IsLoading = false; }
        }

        public string this[string columnName] => columnName switch
        {
            nameof(Username) when string.IsNullOrWhiteSpace(Username) => "Name is required.",
            nameof(Password) when string.IsNullOrWhiteSpace(Password) => "Key is required.",
            _ => string.Empty
        };
        public string Error => string.Empty;
    }
}