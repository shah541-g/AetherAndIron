using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using AetherAndIron.Data;
using AetherAndIron.Models;
using AetherAndIron.Services;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.IO;

namespace AetherAndIron.ViewModels
{
    public class SalesDashboardViewModel : BaseViewModel
    {
        private readonly AetherDbContext _db;
        private readonly User _currentUser;
        private string _searchText = string.Empty;
        private string _statusMessage = string.Empty;
        private bool _isBusy;
        private List<Product> _allProducts = new();
        private string _lastInvoicePath = string.Empty;

        // Properties
        public string CashierName => _currentUser.FullName;
        public string LastInvoicePath { get => _lastInvoicePath; set => SetProperty(ref _lastInvoicePath, value); }
        public string SearchText { get => _searchText; set { if (SetProperty(ref _searchText, value)) ApplyFilter(); } }
        public ObservableCollection<Product> FilteredProducts { get; } = new();
        public ObservableCollection<CartItem> CartItems { get; } = new();
        public decimal GrandTotal => CartItems.Sum(ci => ci.Subtotal);
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }
        public bool IsBusy { get => _isBusy; set => SetProperty(ref _isBusy, value); }

        // Commands
        public ICommand AddToCartCommand { get; }
        public ICommand RemoveFromCartCommand { get; }
        public ICommand ClearCartCommand { get; }
        public ICommand FinalizeSaleCommand { get; }
        public ICommand OpenLastInvoiceCommand { get; }
        public ICommand LogoutCommand { get; } 

        // Events
        public event Action? LogoutRequested; 

        public SalesDashboardViewModel(User currentUser)
        {
            _currentUser = currentUser;
            _db = new AetherDbContext();

            AddToCartCommand = new RelayCommand(p => AddToCart(p as Product), p => p is Product && !IsBusy && (p as Product)!.StockQuantity > 0);
            RemoveFromCartCommand = new RelayCommand(p => RemoveFromCart(p as CartItem), _ => !IsBusy);
            ClearCartCommand = new RelayCommand(_ => ClearCart(), _ => CartItems.Count > 0 && !IsBusy);
            FinalizeSaleCommand = new RelayCommand(_ => FinalizeSaleAsync(), _ => CartItems.Count > 0 && !IsBusy);
            OpenLastInvoiceCommand = new RelayCommand(_ => OpenInvoiceFile(LastInvoicePath), _ => !string.IsNullOrEmpty(LastInvoicePath));

            // Logout logic
            LogoutCommand = new RelayCommand(_ => LogoutRequested?.Invoke());

            _ = LoadProductsAsync();
        }

        private async System.Threading.Tasks.Task LoadProductsAsync()
        {
            IsBusy = true;
            try
            {
                _allProducts = await _db.Products.OrderBy(p => p.Category).ThenBy(p => p.ItemName).ToListAsync();
                ApplyFilter();
                StatusMessage = $"⚙ {_allProducts.Count} artifacts loaded.";
            }
            catch (Exception ex) { StatusMessage = $"Error: {ex.Message}"; }
            finally { IsBusy = false; }
        }

        private void ApplyFilter()
        {
            FilteredProducts.Clear();
            var results = string.IsNullOrWhiteSpace(SearchText) ? _allProducts : _allProducts.Where(p => p.ItemName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || p.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            foreach (var p in results) FilteredProducts.Add(p);
        }

        private void AddToCart(Product? product)
        {
            if (product == null) return;
            var existing = CartItems.FirstOrDefault(ci => ci.Product.ProductId == product.ProductId);
            if (existing != null) existing.Quantity++;
            else { var item = new CartItem { Product = product, Quantity = 1 }; item.PropertyChanged += CartItem_PropertyChanged; CartItems.Add(item); }
            OnPropertyChanged(nameof(GrandTotal));
            StatusMessage = $"✓ Added: {product.ItemName}";
        }

        private void CartItem_PropertyChanged(object? sender, PropertyChangedEventArgs e) { if (e.PropertyName is nameof(CartItem.Subtotal) or nameof(CartItem.Quantity)) OnPropertyChanged(nameof(GrandTotal)); }
        private void RemoveFromCart(CartItem? item) { if (item == null) return; item.PropertyChanged -= CartItem_PropertyChanged; CartItems.Remove(item); OnPropertyChanged(nameof(GrandTotal)); }
        private void ClearCart() { foreach (var item in CartItems) item.PropertyChanged -= CartItem_PropertyChanged; CartItems.Clear(); OnPropertyChanged(nameof(GrandTotal)); StatusMessage = "Cart cleared."; }

        private async void FinalizeSaleAsync()
        {
            IsBusy = true;
            StatusMessage = "⚙ Finalizing sale...";
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () => {
                await using var tx = await _db.Database.BeginTransactionAsync();
                try
                {
                    var sale = new Sale { UserId = _currentUser.UserId, SaleDate = DateTime.Now, TotalAmount = GrandTotal };
                    _db.Sales.Add(sale); await _db.SaveChangesAsync();
                    foreach (var item in CartItems)
                    {
                        _db.SaleDetails.Add(new SaleDetail { SaleId = sale.SaleId, ProductId = item.Product.ProductId, Quantity = item.Quantity, UnitPrice = item.UnitPrice, Subtotal = item.Subtotal });
                        var dbProd = await _db.Products.FindAsync(item.Product.ProductId);
                        if (dbProd != null) dbProd.StockQuantity -= item.Quantity;
                    }
                    await _db.SaveChangesAsync();
                    string relativePath = InvoiceService.GenerateInvoice(sale, CartItems.ToList(), _currentUser);
                    sale.InvoicePath = relativePath;
                    LastInvoicePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
                    await _db.SaveChangesAsync(); await tx.CommitAsync();
                    StatusMessage = $"✓ Sale #{sale.SaleId} complete!";
                    OpenInvoiceFile(LastInvoicePath);
                    Application.Current.Dispatcher.Invoke(ClearCart);
                    await LoadProductsAsync();
                }
                catch (Exception ex) { await tx.RollbackAsync(); StatusMessage = $"✗ Failed: {ex.Message}"; }
                finally { IsBusy = false; }
            });
        }

        private void OpenInvoiceFile(string path)
        {
            try { if (File.Exists(path)) Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); }
            catch (Exception ex) { StatusMessage = $"Error opening PDF: {ex.Message}"; }
        }
    }
}