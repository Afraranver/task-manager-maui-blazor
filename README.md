# Task Manager - .NET MAUI Blazor Hybrid

A modern cross-platform task management application demonstrating .NET MAUI with Blazor Hybrid architecture.

## 🎯 Purpose

Built as a learning project to demonstrate proficiency in Microsoft's .NET MAUI framework and Blazor Hybrid pattern for cross-platform mobile development.

## 🏗️ Architecture

- **.NET MAUI**: Cross-platform framework targeting iOS, Android, Windows, macOS
- **Blazor Hybrid**: Web UI components running natively via BlazorWebView
- **Razor Components**: Component-based UI using C# and HTML
- **MVVM Pattern**: Clean architecture with dependency injection

## ✨ Features

- ✅ Full CRUD operations (Create, Read, Update, Delete)
- ✅ Task prioritization (High/Medium/Low)
- ✅ Task completion tracking
- ✅ Smart filtering (All/Pending/Completed)
- ✅ Real-time statistics dashboard
- ✅ Responsive design for mobile
- ✅ In-memory data persistence

## 🛠️ Tech Stack

- .NET 9.0 / .NET 8.0
- .NET MAUI (Multi-platform App UI)
- Blazor Hybrid
- C# 12
- Razor Components
- Dependency Injection

## 📱 Supported Platforms

- ✅ Android (API 24+)
- ✅ iOS (14.2+)
- ✅ Windows 10/11
- ✅ macOS

## 🚀 Getting Started

### Prerequisites
- Visual Studio 2022/2026
- .NET 8.0 or 9.0 SDK
- Android SDK (for Android deployment)
- Xcode (for iOS deployment on macOS)

### Installation

1. Clone the repository
```bash
   git clone https://github.com/AfrarAnver/task-manager-maui-blazor.git
   cd task-manager-maui-blazor
```

2. Open in Visual Studio
```
   Open TaskManagerApp.sln
```

3. Select target platform
   - Android device/emulator
   - iOS simulator (macOS only)
   - Windows Machine

4. Press F5 to build and run

## 📂 Project Structure
```
TaskManagerApp/
├── Components/
│   ├── Pages/
│   │   └── Tasks.razor          # Main task management UI
│   └── Layout/
├── Models/
│   └── TaskItem.cs              # Task data model
├── Services/
│   └── TaskService.cs           # Business logic layer
├── Platforms/                   # Platform-specific code
│   ├── Android/
│   ├── iOS/
│   └── Windows/
└── MauiProgram.cs              # DI container setup
```

## 🎓 Key Learnings

### Blazor Hybrid Integration
- BlazorWebView component bridges native and web
- Razor components with @code blocks for logic
- Two-way data binding with @bind directive
- Event handling with @onclick patterns

### .NET MAUI Fundamentals
- Cross-platform abstraction layer
- Platform-specific implementations
- XAML for native shell/navigation
- Hot reload for rapid development

### Architecture Patterns
- Dependency injection in MauiProgram.cs
- Service layer separation
- Component-based UI composition
- State management in Razor components

## 🔄 Future Enhancements

- [ ] SQLite local database integration
- [ ] Cloud synchronization (Firebase/Azure)
- [ ] Due dates and reminders
- [ ] Task categories/tags
- [ ] Search functionality
- [ ] Dark mode support
- [ ] Unit tests (xUnit)
- [ ] Integration tests

## 👨‍💻 Author

**Afrar Anver**  
Senior Mobile Developer | Android, iOS, Flutter

- GitHub: [@AfrarAnver](https://github.com/AfrarAnver)
- LinkedIn: [afrar-anver](https://www.linkedin.com/in/afrar-anver/)
- Email: afrar.anver@gmail.com

## 📝 License

This project is open source and available for educational purposes.

## 🙏 Acknowledgments

Built while learning .NET MAUI for expanding cross-platform development skills.