using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using AetherAndIron.Data;
using AetherAndIron.Models;
using AetherAndIron.Helpers;
using Microsoft.EntityFrameworkCore;

namespace AetherAndIron.ViewModels
{
    public class AdminDashboardViewModel : BaseViewModel
    {
        private readonly AetherDbContext _db;
        private readonly User _currentUser;

        // --- Role Flags ---
        public bool IsSuperAdmin => _currentUser.Role == "SuperAdmin";
        public bool IsAdmin => _currentUser.Role == "Admin";

        // --- Dashboard Metrics (Admin only) ---
        private decimal _dailyRevenue;
        public decimal DailyRevenue { get => _dailyRevenue; set => SetProperty(ref _dailyRevenue, value); }

        private int _totalSalesToday;
        public int TotalSalesToday { get => _totalSalesToday; set => SetProperty(ref _totalSalesToday, value); }

        private string _statusMessage = string.Empty;
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

        // --- Collections ---
        public ObservableCollection<Product> LowStockItems { get; } = new();
        public ObservableCollection<Product> ExpiringItems { get; } = new();
        public ObservableCollection<BestSellerEntry> BestSellers { get; } = new();
        public ObservableCollection<Product> AllProducts { get; } = new();
        public ObservableCollection<User> AllUsers { get; } = new();

        // --- Product CRUD State ---
        private Product _selectedProduct = new();
        public Product SelectedProduct { get => _selectedProduct; set => SetProperty(ref _selectedProduct, value); }

        private bool _isEditing;
        public bool IsEditing { get => _isEditing; set => SetProperty(ref _isEditing, value); }

        // --- User CRUD State ---
        private User _selectedUser = new();
        public User SelectedUser { get => _selectedUser; set => SetProperty(ref _selectedUser, value); }

        private bool _isEditingUser;
        public bool IsEditingUser { get => _isEditingUser; set => SetProperty(ref _isEditingUser, value); }

        // --- Commands ---
        public ICommand RefreshCommand { get; }
        public ICommand LogoutCommand { get; }

        // Product Commands
        public ICommand NewProductCommand { get; }
        public ICommand EditProductCommand { get; }
        public ICommand SaveProductCommand { get; }
        public ICommand DeleteProductCommand { get; }
        public ICommand CancelEditCommand { get; }

        // User Commands
        public ICommand NewUserCommand { get; }
        public ICommand EditUserCommand { get; }
        public ICommand SaveUserCommand { get; }
        public ICommand DeleteUserCommand { get; }
        public ICommand CancelUserEditCommand { get; }

        // --- Events ---
        public event Action? LogoutRequested;

        public AdminDashboardViewModel(User currentUser)
        {
            _currentUser = currentUser;
            _db = new AetherDbContext();

            RefreshCommand = new RelayCommand(async _ => await LoadDashboardDataAsync());
            LogoutCommand = new RelayCommand(_ => LogoutRequested?.Invoke());

            // Product Commands (Admin only)
            NewProductCommand = new RelayCommand(_ => StartNewProduct());
            EditProductCommand = new RelayCommand(p => StartEditProduct(p as Product), p => p is Product);
            SaveProductCommand = new RelayCommand(_ => SaveProductAsync(), _ => IsEditing);
            DeleteProductCommand = new RelayCommand(p => DeleteProductAsync(p as Product), p => p is Product);
            CancelEditCommand = new RelayCommand(_ => CancelEdit());

            // User Commands (SuperAdmin only)
            NewUserCommand = new RelayCommand(_ => StartNewUser());
            EditUserCommand = new RelayCommand(u => StartEditUser(u as User), u => u is User);
            SaveUserCommand = new RelayCommand(p => SaveUserAsync(p), _ => IsEditingUser);
            DeleteUserCommand = new RelayCommand(
                u => DeleteUserAsync(u as User),
                u => u is User user && user.Role != "SuperAdmin"
            );
            CancelUserEditCommand = new RelayCommand(_ =>
            {
                IsEditingUser = false;
                StatusMessage = "User edit cancelled.";
            });

            _ = LoadDashboardDataAsync();
        }

