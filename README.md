# Task Management System 📋

A full-stack task management application built with **.NET Core 8** and **React + TypeScript**, demonstrating clean architecture, RESTful API design, and modern frontend development practices.

## 🏗️ Architecture Overview

### Backend (.NET Core 8)
- **Clean Architecture**: Separation of concerns with Models, DTOs, Services, and Controllers
- **Entity Framework Core In-Memory Database**: For rapid development and testing
- **FluentValidation**: Input validation with clear, reusable rules
- **Swagger/OpenAPI**: Auto-generated API documentation
- **CORS**: Configured for frontend communication
- **Logging**: ILogger integration for debugging and monitoring

### Frontend (React 18 + TypeScript)
- **TypeScript**: Full type safety across the application
- **Custom Hooks**: Reusable state management with `useTasks`, `useCategories`, `useTaskStatistics`
- **Axios**: HTTP client for API communication
- **Responsive Design**: Modern CSS with flexbox and grid layouts
- **Component-Based**: Modular, maintainable UI architecture

## 🚀 Quick Start

### Prerequisites
- .NET 8.0 SDK ([Download](https://dotnet.microsoft.com/download))
- Node.js 18+ ([Download](https://nodejs.org/))
- npm or yarn

### Backend Setup (Port 5000)

```bash
cd TaskManagementAPI
dotnet restore
dotnet run
```

The API will start at `http://localhost:5000` with Swagger UI at `http://localhost:5000/swagger`

### Frontend Setup (Port 5173)

```bash
cd task-management-frontend
npm install
npm run dev
```

The frontend will start at `http://localhost:5173`

## 📚 API Documentation

### Endpoints

#### Tasks
- `GET /api/tasks` - Get all tasks with filtering, sorting, pagination
  - Query params: `status`, `priority`, `categoryId`, `searchTerm`, `sortBy`, `isAscending`, `page`, `pageSize`
- `GET /api/tasks/{id}` - Get task by ID
- `POST /api/tasks` - Create new task
- `PUT /api/tasks/{id}` - Update existing task
- `DELETE /api/tasks/{id}` - Delete task
- `GET /api/tasks/statistics` - Get task statistics (total, by status, overdue count)

#### Categories
- `GET /api/categories` - Get all categories for a user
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
  "dueDate": "2024-01-15T00:00:00Z"
}
```

**Filter Tasks:**
```
GET /api/tasks?status=1&priority=2&sortBy=duedate&page=1&pageSize=10
```

## 🗂️ Project Structure

```
TaskManagementAPI/
├── Models/               # Domain entities (User, Category, Task)
├── DTOs/                 # Request/Response models
├── Data/                 # DbContext and database configuration
├── Services/             # Business logic layer
├── Controllers/          # API endpoints
├── Validators/           # FluentValidation rules
└── Program.cs            # Application entry point

task-management-frontend/
├── src/
│   ├── types/            # TypeScript interfaces
│   ├── services/         # API client (axios)
│   ├── hooks/            # Custom React hooks
│   ├── App.tsx           # Main component
│   └── App.css           # Styles
├── package.json
└── vite.config.ts
```

## 💡 Key Features

### Backend
- ✅ **RESTful API Design**: Standard HTTP verbs and status codes
- ✅ **In-Memory Database**: Pre-seeded with sample data
- ✅ **Advanced Filtering**: Status, priority, category, date range, search
- ✅ **Pagination**: Efficient data loading with page/pageSize
- ✅ **Sorting**: By title, dueDate, priority, status, createdAt
- ✅ **Input Validation**: Comprehensive validation with clear error messages
- ✅ **Error Handling**: Try-catch blocks with meaningful responses
- ✅ **Statistics**: Dashboard metrics (total, by status, overdue)

### Frontend
- ✅ **Task CRUD**: Create, read, update, delete operations
- ✅ **Search & Filter**: Real-time task filtering
- ✅ **Statistics Dashboard**: Visual metrics panel
- ✅ **Responsive UI**: Works on desktop and mobile
- ✅ **Loading States**: User feedback during API calls
- ✅ **Error Handling**: Graceful error display
- ✅ **Type Safety**: Full TypeScript coverage

## 🔒 Security Considerations

**Current Implementation (Development):**
- CORS enabled for localhost development
- No authentication/authorization (MVP scope)
- In-memory database (data lost on restart)

**Production Recommendations:**
- Add JWT/OAuth authentication
- Implement authorization (user can only see their tasks)
- Use persistent database (SQL Server, PostgreSQL)
- HTTPS only
- Rate limiting
- Input sanitization against XSS/SQL injection
- Logging and monitoring (Application Insights, Serilog)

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

**Unit Tests:**
- Service layer tests (business logic)
- Validation tests (FluentValidation)
- DTO mapping tests

**Integration Tests:**
- Controller tests with in-memory database
- End-to-end API tests

**Frontend Tests:**
- Component tests (React Testing Library)
- Hook tests
- API service mocks

## 🤔 Design Decisions & Trade-offs

### In-Memory Database
**Why:** Rapid development, no external dependencies, easy testing  
**Trade-off:** Data lost on restart, not suitable for production  
**Alternative:** SQL Server/PostgreSQL with EF Core migrations

### Single-Page Application
**Why:** Better UX, faster interactions, modern standard  
**Trade-off:** SEO challenges, initial load time  
**Alternative:** Server-side rendering (Next.js)

### No Authentication
**Why:** Focus on core functionality for MVP  
**Trade-off:** Not production-ready  
**Must Add:** JWT/OAuth before production deployment

### React Hooks over Redux
**Why:** Simpler state management for small app  
**Trade-off:** May need Redux as app grows  
**When to Switch:** 10+ components sharing state

## 🛠️ Development Commands

### Backend
```bash
dotnet build              # Build project
dotnet run                # Run application
dotnet watch run          # Run with hot reload
dotnet test               # Run tests
```

### Frontend
```bash
npm install               # Install dependencies
npm run dev               # Development server
npm run build             # Production build
npm run preview           # Preview production build
npm run lint              # Run ESLint
```

## 🐛 Troubleshooting

**Backend won't start:**
- Verify .NET 8 SDK installed: `dotnet --version`
- Check port 5000 not in use: `netstat -ano | findstr :5000`

**Frontend won't connect:**
- Verify backend running at http://localhost:5000
- Check CORS configuration in `Program.cs`
- Check API baseURL in `src/services/api.ts`

**TypeScript errors:**
- Run `npm install` to ensure dependencies installed
- Check `tsconfig.json` configuration

## 📝 Assumptions

1. **Single User**: Each user works independently (no shared tasks)
2. **Simple Categories**: One category per task (no multi-select)
3. **Local Development**: Both backend and frontend run locally
4. **Modern Browsers**: Targets Chrome, Firefox, Safari, Edge (latest 2 versions)
5. **English Only**: No internationalization (i18n) in MVP
6. **Desktop-First**: Optimized for desktop, responsive for mobile

## 📄 License

This project is provided as-is for evaluation purposes.

## 👨‍💻 Author

Built as a take-home technical assessment demonstrating full-stack development capabilities.

---

**Tech Stack:** .NET Core 8 | Entity Framework Core | React 18 | TypeScript | Vite | FluentValidation | Swagger | Axios
