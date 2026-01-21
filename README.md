# Task Management System 📋

A **production-ready** full-stack task management application built with **.NET Core 8** and **React + TypeScript**, demonstrating clean architecture, RESTful API design, and modern frontend development practices.

## 🏗️ Architecture Overview

### Backend (.NET Core 8)
- **Clean Architecture**: Separation of concerns with Models, DTOs, Services, and Controllers
- **SQLite Database with EF Core Migrations**: Reproducible, persistent database
- **Global Error Handling Middleware**: Consistent error responses across all endpoints
- **FluentValidation**: Input validation with clear, reusable rules
- **Swagger/OpenAPI**: Auto-generated API documentation
- **CORS**: Configured for frontend communication
- **Structured Logging**: ILogger integration for debugging and monitoring
- **xUnit Tests**: Comprehensive unit tests for services

### Frontend (React 18 + TypeScript)
- **React Query (TanStack Query)**: Professional data fetching with caching, invalidation, and error states
- **TypeScript**: Full type safety across the application
- **Modular Components**: Clean separation of concerns
- **Axios**: HTTP client for API communication
- **Responsive Design**: Modern CSS with flexbox and grid layouts

## 🚀 Quick Start

### Prerequisites
- .NET 8.0 SDK ([Download](https://dotnet.microsoft.com/download))
- Node.js 18+ ([Download](https://nodejs.org/))
- npm or yarn

### Backend Setup (Port 5000)

```bash
cd TaskManagementAPI

# Restore dependencies
dotnet restore

# Run migrations to create database
dotnet ef database update

# Run the application
dotnet run
```

The API will start at `http://localhost:5000` with Swagger UI at `http://localhost:5000/swagger`

**Note:** The database file `taskmanagement.db` will be created automatically with seed data.

### Frontend Setup (Port 5173)

```bash
cd task-management-frontend

# Install dependencies
npm install

# Run development server
npm run dev
```

The frontend will start at `http://localhost:5173`

### Running Tests

```bash
cd TaskManagementAPI/Tests
dotnet test
```

## 📚 API Documentation

### Testing the API

**Option 1: Swagger UI**  
Visit `http://localhost:5000/swagger` for interactive API documentation

**Option 2: HTTP File**  
Open `api-tests.http` in VS Code with REST Client extension

### Endpoints

#### Tasks
- `GET /api/tasks` - Get all tasks with filtering, sorting, pagination
  - Query params: `userId`, `status`, `priority`, `categoryId`, `searchTerm`, `sortBy`, `isAscending`, `page`, `pageSize`
- `GET /api/tasks/{id}` - Get task by ID
- `POST /api/tasks` - Create new task
- `PUT /api/tasks/{id}` - Update existing task
- `DELETE /api/tasks/{id}` - Delete task
- `GET /api/tasks/statistics` - Get task statistics (total, by status, overdue count)

#### Categories
- `GET /api/categories?userId={id}` - Get all categories for a user
- `POST /api/categories` - Create new category

#### Users
- `GET /api/users` - Get all users
- `POST /api/users` - Create new user

### Example Requests

**Create Task:**
```json
POST /api/tasks
{
  "title": "Complete project documentation",
  "description": "Write comprehensive README",
  "userId": 1,
  "priority": 2,
  "dueDate": "2026-01-25T00:00:00Z"
}
```

**Filter Tasks:**
```
GET /api/tasks?userId=1&status=1&priority=2&sortBy=duedate&page=1&pageSize=10
```

## 🗂️ Project Structure

```
TaskManagementAPI/
├── Controllers/          # API endpoints (thin controllers)
├── Data/                 # DbContext and migrations
├── DTOs/                 # Request/Response models (no EF entities exposed)
├── Middleware/           # Global error handling
├── Models/               # Domain entities
├── Services/             # Business logic layer
├── Tests/                # xUnit tests
├── Validators/           # FluentValidation rules
└── Program.cs            # Application entry point

task-management-frontend/
├── src/
│   ├── hooks/            # React Query hooks
│   ├── services/         # API client (axios)
│   ├── types/            # TypeScript interfaces
│   ├── App.tsx           # Main component
│   └── App.css           # Styles
├── package.json
└── vite.config.ts
```

## 💡 Key Features

### Backend
- ✅ **DTOs for all requests/responses** - No EF entities exposed directly
- ✅ **Global error handling** - Consistent error responses via middleware
- ✅ **SQLite with migrations** - Reproducible database setup
- ✅ **Input validation** - FluentValidation for all inputs
- ✅ **Thin controllers** - Logic in service layer
- ✅ **RESTful API design** - Standard HTTP verbs and status codes
- ✅ **Advanced filtering** - Status, priority, category, date range, search
- ✅ **Pagination & sorting** - Efficient data loading
- ✅ **Unit tests** - xUnit tests for services
- ✅ **Swagger + .http file** - Multiple ways to test API

### Frontend
- ✅ **React Query** - Professional data management with caching and invalidation
- ✅ **Loading states** - Clear feedback during API calls
- ✅ **Error states** - Graceful error handling and display
- ✅ **Empty states** - Helpful messages when no data
- ✅ **Type safety** - Full TypeScript coverage matching backend DTOs
- ✅ **Modular components** - Separation of logic and presentation
- ✅ **Responsive UI** - Works on desktop and mobile

## 🔒 Security Considerations

**Current Implementation (Development):**
- CORS enabled for localhost development
- No authentication/authorization (noted limitation)
- SQLite database (suitable for demo/development)
- Global error handling without exposing stack traces

**Production Recommendations:**
- Add JWT/OAuth authentication
- Implement authorization (user can only see their tasks)
- Use SQL Server or PostgreSQL for production
- HTTPS only
- Rate limiting
- Input sanitization against XSS/SQL injection
- Comprehensive logging and monitoring (Application Insights, Serilog)
- Database backups and disaster recovery

## 📈 Scalability & Future Enhancements

### Short-term (Next Sprint)
- User authentication (JWT)
- Task assignment (assign to other users)
- Task comments/notes
- File attachments
- Due date notifications
- Recurring tasks
- Task dependencies

### Medium-term
- Real-time updates (SignalR)
- Email notifications
- Task templates
- Custom fields
- Bulk operations
- Export to CSV/PDF
- Mobile app (React Native)

### Long-term
- Microservices architecture
- Event sourcing for audit trail
- Advanced analytics dashboard
- AI-powered task suggestions
- Integration with calendar apps
- Team collaboration features
- Multi-tenancy support

## 🧪 Testing Strategy

**Implemented:**
- ✅ Unit tests for TaskService (6 test cases)
- ✅ In-memory database for test isolation
- ✅ Tests for CRUD operations and statistics

**Future Tests:**
- Controller integration tests
- Validation tests
- Frontend component tests (React Testing Library)
- End-to-end tests (Playwright)

## 🤔 Design Decisions & Trade-offs

### SQLite Database
**Why:** Easy setup, zero configuration, perfect for demo/development  
**Trade-off:** Not as scalable as SQL Server/PostgreSQL  
**Production Alternative:** SQL Server/PostgreSQL with connection pooling

### React Query over Custom Hooks
**Why:** Industry standard, automatic caching, built-in invalidation  
**Benefit:** Less boilerplate, better UX with background refetching  
**Learning Curve:** Worth it for production-quality features

### Global Error Handling Middleware
**Why:** Consistent error responses, single source of truth  
**Benefit:** Cleaner controllers, better error logging  
**Alternative:** Per-controller error handling (more repetitive)

### DTOs vs Direct Entity Exposure
**Why:** API stability, security, versioning flexibility  
**Trade-off:** More mapping code  
**Benefit:** Backend changes don't break frontend contracts

## 🛠️ Development Commands

### Backend
```bash
dotnet build                    # Build project
dotnet run                      # Run application
dotnet watch run                # Run with hot reload
dotnet test                     # Run tests
dotnet ef migrations add Name   # Create new migration
dotnet ef database update       # Apply migrations
```

### Frontend
```bash
npm install               # Install dependencies
npm run dev               # Development server
npm run build             # Production build
npm run preview           # Preview production build
```

## 🐛 Troubleshooting

**Backend won't start:**
- Verify .NET 8 SDK installed: `dotnet --version`
- Check port 5000 not in use: `netstat -ano | findstr :5000`
- Run migrations: `dotnet ef database update`

**Frontend won't connect:**
- Verify backend running at http://localhost:5000
- Check CORS configuration in `Program.cs`
- Check API baseURL in `src/services/api.ts`

**Database issues:**
- Delete `taskmanagement.db` and rerun migrations
- Check `appsettings.json` connection string

## 📝 Assumptions & Constraints

### Technical Assumptions
1. **Single User Context**: Each user works independently (no shared tasks)
2. **Simple Categories**: One category per task (no multi-select)
3. **Local Development**: Both backend and frontend run locally
4. **Modern Browsers**: Targets Chrome, Firefox, Safari, Edge (latest 2 versions)
5. **English Only**: No internationalization (i18n) in MVP
6. **SQLite Suitable**: Development/demo use - production would use SQL Server/PostgreSQL

### Business Assumptions
1. **MVP Scope**: Core CRUD operations prioritized over advanced features
2. **No Authentication**: Acceptable for demo, mandatory for production
3. **Seed Data**: Pre-populated data helps demonstrate features
4. **User Management**: Basic user creation, no profile management

## ✅ Assessment Checklist

**Backend Requirements:**
- ✅ DTOs for requests and responses (no EF entities exposed)
- ✅ Validation for user input (FluentValidation)
- ✅ Global error handling with consistent responses
- ✅ SQLite with EF Core migrations (reproducible)
- ✅ Thin controllers with logic in services
- ✅ Swagger docs AND .http collection for testing

**Frontend Requirements:**
- ✅ React Query for data management (caching, invalidation, error states)
- ✅ Loading, error, and empty states handled
- ✅ Matches backend contract exactly (DTOs mirror TypeScript types)
- ✅ Modular components (logic separated from presentation)

**Testing & Documentation:**
- ✅ Backend tests (xUnit with 6 test cases)
- ✅ README as runbook (setup, run, test instructions)
- ✅ Assumptions, trade-offs, and future improvements documented

## 📄 License

This project is provided as-is for evaluation purposes.

## 👨‍💻 Author

Built as a take-home technical assessment demonstrating production-quality full-stack development.

---

**Tech Stack:** .NET Core 8 | EF Core + SQLite | React 18 | TypeScript | React Query | FluentValidation | Swagger | xUnit
