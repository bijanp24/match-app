# MatchApp

A modern full-stack application built with **Angular** frontend and **.NET Core + Entity Framework** backend.

## 🏗️ Architecture

This project follows **Clean Architecture** principles with clear separation of concerns:

### Backend (.NET 8)
- **MatchApp.API** - Web API controllers and endpoints
- **MatchApp.Application** - Business logic, services, and DTOs
- **MatchApp.Core** - Domain entities and interfaces
- **MatchApp.Infrastructure** - Data access, EF Core, repositories

### Frontend (Angular 18)
- Component-based architecture
- Services for API integration
- Reactive programming with RxJS
- TypeScript models matching backend DTOs

## 📋 Features

- **User Management** - CRUD operations for users
- **Match System** - Create and manage matches between users
- **Clean Architecture** - Maintainable and scalable codebase
- **RESTful API** - Well-structured API endpoints
- **Entity Framework Core** - Modern ORM with SQLite database
- **Swagger/OpenAPI** - Interactive API documentation
- **Responsive UI** - Modern, mobile-friendly interface

## 🚀 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) (v18 or higher)
- [Angular CLI](https://angular.io/cli) (`npm install -g @angular/cli`)

### Backend Setup

1. Navigate to the backend directory:
   ```bash
   cd backend
   ```

2. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

3. Run the API:
   ```bash
   cd MatchApp.API
   dotnet run
   ```

The API will start on `http://localhost:5000` (HTTP) and `https://localhost:5001` (HTTPS).

Access Swagger UI at: `http://localhost:5000/swagger`

### Frontend Setup

1. Navigate to the frontend directory:
   ```bash
   cd frontend
   ```

2. Install npm packages:
   ```bash
   npm install
   ```

3. Start the development server:
   ```bash
   ng serve
   ```

The Angular app will be available at `http://localhost:4200`

## 📁 Project Structure

```
match-app/
├── backend/
│   ├── MatchApp.API/           # Web API project
│   │   ├── Controllers/        # API controllers
│   │   ├── Program.cs          # App configuration
│   │   └── appsettings.json    # Configuration settings
│   ├── MatchApp.Application/   # Business logic layer
│   │   ├── DTOs/               # Data transfer objects
│   │   ├── Services/           # Service implementations
│   │   └── Interfaces/         # Service contracts
│   ├── MatchApp.Core/          # Domain layer
│   │   ├── Entities/           # Domain models
│   │   └── Interfaces/         # Repository contracts
│   ├── MatchApp.Infrastructure/ # Data access layer
│   │   ├── Data/               # DbContext
│   │   └── Repositories/       # Repository implementations
│   └── MatchApp.sln            # Solution file
└── frontend/
    ├── src/
    │   ├── app/
    │   │   ├── components/     # Angular components
    │   │   ├── models/         # TypeScript interfaces
    │   │   ├── services/       # API services
    │   │   ├── app.ts          # Root component
    │   │   └── app-module.ts   # App module
    │   └── environments/       # Environment configs
    ├── angular.json
    └── package.json
```

## 🔧 API Endpoints

### Users
- `GET /api/users` - Get all users
- `GET /api/users/{id}` - Get user by ID
- `POST /api/users` - Create new user
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user

### Matches
- `GET /api/matches` - Get all matches
- `GET /api/matches/{id}` - Get match by ID
- `GET /api/matches/user/{userId}` - Get matches for a user
- `POST /api/matches` - Create new match
- `PUT /api/matches/{id}` - Update match
- `DELETE /api/matches/{id}` - Delete match

## 🛠️ Technologies Used

### Backend
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8
- SQLite (development database)
- Swagger/OpenAPI

### Frontend
- Angular 18
- TypeScript
- RxJS
- SCSS
- HttpClient

## 🗄️ Database

The application uses **SQLite** for development, with Entity Framework Core handling migrations and data access.

Database file: `backend/MatchApp.API/matchapp.db` (auto-created on first run)

### Database Schema

**Users**
- Id (GUID)
- FirstName, LastName
- Email (unique)
- ProfilePictureUrl
- Bio
- DateOfBirth
- Location
- CreatedAt, UpdatedAt

**Matches**
- Id (GUID)
- Title
- Description
- Status (Pending, Active, Accepted, Rejected, Expired)
- MatchedAt
- CompatibilityScore
- CreatedAt, UpdatedAt

**MatchParticipants**
- Id (GUID)
- UserId (FK to Users)
- MatchId (FK to Matches)
- Status (Pending, Accepted, Rejected)
- RespondedAt

## 🎨 UI Components

- **Home** - Landing page with navigation
- **Users List** - Browse all users with cards layout
- **User Detail** - View individual user details
- **Matches List** - View all matches
- **Match Detail** - View match details with participants

## 🔐 CORS Configuration

CORS is configured to allow requests from:
- `http://localhost:4200`
- `http://localhost:4201`

Modify `Program.cs` in the API project to add additional origins.

## 📝 Development Notes

### Adding New Features

1. **Backend**: Add entities to `Core`, implement services in `Application`, create controllers in `API`
2. **Frontend**: Create models, services, and components following the existing structure

### Environment Configuration

Update API URL in:
- `frontend/src/environments/environment.ts` (development)
- `frontend/src/environments/environment.prod.ts` (production)

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🙏 Acknowledgments

Built with modern web technologies and clean architecture principles.
