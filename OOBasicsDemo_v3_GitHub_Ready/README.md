# OOBasicsDemo_v3

## From OOP Classes to Component-Based Design (CBD)

This project is a modern C# Console Application designed for teaching the transition from basic Object-Oriented Programming (OOP) concepts to early Component-Based Design (CBD) thinking.

It is based on the previous `OOBasicsDemo_v2` example, but introduces an important architectural improvement:

```text
Version 2:
Employee ----> TimeSheet

Version 3:
Employee ----> ITimeSheet <---- TimeSheet
```

The main goal is to show students how a class can begin to behave like a component when it depends on an interface rather than a concrete class.

---

## Main Concepts

This project demonstrates:

- Classes and Objects
- Fields and Methods
- Constructors
- Object Collaboration
- Messages between Objects
- has-a Relationship
- uses-a Relationship
- Interface as Contract
- Loose Coupling
- Basic Dependency Injection
- Dependency Inversion Principle (SOLID)
- First step toward Component-Based Design

---

## Project Structure

```text
OOBasicsDemo_v3
│
├── OOBasicsDemo_v3.csproj
├── Program.cs
├── Employee.cs
├── ITimeSheet.cs
├── TimeSheet.cs
├── Location.cs
└── Department.cs
```

---

## File Responsibilities

| File | Purpose |
|---|---|
| `Program.cs` | Entry point; creates objects and wires dependencies |
| `Employee.cs` | Main domain component; depends on `ITimeSheet` |
| `ITimeSheet.cs` | Interface / contract for timesheet behavior |
| `TimeSheet.cs` | Concrete implementation of `ITimeSheet` |
| `Location.cs` | Demonstrates has-a relationship |
| `Department.cs` | Demonstrates collection of objects/components |

---

## Key Design Idea

In `v2`, `Employee` depended directly on `TimeSheet`.

That design works, but it creates stronger coupling.

In `v3`, `Employee` depends on `ITimeSheet` instead:

```csharp
private readonly ITimeSheet timeSheet;
```

This means `Employee` does not care how overtime is recorded. It only knows that there is a component capable of performing:

```csharp
void AddEntry(string employeeName, int hours);
```

---

## CBD Mapping

| OOP Concept | CBD Interpretation |
|---|---|
| Class | Component candidate |
| Object | Runtime component instance |
| Method call | Message / interface call |
| Interface | Contract between components |
| Constructor parameter | Dependency Injection |
| Direct dependency | Tight coupling |
| Interface dependency | Loose coupling |

---

## SOLID Connection

This project demonstrates the **Dependency Inversion Principle (DIP)**:

> High-level modules should not depend directly on low-level modules. Both should depend on abstractions.

In this project:

| Role | Example |
|---|---|
| High-level component | `Employee` |
| Low-level implementation | `TimeSheet` |
| Abstraction | `ITimeSheet` |

---

## How to Run in Visual Studio Community

1. Download or clone this repository.
2. Open Visual Studio Community.
3. Choose **Open a project or solution**.
4. Open:

```text
OOBasicsDemo_v3/OOBasicsDemo_v3.csproj
```

5. Build the project.
6. Run the project.

---

## How to Run Using .NET CLI

From the project folder:

```bash
dotnet restore
dotnet build
dotnet run
```

---

## Expected Output

The output will show:

- Employee information
- Email example
- Location movement
- Overtime recording through `ITimeSheet`
- Department employee listing

---

## Teaching Message

> In Version 2, we built classes that collaborate.
>
> In Version 3, we started building components that communicate through interfaces.
>
> This is the bridge between OOP and Component-Based Design.
