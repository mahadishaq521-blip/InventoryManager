# 📦 Product Inventory Manager
### Full-Stack Web App — ASP.NET Core + SQL Server + HTML/CSS/JS

---

## 📁 Project Structure

```
InventoryManager/
│
├── InventoryManager.code-workspace  ← OPEN THIS in VS Code
│
├── Backend/                         ← ASP.NET Core API (C#)
│   ├── Controllers/
│   │   └── ProductsController.cs   ← All 4 CRUD endpoints
│   ├── Models/
│   │   └── Product.cs              ← Database table definition
│   ├── Data/
│   │   └── AppDbContext.cs         ← EF Core database bridge
│   ├── Migrations/                 ← Auto database setup
│   ├── Program.cs                  ← App startup
│   ├── appsettings.json            ← Connection string (edit this!)
│   └── InventoryManager.csproj    ← Project file
│
└── Frontend/                       ← HTML/CSS/JavaScript
    ├── index.html                  ← Page 1: View all products
    └── form.html                   ← Page 2: Add / Edit product
```

---

## ✅ Requirements Met

| Requirement          | How it's done                               |
|----------------------|---------------------------------------------|
| **GET** all records  | `GET /api/products` → shows table           |
| **POST** new record  | `POST /api/products` → Add Product form     |
| **PUT** update       | `PUT /api/products/{id}` → Edit form        |
| **DELETE** record    | `DELETE /api/products/{id}` → Delete button |
| Form validation      | JS validation before any API call           |
| Real database        | SQL Server via Entity Framework Core        |
| REST API             | ASP.NET Core Web API                        |
| 2 pages minimum      | index.html + form.html                      |

---

## 🛠 What You Need to Install First

Install these **once** on your PC before anything else:

| Tool | Link | Why |
|------|------|-----|
| .NET 8 SDK | https://dotnet.microsoft.com/download | Runs the backend |
| SQL Server | https://www.microsoft.com/en-us/sql-server/sql-server-downloads | The database |
| VS Code | https://code.visualstudio.com | Code editor |

**VS Code Extensions to install** (VS Code will suggest them automatically):
- `C# Dev Kit` by Microsoft — for C# support
- `Live Server` by Ritwick Dey — to run the frontend

---

## 🚀 How to Run — Step by Step

### STEP 1 — Open the Project in VS Code

Double-click the file:
```
InventoryManager.code-workspace
```
This opens both the Backend and Frontend folders together in one VS Code window.

---

### STEP 2 — Set Your Database Connection String

Open `Backend/appsettings.json` and check line 3:

```json
"DefaultConnection": "Server=localhost;Database=InventoryManagerDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

**Most people can leave this as-is.**

If you use SQL Server Express, change it to:
```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=InventoryManagerDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

---

### STEP 3 — Start the Backend API

Open the **Terminal** in VS Code: `View → Terminal`  (or press Ctrl + ` )

Type these commands one by one:

```bash
cd Backend
dotnet run
```

You should see:
```
Now listening on: http://localhost:5000
```

**Leave this terminal open** — the backend must keep running.

> 💡 To test the API directly in your browser, open:  
> http://localhost:5000/swagger

---

### STEP 4 — Open the Frontend

In VS Code's file explorer, right-click `Frontend/index.html`  
→ Click **"Open with Live Server"**

The app opens at **http://localhost:5500**

> If you don't see "Open with Live Server", install the **Live Server** extension first.

---

### STEP 5 — Use the App

| Action | How |
|--------|-----|
| View products | Open `index.html` — table loads from database |
| Add product | Click "Add New Product" → fill form → submit |
| Edit product | Click ✏️ Edit on any row → change fields → save |
| Delete product | Click 🗑️ Delete → confirm → gone from DB |
| Search | Type in the search box — filters instantly |

---

## 📸 Screenshots

### Page 1 — Product List (index.html)
![Products Page](docs/screenshot-index.png)

### Page 2 — Add / Edit Form (form.html)
![Form Page](docs/screenshot-form.png)

---

## 🌐 API Endpoints

| Method | URL | What it does |
|--------|-----|-------------|
| GET | `/api/products` | Get all products |
| GET | `/api/products/5` | Get product with ID 5 |
| POST | `/api/products` | Add new product |
| PUT | `/api/products/5` | Update product with ID 5 |
| DELETE | `/api/products/5` | Delete product with ID 5 |

You can test all of these at: **http://localhost:5000/swagger**

---

## ❓ Troubleshooting

**Problem: "Cannot connect to API" error on the page**  
→ The backend is not running. Open terminal, go to the Backend folder, run `dotnet run`.

**Problem: `dotnet` command not found**  
→ Install .NET 8 SDK from https://dotnet.microsoft.com/download and restart VS Code.

**Problem: Database connection error**  
→ Make sure SQL Server is running on your PC. Check if the connection string in `appsettings.json` matches your setup.

**Problem: "Go Live" / "Open with Live Server" not showing**  
→ Install the **Live Server** extension in VS Code, then reload VS Code.

**Problem: Page loads but shows old data**  
→ Hard-refresh the browser: `Ctrl + Shift + R`

---

## 📝 Tech Stack

- **Frontend:** HTML5, CSS3, Vanilla JavaScript (no frameworks)
- **Backend:** ASP.NET Core 8 Web API (C#)
- **Database:** SQL Server with Entity Framework Core 8
- **API Docs:** Swagger (OpenAPI)