        private async System.Threading.Tasks.Task LoadDashboardDataAsync()
        {
            try
            {
                // SuperAdmin: sirf users load karo (SuperAdmin khud hide)
                if (IsSuperAdmin)
                {
                    var users = await _db.Users
                        .Where(u => u.Role != "SuperAdmin")
                        .ToListAsync();
                    AllUsers.Clear();
                    foreach (var u in users) AllUsers.Add(u);

                    StatusMessage = $"Staff data refreshed at {DateTime.Now:HH:mm:ss}";
                    return;
                }

                // Admin: inventory + sales data load karo
                var today = DateTime.Today;

                var todaySales = await _db.Sales
                    .Where(s => s.SaleDate.Date == today)
                    .ToListAsync();

                DailyRevenue = todaySales.Sum(s => s.TotalAmount);
                TotalSalesToday = todaySales.Count;

                var lowStock = await _db.Products
                    .Where(p => p.StockQuantity < 5)
                    .ToListAsync();
                LowStockItems.Clear();
                foreach (var p in lowStock) LowStockItems.Add(p);

                var all = await _db.Products
                    .OrderBy(p => p.Category)
                    .ToListAsync();
                AllProducts.Clear();
                foreach (var p in all) AllProducts.Add(p);

                StatusMessage = $"Inventory refreshed at {DateTime.Now:HH:mm:ss}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        // --- Product CRUD ---
        private void StartNewProduct()
        {
            SelectedProduct = new Product
            {
                Condition = "Pristine",
                Category = "Clockwork"
            };
            IsEditing = true;
        }

        private void StartEditProduct(Product? p)
        {
            if (p == null) return;

            SelectedProduct = new Product
            {
                ProductId = p.ProductId,
                ItemName = p.ItemName,
                Category = p.Category,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                Condition = p.Condition?.Trim() ?? "Pristine"
            };
            IsEditing = true;
        }

        private async void SaveProductAsync()
        {
            try
            {
                if (SelectedProduct.ProductId == 0)
                {
                    _db.Products.Add(SelectedProduct);
                }
                else
                {
                    var tracked = await _db.Products.FindAsync(SelectedProduct.ProductId);
                    if (tracked != null)
                    {
                        tracked.ItemName = SelectedProduct.ItemName;
                        tracked.Category = SelectedProduct.Category;
                        tracked.Price = SelectedProduct.Price;
                        tracked.StockQuantity = SelectedProduct.StockQuantity;
                        tracked.Condition = SelectedProduct.Condition;
                    }
                }

                await _db.SaveChangesAsync();
                IsEditing = false;
                StatusMessage = "Product saved successfully.";
                await LoadDashboardDataAsync();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Save error: {ex.Message}";
            }
        }

        private async void DeleteProductAsync(Product? p)
        {
            if (p == null) return;
            try
            {
                var tracked = await _db.Products.FindAsync(p.ProductId);
                if (tracked != null) _db.Products.Remove(tracked);
                await _db.SaveChangesAsync();
                await LoadDashboardDataAsync();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Delete error: {ex.Message}";
            }
        }

        private void CancelEdit()
        {
            IsEditing = false;
            StatusMessage = "Edit cancelled.";
        }

        // --- User CRUD ---
        private void StartNewUser()
        {
            SelectedUser = new User { Role = "Cashier", CreatedAt = DateTime.Now };
            IsEditingUser = true;
        }

        private void StartEditUser(User? u)
        {
            if (u == null) return;
            SelectedUser = new User
            {
                UserId = u.UserId,
                FullName = u.FullName,
                Username = u.Username,
                Role = u.Role?.Trim() ?? "Cashier",
                PhoneNumber = u.PhoneNumber,
                Password = u.Password,
                CreatedAt = u.CreatedAt
            };
            IsEditingUser = true;
        }

        private async void SaveUserAsync(object passwordBox)
        {
            try
            {
                var pb = passwordBox as System.Windows.Controls.PasswordBox;
                if (pb != null && !string.IsNullOrWhiteSpace(pb.Password))
                {
                    SelectedUser.Password = PasswordHasher.Hash(pb.Password);
                }

                if (SelectedUser.UserId == 0)
                {
                    _db.Users.Add(SelectedUser);
                }
                else
                {
                    var tracked = await _db.Users.FindAsync(SelectedUser.UserId);
                    if (tracked != null)
                    {
                        tracked.FullName = SelectedUser.FullName;
                        tracked.Username = SelectedUser.Username;
                        tracked.Role = SelectedUser.Role;
                        tracked.PhoneNumber = SelectedUser.PhoneNumber;
                        if (!string.IsNullOrEmpty(SelectedUser.Password))
                            tracked.Password = SelectedUser.Password;
                    }
                }

                await _db.SaveChangesAsync();
                IsEditingUser = false;
                await LoadDashboardDataAsync();
                StatusMessage = "User saved successfully.";
            }
            catch (Exception ex)
            {
                StatusMessage = "Error: " + ex.Message;
            }
        }

        private async void DeleteUserAsync(User? u)
        {
            if (u == null || u.Role == "SuperAdmin") return;
            try
            {
                // OPTION A: Sales history preserve karo, sirf UserId ko null karo
                // Isse FK_Sales_Users_UserId constraint violate nahi hoga
                var relatedSales = await _db.Sales
                    .Where(s => s.UserId == u.UserId)
                    .ToListAsync();

                foreach (var sale in relatedSales)
                    sale.UserId = null; // Sale model mein UserId int? hona chahiye

                var tracked = await _db.Users.FindAsync(u.UserId);
                if (tracked != null)
                    _db.Users.Remove(tracked);

                await _db.SaveChangesAsync();
                StatusMessage = "User removed successfully.";
                await LoadDashboardDataAsync();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Delete error: {ex.InnerException?.Message ?? ex.Message}";
            }
        }
    }

    public class BestSellerEntry
    {
        public string ProductName { get; set; } = string.Empty;
        public int TotalSold { get; set; }
        public decimal Revenue { get; set; }
    }
}