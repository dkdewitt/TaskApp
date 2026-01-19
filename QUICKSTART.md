# Quick Start Guide 🚀

## 1️⃣ Start Backend (30 seconds)

```bash
cd TaskManagementAPI
dotnet run
```

✅ Backend running at: http://localhost:5000  
📖 Swagger UI: http://localhost:5000/swagger

## 2️⃣ Start Frontend (1 minute)

Open a **new terminal**:

```bash
cd task-management-frontend
npm install
npm run dev
```

✅ Frontend running at: http://localhost:5173

## 3️⃣ Test the Application

1. Open browser: http://localhost:5173
2. You'll see 3 pre-loaded tasks
3. Click "**+ New Task**" to create a task
4. Check/uncheck tasks to mark complete
5. Click "**Delete**" to remove tasks
6. Use search bar to filter tasks
7. View statistics panel at the top

## 🎯 Sample Data

The database is pre-seeded with:
- **2 Users**: John Doe, Jane Smith
- **3 Categories**: Work, Personal, Shopping  
- **3 Tasks**: Complete project, Buy groceries, Gym workout

## 📌 API Testing

Visit Swagger UI: http://localhost:5000/swagger

Try these endpoints:
- `GET /api/tasks` - See all tasks
- `GET /api/tasks/statistics` - View metrics
- `POST /api/tasks` - Create a task

Sample JSON:
```json
{
  "title": "Test Task",
  "description": "Testing the API",
  "userId": 1,
  "priority": 1
}
```

## 🛑 Stop Everything

Press `Ctrl+C` in each terminal window.

---

**That's it!** The application is running locally with sample data.
