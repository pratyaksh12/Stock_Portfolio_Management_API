# Stock Market Portfolio & Commentary API

A RESTful API application for stock portfolio management and commentary built with **C#**, **ASP.NET Core 9.0**, **Entity Framework Core**, and **PostgreSQL**.

## 🚀 Features

- **Stock Management**: CRUD operations for stock data with advanced filtering, sorting, and pagination
- **Comment System**: Add and manage comments on stocks
- **User Authentication**: JWT token-based authentication with ASP.NET Core Identity
- **Role-Based Authorization**: Admin and User roles with role-based access control
- **Portfolio Management**: Users can create and manage their personal stock portfolios
- **Repository Pattern**: Clean architecture with dependency injection
- **API Documentation**: Swagger/OpenAPI integration for easy testing and documentation

## 🛠️ Tech Stack

- **Framework**: ASP.NET Core 9.0
- **Database**: PostgreSQL
- **ORM**: Entity Framework Core 9.0
- **Authentication**: ASP.NET Core Identity + JWT Bearer Tokens
- **Serialization**: Newtonsoft.Json
- **API Documentation**: Swagger/Swashbuckle

## 📋 Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [PostgreSQL](https://www.postgresql.org/download/)
- A code editor (Visual Studio, VS Code, or Rider)

## 🔧 Setup Instructions

### 1. Clone the Repository

```bash
git clone <your-repo-url>
cd project
```

### 2. Configure Database Connection

Update the connection string in `api/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=your_db_name;Username=your_username;Password=your_password"
  }
}
```

### 3. Configure JWT Settings

Add JWT configuration to `api/appsettings.json`:

```json
{
  "JWT": {
    "Issuer": "http://localhost:5000",
    "Audience": "http://localhost:5000",
    "SigningKey": "your-super-secret-key-at-least-32-characters-long"
  }
}
```

### 4. Install Dependencies

```bash
cd api
dotnet restore
```

### 5. Apply Database Migrations

```bash
dotnet ef database update
```

This will create all necessary tables including:
- Stock and Comment tables
- ASP.NET Identity tables (Users, Roles, Claims, etc.)
- Seed data (Admin and User roles)

### 6. Run the Application

```bash
dotnet run
```

The API will be available at `http://localhost:5000` (or the port specified in `launchSettings.json`)

## 📚 API Endpoints

### Authentication

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/account/register` | Register a new user | No |
| POST | `/api/account/login` | Login and get JWT token | No |

### Stock Management

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/stock` | Get all stocks (with filtering/sorting) | No |
| GET | `/api/stock/{id}` | Get stock by ID | No |
| POST | `/api/stock` | Create new stock | Yes |
| PUT | `/api/stock/{id}` | Update stock | Yes |
| DELETE | `/api/stock/{id}` | Delete stock | Yes |

### Comments

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/comment` | Get all comments | No |
| GET | `/api/comment/{id}` | Get comment by ID | No |
| POST | `/api/comment/{stockId}` | Create comment for stock | Yes |
| PUT | `/api/comment/{id}` | Update comment | Yes |
| DELETE | `/api/comment/{id}` | Delete comment | Yes |

### Portfolio

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/portfolio` | Get user's portfolio | Yes |
| POST | `/api/portfolio` | Add stock to portfolio | Yes |
| DELETE | `/api/portfolio` | Remove stock from portfolio | Yes |

## 🔐 Authentication

This API uses JWT Bearer token authentication. To access protected endpoints:

1. **Register** a new user via `/api/account/register`
2. **Login** via `/api/account/login` to receive a JWT token
3. Include the token in the `Authorization` header for protected endpoints:

```
Authorization: Bearer <your-jwt-token>
```

### Default Roles

- **User**: Default role for new registrations
- **Admin**: Administrative privileges (manually assign)

## 📝 Query Parameters (Stock Endpoint)

The `/api/stock` endpoint supports advanced querying:

- `Symbol`: Filter by stock symbol
- `CompanyName`: Filter by company name
- `SortBy`: Sort by field (e.g., "Symbol", "CompanyName")
- `IsDescending`: Sort order (true/false)
- `PageNumber`: Page number for pagination
- `PageSize`: Items per page

Example: `/api/stock?Symbol=AAPL&SortBy=CompanyName&IsDescending=false&PageNumber=1&PageSize=20`

## 🗂️ Project Structure

```
project/
├── api/
│   ├── Controllers/       # API controllers
│   ├── Models/           # Entity models
│   ├── Dtos/             # Data Transfer Objects
│   ├── Interfaces/       # Repository interfaces
│   ├── Repository/       # Repository implementations
│   ├── Services/         # Business logic services
│   ├── Extensions/       # Extension methods
│   ├── Helpers/          # Helper classes
│   ├── Data/             # DbContext and migrations
│   └── Program.cs        # Application entry point
└── README.md
```

## 🧪 Testing

Unit tests will be implemented using **xUnit** (coming soon).

## 🚧 Future Enhancements

- [ ] xUnit test suite with comprehensive coverage
- [ ] Real-time stock price updates
- [ ] Advanced analytics and reporting
- [ ] Email notifications
- [ ] Rate limiting
- [ ] Caching with Redis

## 📄 License

This project is licensed under the MIT License.

## 👤 Author

**Pratyash Basel**

---

Built with ❤️ using ASP.NET Core

