# OOBasicsDemo_v4

## Interfaces, Polymorphism, Inheritance, and Composition

This project extends `OOBasicsDemo_v3` into a richer teaching demo for Chapter 5: interfaces, polymorphism, inheritance, abstract classes, and composition instead of inheritance.

The central teaching question is:

> When should we use inheritance, and when should we prefer composition?

## Learning Goals

This project demonstrates:

- Programming to an interface
- Interface as a contract
- Multiple implementations of the same interface
- Interface polymorphism
- Inheritance
- Abstract classes
- Inheritance polymorphism
- Overriding methods
- Composition instead of inheritance
- Dynamic role changes
- CBD thinking: components interacting through contracts

## Project Structure

```text
OOBasicsDemo_v4
│
├── Program.cs
├── Employee.cs
├── Department.cs
├── Location.cs
│
├── ITimeSheet.cs
├── DatabaseTimeSheet.cs
├── FileTimeSheet.cs
│
├── EmployeeBase.cs
├── SalariedEmployee.cs
├── HourlyPaidEmployee.cs
│
├── IEmployeeRole.cs
├── SalariedRole.cs
└── HourlyPaidRole.cs
```

## Main Idea

### Version 3

```text
Employee ----> ITimeSheet <---- TimeSheet
```

### Version 4

```text
ITimeSheet <---- DatabaseTimeSheet
ITimeSheet <---- FileTimeSheet

EmployeeBase <---- SalariedEmployee
EmployeeBase <---- HourlyPaidEmployee

Employee ---- has-a ----> IEmployeeRole
IEmployeeRole <---- SalariedRole
IEmployeeRole <---- HourlyPaidRole
```

## Why Composition?

Inheritance works well for stable **is-a** relationships.

Composition works better for changing roles:

```text
Susan is an Employee.
Susan currently has a SalariedRole.
Later, Susan can have an HourlyPaidRole.
```

The Employee object remains the same, but the role changes at runtime.

## CBD Connection

Component-Based Design focuses on clear interfaces, replaceable implementations, low coupling, reusable components, and dynamic composition of behavior.

This project moves students from basic OOP toward CBD thinking.

## How to Run in Visual Studio Community

1. Open Visual Studio Community.
2. Choose **Open a project or solution**.
3. Open `OOBasicsDemo_v4.sln`.
4. Build the solution.
5. Run the project.

## How to Run Using .NET CLI

```bash
cd OOBasicsDemo_v4
dotnet restore
dotnet build
dotnet run
```
