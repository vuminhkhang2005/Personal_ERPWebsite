# ERP Website - Frontend README

Hệ thống ERP gồm 2 repository:

- `WebERP`: frontend ASP.NET Core MVC/Razor.
- `API_ERP`: backend ASP.NET Core Web API.

Frontend mặc định chạy tại `https://localhost:7215`.
Backend mặc định chạy tại `https://localhost:7284`.

## Chức năng frontend

- Đăng nhập/đăng xuất qua API `Auth`.
- Hiển thị menu theo role.
- Customer Management cho `Admin` và `Employee`.
- Sales Orders:
  - Admin/Employee xem, tạo, sửa trạng thái, sửa chi tiết đơn.
  - Customer chỉ xem lịch sử đơn của chính mình.
- Place Order:
  - Customer đặt hàng qua catalog sản phẩm.
  - Customer không chọn khách hàng khác.
  - Customer không đặt số lượng vượt tồn kho.
  - Đơn Customer được gửi với trạng thái `Pending`.
- Inventory Management cho `Admin` và `Employee`:
  - Products.
  - Stock Movements.
  - Warehouses.

## Công nghệ

- .NET 8
- ASP.NET Core MVC / Razor Views
- Bootstrap 5
- Bootstrap Icons
- Tabulator cho bảng dữ liệu
- Fetch API gọi backend với `credentials: include`

## Cấu trúc chính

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

## Tài khoản demo

| Role | Username | Password |
| --- | --- | --- |
| Admin | `admin` | `admin123` |
| Employee | `employee` | `employee123` |
| Customer | `customer1` | `customer123` |

## Chạy frontend

Trước tiên cần chạy backend `API_ERP` tại `https://localhost:7284`.

```bash
dotnet restore
dotnet build
dotnet run --launch-profile https
```

Mở trình duyệt:

```text
https://localhost:7215
```

## Chạy toàn hệ thống local

1. Chạy backend:

```bash
cd API_ERP
dotnet run --launch-profile https
```

2. Chạy frontend:

```bash
cd WebERP
dotnet run --launch-profile https
```

3. Đăng nhập bằng một tài khoản demo.

## Luồng đặt hàng Customer

Customer vào `Place Order`, chọn sản phẩm từ catalog và submit đơn hàng. UI khóa khách hàng theo user đang đăng nhập, đồng thời chặn tăng số lượng vượt tồn kho. Backend vẫn kiểm tra lại toàn bộ điều kiện để tránh payload thủ công.

## Luồng Inventory

Màn `Inventory` chỉ dành cho `Admin` và `Employee`.

- Tạo/sửa/xóa sản phẩm khi chưa phát sinh chứng từ liên quan.
- Tạo/sửa/xóa kho khi chưa có phát sinh stock movement.
- Tạo phiếu `IN` để nhập kho.
- Tạo phiếu `OUT` để xuất kho, API chặn xuất vượt tồn.
- Phiếu xuất được tạo từ đơn hàng `Completed` bị khóa xóa thủ công để giữ lịch sử kiểm toán.
