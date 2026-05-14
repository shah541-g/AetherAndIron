using AetherAndIron.ViewModels;

namespace AetherAndIron.Models
{

    public class CartItem : BaseViewModel
    {

        public Product Product { get; set; } = null!;


        public string ItemName => Product?.ItemName ?? string.Empty;


        public decimal UnitPrice => Product?.Price ?? 0m;

        public string Category => Product?.Category ?? string.Empty;


        private int _quantity = 1;


        public int Quantity
        {
            get => _quantity;
            set
            {

                int clamped = Math.Max(1, Math.Min(value, Product?.StockQuantity ?? 1));
                if (SetProperty(ref _quantity, clamped))
                {

                    OnPropertyChanged(nameof(Subtotal));
                }
            }
        }

        public decimal Subtotal => UnitPrice * Quantity;
    }
}
