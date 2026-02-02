# Product Store Application

A console-based product management system demonstrating object-oriented programming principles in C#.

## Features

- **Product Management** - Add products with validated input
- **Category System** - Automatic categorisation based on product ID
- **Input Validation** - Range checking and format validation
- **Revenue Calculation** - Calculate total revenue across all products
- **Category Queries** - Filter and display products by category

## Product Categories

| Code | Category |
|------|----------|
| `e-` | Electronics |
| `b-` | Books |
| `a-` | Apparel |
| `t-` | Toys |
| `o-` | Others (default) |

## Product ID Format

Product IDs must follow the format: `c-99`
- First character: lowercase letter (category code)
- Second character: hyphen `-`
- Third & fourth: two digits (00-99)

Examples: `e-01` (Electronics), `b-42` (Books), `a-15` (Apparel)

## OOP Concepts Demonstrated

- **Encapsulation** - Private backing fields with public properties
- **Custom Property Setters** - Category name derived from ID prefix
- **Constructor Overloading** - Default and parameterised constructors
- **Static Members** - Shared category arrays and utility methods
- **Method Overriding** - Custom `ToString()` implementation

## Project Structure

```
product-store-app/
├── ProductStoreApp/
│   ├── Program.cs           # Main application and Product class
│   └── ProductStoreApp.csproj
└── README.md
```

## Class Design

```csharp
public class Product
{
    // Static category data
    public static string[] categoryCodes = { "e-", "b-", "a-", "t-", "o-" };
    public static string[] categoryNames = { "Electronics", "Books", "Apparel", "Toys", "Others" };

    // Properties
    public string ProductID { get; set; }      // Custom setter determines category
    public string ProductName { get; set; }
    public int ProductQuantity { get; set; }
    public double ProductPrice { get; set; }
    public string ProductCategoryName { get; }  // Read-only, set by ProductID

    // Methods
    public static void DisplayAllProducts(Product[] products);
    public static double CalculateRevenue(Product[] products);
}
```

## Requirements

- .NET 8.0 SDK

## Building & Running

```bash
cd ProductStoreApp
dotnet build
dotnet run
```

## Example Usage

```
How many products do you want to enter? 2

Product #1
Valid product categories:
  e- - Electronics
  b- - Books
  a- - Apparel
  t- - Toys
  o- - Others
Enter product ID (format c-99): e-01
Enter product name: Laptop
Enter quantity (1-1000): 5
Enter price (1-10000): 999.99

Product #2
Enter product ID (format c-99): b-42
Enter product name: Programming Book
Enter quantity (1-1000): 20
Enter price (1-10000): 49.99

--- Product List ---
ID: e-01, Category: Electronics, Name: Laptop, Qty: 5, Price: $999.99
ID: b-42, Category: Books, Name: Programming Book, Qty: 20, Price: $49.99

Total Revenue: $5999.75

--- Query Products by Category ---
Enter category code or 'exit': e-
Products in Electronics:
ID: e-01, Category: Electronics, Name: Laptop, Qty: 5, Price: $999.99
Total products: 1
```

## Input Validation Methods

| Method | Purpose |
|--------|---------|
| `InputValue(min, max)` | Validate integer within range |
| `InputDouble(min, max)` | Validate double within range |
| `CheckString(id)` | Validate product ID format |

## Author

Alexander Coombes

## License

MIT License
