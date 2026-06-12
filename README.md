# ERP Website - Frontend README

This ERP system is split across two repositories:

- `WebERP`: ASP.NET Core MVC/Razor frontend.
- `API_ERP`: ASP.NET Core Web API backend.

Default local URLs:

- Frontend: `https://localhost:7215`
- Backend API: `https://localhost:7284`

## Frontend Features

- Login and logout through the backend `Auth` API.
- Role-aware navigation.
- Customer Management for `Admin` and `Employee`.
- Sales Orders:
  - Admin and Employee users can view, create, edit status, and edit order details.
  - Customer users can only view their own order history.
- Place Order:
  - Customer users place orders from the product catalog.
  - Customer users cannot select another customer account.
  - Customer users cannot order quantities above available stock.
  - Customer orders are submitted with `Pending` status.
- Inventory Management for `Admin` and `Employee`:
  - Products.
  - Stock movements.
  - Warehouses.

## Technology Stack

- .NET 8
- ASP.NET Core MVC / Razor Views
- Bootstrap 5
- Bootstrap Icons
- Tabulator for data tables
- Fetch API with `credentials: include`

## Project Structure

```text
Controllers/
  AccountController.cs
  CustomerController.cs
  HomeController.cs
  InventoryController.cs
  OrderController.cs
  SalesOrderController.cs
Views/
  Account/
  Customer/
  Home/
  Inventory/
  Order/
  SalesOrder/
  Shared/
wwwroot/
  css/
  js/
  lib/
```

## Demo Accounts

| Role | Username | Password |
| --- | --- | --- |
| Admin | `admin` | `admin123` |
| Employee | `employee` | `employee123` |
| Customer | `customer1` | `customer123` |

## Run the Frontend

Start the `API_ERP` backend first at `https://localhost:7284`.

```bash
dotnet restore
dotnet build
dotnet run --launch-profile https
```

Open the frontend in a browser:

```text
https://localhost:7215
```

## Run the Full System Locally

1. Start the backend:

```bash
cd API_ERP
dotnet run --launch-profile https
```

2. Start the frontend:

```bash
cd WebERP
dotnet run --launch-profile https
```

3. Log in with one of the demo accounts.

## Customer Order Flow

Customer users open `Place Order`, select products from the catalog, and submit the order. The UI locks the customer account to the currently logged-in user and prevents quantity increases above available stock. The backend still validates all rules again to prevent manual payload bypasses.

## Inventory Flow

The `Inventory` page is only available to `Admin` and `Employee` users.

- Create, edit, and delete products when they do not have related order details or stock movements.
- Create, edit, and delete warehouses when they do not have stock movements.
- Create `IN` movements to receive stock.
- Create `OUT` movements to issue stock; the API rejects stock-out quantities above available stock.
- Stock-out movements generated from `Completed` orders cannot be manually deleted, which preserves the audit trail.
