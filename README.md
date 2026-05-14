# ⚙ Aether & Iron — Steampunk Boutique POS System

> *"Purveyors of Rare Clockwork, Alchemical Curiosities & Aetheric Relics"*

A full-featured Windows desktop Point-of-Sale and inventory management system built with **C# / WPF / .NET 8**, following the **MVVM** architecture pattern.

---

## 📁 Project Structure

```
AetherAndIron/
│
├── Models/                  ← Data layer: EF Core entity classes
│   ├── User.cs              — Staff account (username, hashed password, role)
│   ├── Product.cs           — Artifact in the inventory catalogue
│   ├── Sale.cs              — Completed transaction header + SaleDetail line items
│   └── CartItem.cs          — Temporary UI model for the POS cart (not persisted directly)
│
├── ViewModels/              ← Business logic layer (no UI code here)
│   ├── BaseViewModel.cs     — Abstract base: implements INotifyPropertyChanged
│   ├── RelayCommand.cs      — ICommand wrapper so buttons bind to ViewModel methods
│   ├── LoginViewModel.cs    — Login form logic + IDataErrorInfo validation
│   ├── SalesDashboardViewModel.cs  — POS cart, search, checkout, invoice generation
│   └── AdminDashboardViewModel.cs  — Analytics, alerts, product CRUD
│
├── Views/                   ← Presentation layer: XAML windows only
│   ├── LoginWindow.xaml/.cs           — First window (authentication)
│   ├── SalesDashboardWindow.xaml/.cs  — POS for Cashier / Admin
│   └── AdminDashboardWindow.xaml/.cs  — Archivist's analytics panel (SuperAdmin only)
│
├── Data/                    ← Database access layer
│   └── AetherDbContext.cs   — EF Core DbContext: defines tables and relationships
│
├── Services/                ← Infrastructure / output concerns
│   └── InvoiceService.cs    — Generates themed PDF invoices using QuestPDF
│
├── Helpers/                 ← Reusable utility classes
│   ├── PasswordHasher.cs    — SHA-256 password hashing (never store plain text)
│   ├── PasswordBoxHelper.cs — Attached property enabling MVVM binding on PasswordBox
│   └── Converters.cs        — BoolToVisibilityConverter, GoldAmountConverter
│
├── Migrations/              ← EF Core database migration files (auto-generated)
│   ├── 20240101000000_InitialCreate.cs  — Creates all 4 tables
│   └── AetherDbContextModelSnapshot.cs  — EF's snapshot of current schema state
│
├── Resources/               ← Static assets (icons, images)
│
├── Invoices/                ← PDF invoices are saved here at runtime (auto-created)
│
├── App.xaml                 — Global styles, colours, converters, control templates
├── App.xaml.cs              — Application startup: runs DB migrations before first window
├── appsettings.json         — Connection string configuration
├── AetherAndIron.csproj     — Project file: NuGet packages, target framework
├── DatabaseSchema.sql       — Raw SQL to create the database manually (alternative to migrations)
└── README.md                — This file
```

---

## 🏗️ Architecture: MVVM Pattern

```
┌─────────────┐     binds to      ┌──────────────────┐     queries    ┌──────────────┐
│    VIEW      │ ◄──────────────── │   VIEW MODEL      │ ─────────────► │    MODEL     │
│  (XAML)      │                   │  (C# classes)     │                │ (EF Entities)│
│              │  raises events    │                   │  EF Core       │              │
│  No logic    │ ───────────────►  │  All UI logic     │ ◄────────────► │  SQL Server  │
└─────────────┘                   └──────────────────┘                └──────────────┘
```

| Layer | Folder | Responsibility |
|---|---|---|
| **Model** | `/Models` | Pure data classes. No UI code. Maps 1:1 to DB tables. |
| **ViewModel** | `/ViewModels` | All business logic. Knows nothing about XAML controls. |
| **View** | `/Views` | XAML only. Code-behind limited to `DataContext` setup and navigation. |
| **Data** | `/Data` | EF Core DbContext. The only place that knows about SQL Server. |
| **Services** | `/Services` | Side-effect actions (PDF generation). Keeps ViewModels clean. |

---

## 🗄️ Database Schema

```
Users ──────────────────────────────────────────────────┐
│ UserId PK │ Username (unique) │ Password (SHA-256)    │
│ FullName  │ Role              │ Age │ PhoneNumber      │
└────────────────────────────────────────────────────────┘
                │ (one user processes many sales)
                ▼
Sales ──────────────────────────────────────────────────┐
│ SaleId PK │ UserId FK │ SaleDate │ TotalAmount        │
│ InvoicePath                                           │
└────────────────────────────────────────────────────────┘
                │ (one sale has many line items)
                ▼
SaleDetails ────────────────────────────────────────────┐
│ DetailId PK │ SaleId FK │ ProductId FK                │
│ Quantity    │ UnitPrice  │ Subtotal                   │
└────────────────────────────────────────────────────────┘
                ▲
                │ (one product appears in many line items)
Products ───────────────────────────────────────────────┐
│ ProductId PK │ ItemName    │ Category                 │
│ Price        │ StockQuantity│ ExpiryDate (nullable)   │
│ ArtifactPowerLevel (nullable) │ Condition             │
└────────────────────────────────────────────────────────┘
```

