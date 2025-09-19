# 📝 Task Manager

A full-stack **Task Manager** built with **Blazor WebAssembly (hosted)**, ASP.NET Core Web API, and Entity Framework Core.  
Supports CRUD operations on tasks with flexible repository options (EF Core or file-based storage).

---

## 🚀 Features
- Blazor WebAssembly **Client** for managing tasks  
- ASP.NET Core **Server API** exposing CRUD endpoints  
- Shared **DTOs/Models** between client & server  
- Repository pattern (EF Core + in-memory/file implementations)  
- Unit tests with **xUnit** + **NSubstitute** + **bUnit**  

---

## 📂 Project Structure
TaskManager/
Client/ # Blazor WebAssembly UI
Server/ # ASP.NET Core API + EF Core repositories
Shared/ # Shared models (TaskItem, Status, etc.)
Tests/ # Unit and UI tests
Client.Tests/
Server.Tests/
