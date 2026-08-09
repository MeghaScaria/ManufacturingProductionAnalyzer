# 🏭 Manufacturing Production Analyzer

A menu-driven C# .NET Console Application that analyzes production data collected from different production shifts and generates daily production statistics. The application demonstrates Object-Oriented Programming (OOP), input validation, collection handling, and separation of responsibilities through a simple and structured console application.

## 📌 Features

- Enter production data
- Specify the production line name
- Specify the number of production shifts
- Record units produced for each shift
- View production summary
- Calculate total production
- Calculate average production per shift
- Find the highest production
- Find the lowest production
- Identify the shift(s) with the highest production
- Reset production data
- Exit the application
- Input validation for user inputs
- Supports a variable number of production shifts
- Menu-driven console interface

---

## 🛠️ Technologies Used

- C#
- .NET Console Application
- Object-Oriented Programming (OOP)
- `List<int>` for storing production values

---

## 📂 Project Structure

```text
ManufacturingProductionAnalyzer/
│
├── Models/
│   ├── ProductionData.cs
│   └── ProductionSummary.cs
│
├── Services/
│   ├── ProductionAnalyzer.cs
│   ├── InputValidator.cs
│   └── InputHandler.cs
│
├── UI/
│   └── Menu.cs
│
└── Program.cs
```

## 🐳 Docker

This application can also be built and run as a Docker container.

### Build the Docker image

docker build -t manufacturing-production-analyzer .

### Run the container

docker run -it manufacturing-production-analyzer