**Foreign Key Behaviour:**
- `Sales.UserId` → `RESTRICT` (cannot delete a user who has processed sales)
- `SaleDetails.SaleId` → `CASCADE` (deleting a Sale removes its line items)
- `SaleDetails.ProductId` → `RESTRICT` (cannot delete a product with sales history)

---

## 🚀 Quick Start

### Prerequisites
- Visual Studio 2022 (or VS Code with C# extension)
- .NET 8 SDK
- SQL Server 2019+ (or SQL Server Express — free)

### Steps

**1. Clone / open the project**
```bash
git clone https://github.com/shah541-g/AetherAndIron.git
cd AetherAndIron
```

**2. Update the connection string** in `appsettings.json`:
```json
"AetherDb": "Server=YOUR_SERVER_NAME;Database=AetherAndIron;Trusted_Connection=True;TrustServerCertificate=True;"
```

**3. Restore NuGet packages**
```bash
dotnet restore
```

**4. Apply database migrations** (creates the database automatically):
```bash
dotnet ef database update
```
> Or simply run the app — `App.xaml.cs` calls `db.Database.Migrate()` on startup.

**5. Build and run**
```bash
dotnet run
```

### Default Login Credentials

| Role | Username | Password |
|---|---|---|
| Super Admin | `superadmin` | `admin123` |
| Cashier | `cashier1` | `admin123` |

> ⚠️ Change these passwords immediately in a production environment!

---

## 🔐 Security Notes

- **Passwords are never stored in plain text.** The `PasswordHasher` class hashes every password with SHA-256 before storing or comparing.
- **For production**, upgrade to `bcrypt` or `Argon2` which include salting and are specifically designed for password storage. SHA-256 is used here for simplicity and instructor transparency.
- **SQL injection** is impossible — all database queries use EF Core's parameterised LINQ, never raw string concatenation.

---

## 🖨️ PDF Invoice Generation

Invoices are saved to the `Invoices/` folder in the application directory.

- File naming: `INV-0001.pdf`, `INV-0042.pdf`, etc.
- Library: **QuestPDF** (community edition — free for open source)
- Theme: Dark midnight blue background with gold text ("Certificate of Acquisition")
- The file path is stored in the `Sales.InvoicePath` column for later retrieval

---

## 📦 NuGet Packages Used

| Package | Purpose |
|---|---|
| `Microsoft.EntityFrameworkCore` | ORM framework — maps C# classes to SQL tables |
| `Microsoft.EntityFrameworkCore.SqlServer` | SQL Server database provider for EF Core |
| `Microsoft.EntityFrameworkCore.Design` | CLI tools for generating migrations |
| `QuestPDF` | PDF invoice generation with fluent C# API |
| `Microsoft.Extensions.DependencyInjection` | Dependency injection container |
| `Microsoft.Extensions.Configuration.Json` | Reading `appsettings.json` |

---

## 🎨 UI Theme

The application uses a **"Midnight Blue and Gold"** / **"Dark Industrial"** steampunk theme:

| Token | Colour | Usage |
|---|---|---|
| `PrimaryBg` | `#0D1B2A` | Main window background |
| `SidebarBg` | `#0A1520` | Navigation sidebar |
| `CardBg` | `#162030` | DataGrid / card backgrounds |
| `GoldAccent` | `#C9A84C` | Headings, buttons, highlights |
| `GoldLight` | `#E8C97A` | Hover states |
| `ErrorRed` | `#C0392B` | Validation errors, danger buttons |
| `WarningAmber` | `#E67E22` | Low-stock alerts |
| `SuccessGreen` | `#27AE60` | Success status messages |

All colours are defined as `SolidColorBrush` resources in `App.xaml` and referenced by name throughout all XAML files. To change the entire theme, edit only `App.xaml`.

---

## 🧪 How Validation Works

The `LoginViewModel` implements `IDataErrorInfo`:

```csharp
// WPF calls this automatically after each bound property changes
public string this[string columnName]
{
    get => columnName switch
    {
        nameof(Username) when string.IsNullOrWhiteSpace(Username)
            => "A name is required to enter the archives.",
        nameof(Password) when string.IsNullOrWhiteSpace(Password)
            => "The vault key cannot be empty.",
        _ => string.Empty   // No error
    };
}
```

In XAML, enabling this requires only `ValidatesOnDataErrors=True`:
```xml
<TextBox Text="{Binding Username, ValidatesOnDataErrors=True}" />
```

WPF reads the error string, sets `Validation.HasError = True`, and the `App.xaml` trigger turns the border red — **no code-behind required**.

---

## 📝 MVVM Principle Demonstrated

```
❌ WRONG — logic in code-behind (tightly coupled to UI)
private void LoginButton_Click(object sender, RoutedEventArgs e)
{
    var user = db.Users.Find(Username.Text);  // Accesses XAML control directly
    if (user == null) ErrorLabel.Content = "Wrong!"; // Manipulates UI directly
}

✅ CORRECT — logic in ViewModel (independently testable)
public ICommand LoginCommand { get; }
// In ViewModel: checks credentials, raises LoginSucceeded event
// View subscribes to event and opens the next window
```

---

## 📖 Further Reading

- [Microsoft MVVM documentation](https://docs.microsoft.com/en-us/dotnet/architecture/maui/mvvm)
- [Entity Framework Core docs](https://docs.microsoft.com/en-us/ef/core/)
- [QuestPDF documentation](https://www.questpdf.com/documentation/)
- [WPF Data Binding overview](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/data/data-binding-overview)

---

*Built with ☕ and excessive amounts of aetheric energy.*
