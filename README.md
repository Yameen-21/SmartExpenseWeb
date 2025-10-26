# 💰 SmartExpenseWeb

A professional **ASP.NET Core MVC** application that helps users manage their personal finances with ease.  
It provides a clean interface to **track income, expenses, and spending categories**, offering both simplicity and practical financial insights.

---

## 🚀 Features

### 👤 User Management
- Secure user registration and login
- Session-based authentication
- Individual expense tracking per user

### 💵 Expense Tracking
- Add, edit, and delete transactions  
- Categorize expenses and incomes  
- View total income, total expense, and balance summary  

### 🗂️ Category Management
- Create custom categories for organized budgeting  
- Each user has private categories  
- Simple and clean forms for adding or editing categories  

### 📊 Dashboard Overview
- Displays total expenses, incomes, and remaining balance  
- Quick visual summary for financial awareness  
- Clean Bootstrap 5 responsive layout  

---

## 🧱 Tech Stack

| Layer | Technology |
|-------|-------------|
| **Frontend** | Razor Views, HTML5, CSS3, Bootstrap 5 |
| **Backend** | ASP.NET Core MVC (.NET 8) |
| **Database** | Microsoft SQL Server (Entity Framework Core) |
| **Authentication** | Cookie-based authentication |
| **ORM** | Entity Framework Core Code-First |

---

## ⚙️ Setup Instructions

### 1️⃣ Clone the Repository
```bash
git clone https://github.com/Yameen-21/SmartExpenseWeb.git
cd SmartExpenseWeb
```

### 2️⃣ Open in Visual Studio 2022
- Open the `.sln` file.
- Restore NuGet packages automatically.

### 3️⃣ Update Connection String
Edit **`appsettings.json`** with your SQL Server details:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=SmartExpenseDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 4️⃣ Run Database Migrations
In **Package Manager Console**, execute:
```bash
Add-Migration InitialCreate
Update-Database
```

### 5️⃣ Run the App
Press **Ctrl + F5** to start.  
The app will open in your browser — ready to create categories, add expenses, and view reports.

---

## 🧠 About the Project

SmartExpenseWeb was created to demonstrate:
- Practical MVC architecture in .NET  
- User-specific data management  
- CRUD operations with Entity Framework Core  
- Secure authentication and session handling  
- Clean UI design with Bootstrap 5  

It’s a complete example of how to combine **clarity, functionality, and user experience** in a real-world ASP.NET Core project.

---

## 👨‍💻 Author

**Muhammad Yameen**  
.NET Developer | ASP.NET Core • MVC • EF Core • SQL Server  
📧 [m.yameen.zada@gmail.com](mailto:m.yameen.zada@gmail.com)  
🌐 [GitHub Profile](https://github.com/Yameen-21)

---

> “Track wisely. Spend smartly. Build financial discipline.”  
— *SmartExpenseWeb*
