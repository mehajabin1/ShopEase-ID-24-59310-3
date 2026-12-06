# ShopEase - Lab 10: CRUD with DataGridView and SQL Server

**Student:** Jannatul Mehajabin Momo  
**ID:** 24-59310-3  
**University:** American International University-Bangladesh (AIUB), Department of CSE  
**Course:** CSC 2210 - Object Oriented Programming 2 (Lab), Fall 2026-2027  
**Demo video:** https://youtu.be/zKpD181Cqp0?si=L0lFT4GFqckCx8Ci

A Windows Forms (C#, .NET Framework 4.8) desktop application. It is the **Shop Owner's product management screen** of ShopEase, a mini marketplace. A shop owner can view, search, add, update and delete **only his own products** in a SQL Server database.

---

## Features

| # | Feature | How it works |
|---|---------|--------------|
| 1 | **Read** products in a `DataGridView` | Loaded from SQL Server (`JOIN` with Categories), readable headers, hidden id column, prices formatted `N2`, dates formatted |
| 2 | **Create** a product | Parameterized `INSERT`; inputs validated by the `Product` class |
| 3 | **Update** a product | Click a row, it loads into the inputs, edit, press Update |
| 4 | **Delete** a product | Asks for confirmation; a product that is already in an order cannot be deleted (SQL error **547**) and the user gets a clear message |
| 5 | **Search** while typing | `LIKE` on name and brand with a parameter |
| 6 | **Low-stock alert** | Rows with `Stock < MinStock` are painted light red, status bar shows the count, menu *Reports > Show low-stock products* |
| 7 | **Category ComboBox from a table** | `DisplayMember` = CategoryName, `ValueMember` = CategoryId |
| 8 | **Data isolation** | Every query has `ShopId = @shopId`; owner A can never see or change owner B's products |
| 9 | **Validation + exception handling** | Setters throw `ArgumentException`; `SqlException` is caught and shown as a friendly message |

## OOP concepts used

- **Encapsulation** - `Product` validates price, stock and name inside property setters.
- **Separation of concerns** - `Forms` (UI only), `Models` (rules), `Data` (all SQL).
- **Reusable database class** - `DbHelper` with `GetDataTable`, `ExecuteNonQuery`, `ExecuteScalar` (`params SqlParameter[]`).
- **Security** - every SQL statement is parameterized (no SQL injection).

## Project structure

```
Lab10_24-59310-3/
├── database/
│   └── schema.sql              <- CREATE DATABASE, 7 tables, constraints, sample data
├── ShopEase/
│   ├── App.config              <- connection string (only place it appears)
│   ├── Program.cs
│   ├── Data/
│   │   ├── DbHelper.cs         <- the ONLY class that creates SqlConnection
│   │   ├── ProductRepository.cs<- all product SQL (CRUD + search)
│   │   └── ShopRepository.cs
│   ├── Models/
│   │   └── Product.cs          <- validated properties
│   └── Forms/
│       ├── OwnerPickerForm.cs  <- start screen: choose the shop owner
│       └── ShopOwnerForm.cs    <- the CRUD screen
├── docs/screenshots/           <- screenshots used in this README
├── ShopEase.sln
└── README.md
```

## Database schema (3NF)

```
Users (UserId PK, FullName, Username UQ, PasswordHash, Email UQ, Phone, Role CK, Status CK, CreatedAt)
Shops (ShopId PK, OwnerId FK->Users UQ, ShopName, Location)
Categories (CategoryId PK, CategoryName UQ)
Products (ProductId PK, ShopId FK->Shops, CategoryId FK->Categories, ProductName, Brand,
          Price CK>=0, Stock CK>=0, MinStock, AddedOn)
Orders (OrderId PK, CustomerId FK->Users, OrderDate, TotalAmount)
OrderItems (OrderItemId PK, OrderId FK->Orders, ProductId FK->Products, Quantity CK>0, UnitPrice)
Reviews (ReviewId PK, ProductId FK->Products, CustomerId FK->Users, Rating CK 1-5, Comment, ReviewDate)
```

The complete script is in [`database/schema.sql`](database/schema.sql).

## How to run

1. Install **Visual Studio 2022** with the workloads *.NET desktop development* and *Data storage and processing* (this installs SQL Server LocalDB).
2. Clone this repository.
3. Open **SQL Server Object Explorer** > `(localdb)\MSSQLLocalDB` > right-click *Databases* > *New Query*, paste `database/schema.sql`, press **Execute**. Seven tables appear in `ShopEaseDB`.
4. Open `ShopEase.sln`. If your server name is different, change the `connectionString` in `ShopEase/App.config`.
5. Press **F5**.

Sample owners (password of every sample user is `1234`; this version lets you pick the owner on the start screen):

| Shop | Owner | Status |
|------|-------|--------|
| TechZone | Karim Uddin | Active |
| BookHouse | Nasrin Akter | Active |

## Screenshots

| Start screen | Product grid (low stock in red) |
|---|---|
| ![start](docs/screenshots/01-start.png) | ![grid](docs/screenshots/02-grid.png) |

| Click a row, then Update | Add product |
|---|---|
| ![update](docs/screenshots/03-update.png) | ![add](docs/screenshots/04-add.png) |

| Validation (price 0) | Delete confirmation |
|---|---|
| ![validation](docs/screenshots/05-validation.png) | ![delete](docs/screenshots/06-delete.png) |

| Delete refused (error 547) | Search "usb" |
|---|---|
| ![fk](docs/screenshots/07-fk-error.png) | ![search](docs/screenshots/08-search.png) |

| Data isolation: BookHouse owner |
|---|
| ![isolation](docs/screenshots/09-isolation.png) |

## Demo video

`https://youtu.be/zKpD181Cqp0?si=L0lFT4GFqckCx8Ci` - screen recording with voice.
