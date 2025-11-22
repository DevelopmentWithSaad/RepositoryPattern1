# RepositoryPattern1

A clean and simple implementation of the **Repository Pattern in .NET 8
Web API**, demonstrating separation of concerns, maintainability, and
scalable architecture.

------------------------------------------------------------------------

## 🚀 Project Overview

**RepositoryPattern1** is a .NET 8 Web API project that uses the
Repository Pattern along with Services to manage data access and
business logic.\
This project contains two main entities:

-   **Product**
-   **Category**

The project features: - Clean folder structure - Generic Repository
Pattern - Service layer for business logic - Entity Framework Core with
Code‑First Migrations - Fully working CRUD operations

------------------------------------------------------------------------

## 📂 Folder Structure

    RepositoryPattern1/
    │
    ├── Controllers/
    │   ├── ProductController.cs
    │   └── CategoryController.cs
    │
    ├── Data/
    │   └── AppDbContext.cs
    │
    ├── Migrations/
    │   └── (EF Core generated files)
    │
    ├── Models/
    │   ├── Product.cs
    │   └── Category.cs
    │
    ├── Repositories/
    │   ├── IRepository.cs
    │   ├── GenericRepository.cs
    │
    ├── Services/
    │   ├── ProductService.cs
    │   └── CategoryService.cs
    │
    └── Program.cs

------------------------------------------------------------------------

## 🧱 Technologies Used

-   **.NET 8 Web API**
-   **Entity Framework Core**
-   **Repository Pattern**
-   **SQL Server**
-   **Dependency Injection**
-   **LINQ**

------------------------------------------------------------------------

## 🗄️ Database Models

### **Category**

-   Id (int)
-   Name (string)

### **Product**

-   Id (int)
-   Name (string)
-   Price (decimal)
-   CategoryId (int)
-   Category (navigation)

------------------------------------------------------------------------

## 🔧 Setup Instructions

### 1️⃣ Restore Dependencies

    dotnet restore

### 2️⃣ Update Database

    dotnet ef database update

### 3️⃣ Run the API

    dotnet run

API will start at:

    http://localhost:5257

------------------------------------------------------------------------

## 📌 Features

✔ Generic Repository\
✔ Dependency Injection\
✔ Separate Service Layer\
✔ Clean Architecture\
✔ CRUD for Product & Category

------------------------------------------------------------------------

## 📬 API Endpoints

### **Category**

    GET    /api/Category/GetAllCategories
    GET    /api/Category/GetCategoryById/{id}
    POST   /api/Category/SaveCategory
    PUT    /api/Category/UpdateCategory
    DELETE /api/Category/DeleteCategory/{id}

### **Product**

    GET    /api/Product/GetAllProducts
    GET    /api/Product/GetProductById/{id}
    POST   /api/Product/SaveProduct
    PUT    /api/Product/UpdateProduct
    DELETE /api/Product/DeleteProduct/{id}

------------------------------------------------------------------------

## 🏁 Conclusion

This project is a perfect starting point for learning:

-   Repository Pattern
-   API Architecture
-   EF Core Code‑First
-   Clean Coding Practices


------------------------------------------------------------------------

## 📄 License

This project is free to use for learning and development.
