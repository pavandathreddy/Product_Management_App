# Product Management App

## 📌 Project Overview

The **Product Management App** is a web-based application designed to
manage products efficiently with built-in authentication and role-based
authorization.\
It provides functionalities for adding, updating, deleting, and viewing
products while ensuring secure access through ASP.NET Core Identity.

This project was developed as part of the **Problem Statement - C1**
requirement to build a system that simplifies product management and
ensures secure role-based operations.

------------------------------------------------------------------------

## 🚀 Features

-   🔐 **Authentication & Authorization**
    -   User registration and login system.
    -   Role-based access control (`Admin`, `Manager`).
-   📦 **Product Management**
    -   Add, update, delete, and view products.
    -   Secure access based on roles.
-   🎨 **User Interface**
    -   Simple and responsive design using **Razor Views** and
        **Bootstrap**.
-   🗄 **Database Integration**
    -   SQL Server with **Entity Framework Core** and migrations.
-   🛡 **Security**
    -   Password hashing and identity management with ASP.NET Core
        Identity.

------------------------------------------------------------------------

## 🏗 Technologies Used

-   **Backend:** ASP.NET Core MVC 8.0, C#
-   **Frontend:** Razor Pages, HTML5, CSS3, Bootstrap
-   **Database:** SQL Server, Entity Framework Core
-   **Authentication:** ASP.NET Core Identity
-   **Version Control:** Git & GitHub

------------------------------------------------------------------------

## ⚙️ Installation & Setup

### 1️⃣ Clone the Repository

``` bash
git clone https://github.com/your-username/Product_Management_App.git
cd Product_Management_App
```

### 2️⃣ Configure Database

-   Update the `appsettings.json` file with your SQL Server connection
    string:

``` json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=ProductManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 3️⃣ Apply Migrations

``` bash
dotnet ef database update
```

### 4️⃣ Run the Application

``` bash
dotnet run
```

Navigate to `https://localhost:7040` or `http://localhost:5000` in your
browser.

------------------------------------------------------------------------

## 👤 User Roles

-   **Admin**
    -   Can manage products.
    -   Can create and assign roles.
-   **Manager**
    -   Can manage products but has limited role control.

### Default Users (Seeded via `DbInitializer.cs`)

-   **Admin User**
    -   Email: `admin@example.com`
    -   Password: `Admin@123`
-   **Manager User**
    -   Email: `manager1@example.com`
    -   Password: `Manager@123`

------------------------------------------------------------------------

## 📂 Project Structure

    ProductManagementApp/
    │-- Controllers/
    │   └── AccountController.cs
    │   └── ProductController.cs
    │-- Models/
    │   └── ApplicationUser.cs
    │   └── Product.cs
    │   └── ViewModels/
    │       └── RegisterViewModel.cs
    │-- Data/
    │   └── ApplicationDbContext.cs
    │   └── DbInitializer.cs
    │-- Views/
    │   └── Account/
    │   └── Product/
    │-- wwwroot/
    │-- Program.cs
    │-- appsettings.json

------------------------------------------------------------------------

## 📜 Problem Statement Reference

This project addresses the requirements mentioned in the **Problem
Statement - C1**, focusing on: - Role-based product management. - Secure
user authentication. - CRUD operations for products. - Scalable web
application architecture.

------------------------------------------------------------------------

## 🤝 Contribution

Feel free to fork this repository, open issues, or submit pull requests
to improve the project.

------------------------------------------------------------------------

## 📧 Contact

For any queries or collaboration opportunities:\
**Developer:** Pavan Dath Reddy\
📩 Email: 160120737097pavandathu@gmail.com\
🔗 GitHub: [pavandathreddy](https://github.com/pavandathreddy)
