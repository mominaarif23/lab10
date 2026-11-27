# Product Management System (PMS) REST API

A clean RESTful Web API built with ASP.NET Core (.NET 8.0), Entity Framework Core, Microsoft SQL Server, and Swagger UI documentation, supporting complete product CRUD lifecycles and multipart photo file uploads.

---

## Requirements

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or higher
- [Microsoft SQL Server LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb) (`(localdb)\MSSQLLocalDB`)

---

## Setup Steps

1. **Clone the repository:**
   ```bash
   git clone https://github.com/mominaarif23/lab10.git
   cd lab10
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Database Setup (Automatic / Manual):**
   - **Automatic:** The database (`Lab10DB`) and `products` table are automatically created and seeded with sample items on first run via `DbInitializer`.
   - **Manual (Optional):** You can also run [`sql_script.sql`](./sql_script.sql) in SQL Server Management Studio or `sqlcmd`.

---

## Run Command

Run the API from the repository root:

```bash
dotnet run --project PMS_API/PMS_API.csproj
```

The application starts at `http://localhost:5000` (or the port specified in console output).

---

## Testing the API

- **Swagger UI:** Open your browser and navigate to:
  ```
  http://localhost:5000/swagger
  ```
  (Navigating to `http://localhost:5000/` automatically redirects to Swagger UI).
- **Postman:** Send HTTP requests to `http://localhost:5000/api/products` using `multipart/form-data` for POST and PUT requests.

---

## API Endpoints

| HTTP Method | Endpoint | Description | Request Format |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/products` | Retrieve all products (ordered descending by ID) | None |
| `GET` | `/api/products/{id}` | Retrieve single product details by ID | None |
| `POST` | `/api/products` | Create a new product with image upload | `multipart/form-data` (`Title`, `Description`, `Price`, `Quantity`, `Status`, `photo`) |
| `PUT` | `/api/products/{id}` | Update existing product details and optional replacement photo | `multipart/form-data` (`Title`, `Description`, `Price`, `Quantity`, `Status`, optional `photo`) |
| `DELETE` | `/api/products/{id}` | Permanently delete product and its uploaded photo from disk | None |
