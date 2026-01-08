# ASP.NET Core ViewModel Sample

This project demonstrates the use of **ViewModels** in an **ASP.NET Core MVC** application to achieve clear separation of concerns between the UI and business logic.

## Purpose

The goal of this project is to show how ViewModels can be used to:
- Shape data specifically for views
- Avoid exposing domain or entity models directly to the UI
- Improve maintainability and readability
- Support validation and UI-specific logic

## Technologies

- ASP.NET Core
- MVC Pattern
- C#
- Razor Views

## Key Concepts

- ViewModel design
- Model binding
- Validation with Data Annotations
- Clean MVC architecture

## Project Structure

- **Models** – Domain or data models  
- **ViewModels** – View-specific data containers  
- **Controllers** – Handle requests and map data to ViewModels  
- **Views** – Razor views consuming ViewModels  

## Getting Started

1. Clone the repository
2. Open the solution in Visual Studio or VS Code
3. Run the project using `dotnet run`
4. Navigate to the application in your browser

## Notes

This project is intended for learning and reference purposes and can be extended to include mapping tools such as AutoMapper or a clean architecture setup.

## License

This project is open-source and available for educational use.
