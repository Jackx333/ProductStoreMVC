# Product Store MVC

A full-stack ASP.NET Core MVC ecommerce-style project built with Entity Framework Core, SQL Server, Identity Authentication, and Role-Based Authorization.

## Features

* User Authentication (Register / Login / Logout)
* Role-Based Authorization (Admin & User)
* Product CRUD Operations
* Product Search
* Shopping Cart System
* Admin Dashboard Features
* Entity Framework Core Migrations
* SQL Server Database Integration
* Dockerized SQL Server
* Responsive Bootstrap UI

---

## Technologies Used

* ASP.NET Core MVC
* Entity Framework Core
* SQL Server
* ASP.NET Identity
* Bootstrap 5
* Docker
* DBeaver
* C#

---

## User Roles

### Admin

Can:

* Create products
* Edit products
* Delete products
* Manage store products

### User

Can:

* View products
* Search products
* Add products to cart
* Remove products from cart

---

## Screenshots

### Products Page

![Products Page](screenshots/products-page.png)

---

### Login Page

![Login Page](screenshots/login-page.png)

---

### Admin Dashboard

![Admin Dashboard](screenshots/admin-dashboard.png)

---

### Shopping Cart

![Cart Page](screenshots/cart-page.png)

---

## Database

This project uses:

* SQL Server running in Docker
* Entity Framework Core Code First Migrations

---

## How To Run

### 1. Clone Repository

```bash
git clone YOUR_REPOSITORY_LINK
```

---

### 2. Navigate To Project

```bash
cd ProductStoreMVC
```

---

### 3. Run SQL Server Docker Container

```bash
docker run -e 'ACCEPT_EULA=Y' -e 'MSSQL_SA_PASSWORD=YourStrong123!' -p 1434:1433 --name sqlserver-mvc -d mcr.microsoft.com/mssql/server:2022-latest
```

---

### 4. Update Database

```bash
dotnet ef database update
```

---

### 5. Run Application

```bash
dotnet watch run
```

---

## Admin Account

```text
Email: admin@store.com
Password: Admin123!
```

---

## Future Improvements

* Product Categories
* Image Uploads
* Checkout System
* Order History
* Payment Integration
* REST API Version
* JWT Authentication

---

## Author

Adham Tamer
