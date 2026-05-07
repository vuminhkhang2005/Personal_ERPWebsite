# Personal ERP Website

A modern, high-performance Enterprise Resource Planning (ERP) web application built with **ASP.NET Core 8**, **Dapper**, and **SQL Server**. Featuring a sleek, responsive UI powered by **Tabulator**, **Bootstrap 5**, and modern design principles.

## 🚀 Key Features

- **Dashboard**: A premium, glassmorphism-inspired landing page with quick access to core modules.
- **Customer Management**:
    - Full CRUD operations with inline editing.
    - Remote pagination and real-time global search using **Tabulator**.
    - Responsive design with modern action buttons.
- **Sales Order Management**:
    - Interactive order list with sticky action columns.
    - **Modal-based Details**: Manage order line items without page navigation.
    - Real-time total amount calculation and synchronization.
    - Advanced product selection with dropdown lists.
- **Architecture**:
    - **Dapper**: High-performance data access layer using Stored Procedures.
    - **Repository Pattern**: Clean separation of concerns between data and business logic.
    - **Modern UI**: Custom CSS with gradients, rounded corners, and micro-animations.

## 🛠️ Technology Stack

- **Backend**: ASP.NET Core MVC (C#)
- **Database**: SQL Server
- **ORM**: Dapper
- **Frontend**: 
    - HTML5 / CSS3
    - JavaScript (ES6+)
    - [Tabulator](http://tabulator.info/) (Interactive Tables)
    - [Bootstrap 5](https://getbootstrap.com/) (Layout & Components)
    - [Bootstrap Icons](https://icons.getbootstrap.com/)

## 📂 Project Structure

- `Controllers/`: Handles incoming requests and orchestrates logic.
- `Data/`: Contains Repositories and `DbHelper` for SQL interactions.
- `Models/`: Business entities and DTOs.
- `Views/`: Razor pages for the UI, including custom layouts and partials.
- `wwwroot/`: Static assets (CSS, JS, Images).

## 🔧 Setup Instructions

1.  **Database**:
    - Create a database named `New_ERP` in SQL Server.
    - Execute the provided SQL scripts (Stored Procedures) found in the `Data/` repository logic or contact the administrator for the schema script.
2.  **Configuration**:
    - Update the connection string in `appsettings.json`.
3.  **Run**:
    - Open the solution in Visual Studio or VS Code.
    - Run `dotnet run` or press `F5`.

## 📝 Rules & Guidelines

The development follows strict guidelines:
- UI and Notifications are exclusively in **English**.
- Tabulator is used for all data grids with a fixed **Actions** column.
- Modern aesthetics with Gradients and Rounded corners are prioritized.

---
Developed by [vuminhkhang2005](https://github.com/vuminhkhang2005)
