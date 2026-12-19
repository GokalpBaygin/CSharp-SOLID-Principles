
# C# SOLID Principles

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge)
![Unity](https://img.shields.io/badge/Unity-000000?style=for-the-badge&logo=unity)
![License](https://img.shields.io/badge/License-MIT-blue?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-Completed-brightgreen?style=for-the-badge)

## Overview

A collection of practical implementations of the five
SOLID principles using C# and Unity.

This repository demonstrates my understanding of
object-oriented programming, clean code, abstraction,
maintainability, and extensible software architecture
through hands-on learning projects.

## SOLID Principles

| Principle | Application | Status |
|---|---|---|
| SRP | Product Sales and Reporting | Completed |
| OCP | Discount Management | Completed |
| LSP | Vehicle Management | Completed |
| ISP | Employee Management | Completed |
| DIP | Payment Management | Completed |

## 1. Single Responsibility Principle (SRP)

A product sales and reporting system that separates
data storage, sales operations, and reporting.

### Features

- Separation of responsibilities
- Product data management
- Stock management
- Sales validation
- Revenue calculation
- Report generation

[View Source Code](01-Single-Responsibility/SRPDemo.cs)

## 2. Open/Closed Principle (OCP)

An extensible discount management system that supports
new discount types without modifying existing
management logic.

### Features

- Interface-based architecture
- Standard, premium, and holiday discounts
- Polymorphism
- Extensible discount implementations

[View Source Code](02-Open-Closed/OCPDemo.cs)

## 3. Liskov Substitution Principle (LSP)

A vehicle management system demonstrating how derived
classes can substitute their base class without
breaking expected behavior.

### Features

- Abstract classes
- Inheritance
- Polymorphism
- Capability-based interfaces
- Motorized and non-motorized vehicles
- Generic collections

[View Source Code](03-Liskov-Substitution/LSPDemo.cs)

## 4. Interface Segregation Principle (ISP)

An employee management system that separates
responsibilities into small, focused interfaces.

### Features

- Capability-specific interfaces
- Regular employees
- Managers
- Robot employees
- Interface-based collections
- Independent work, meal, and management operations

[View Source Code](04-Interface-Segregation/ISPDemo.cs)

## 5. Dependency Inversion Principle (DIP)

A payment management system that depends on abstractions
rather than concrete payment implementations.

### Features

- Constructor Dependency Injection
- Interface-based dependencies
- Readonly dependency fields
- Credit card payments
- Cash payments
- Bank transfers
- Digital wallet payments
- Payment amount validation

[View Source Code](05-Dependency-Inversion/DIPDemo.cs)

## Technologies and Concepts

- C#
- Unity
- Object-Oriented Programming (OOP)
- SOLID Principles
- Abstraction
- Encapsulation
- Inheritance
- Polymorphism
- Interfaces
- Dependency Injection
- Generic Collections
- Manual Software Testing

## Repository Structure

    CSharp-SOLID-Principles/
    ├── 01-Single-Responsibility/
    │   └── SRPDemo.cs
    ├── 02-Open-Closed/
    │   └── OCPDemo.cs
    ├── 03-Liskov-Substitution/
    │   └── LSPDemo.cs
    ├── 04-Interface-Segregation/
    │   └── ISPDemo.cs
    ├── 05-Dependency-Inversion/
    │   └── DIPDemo.cs
    ├── .gitignore
    ├── LICENSE
    └── README.md

## Testing Results

All five implementations have been manually tested
in Unity.

| Principle | Passed | Total | Status |
|---|---|---|---|
| SRP | 5 | 5 | Passed |
| OCP | 6 | 6 | Passed |
| LSP | 5 | 5 | Passed |
| ISP | 6 | 6 | Passed |
| DIP | 8 | 8 | Passed |
| Total | 30 | 30 | 100% |

Test scenarios cover expected behavior, invalid inputs,
polymorphism, interface segregation, and dependency
injection.

## How to Run

1. Clone or download this repository.
2. Open or create a Unity project.
3. Copy the desired C# script into the Assets folder.
4. Create an empty GameObject.
5. Attach the corresponding demo script.
6. Open the component context menu in the Inspector.
7. Select the corresponding Run Tests option.
8. Review the results in the Unity Console.

## Limitations

- These implementations are educational examples.
- Tests are manual, not automated unit tests.
- A complete Unity project is not included.
- Payment operations are simulated through console logs.
- Discount calculations use float for demonstration.
- Production-level validation is outside the current scope.

## Future Improvements

- Automated unit testing
- Namespace organization
- Additional practical examples
- Production-level validation
- Further architectural improvements

## Related Repository

[C# Design Patterns](https://github.com/GokalpBaygin/CSharp-Design-Patterns)

## Author

Gökalp Baygın

Aspiring Unity Game Developer and C#/.NET Developer.

GitHub: https://github.com/GokalpBaygin

## License

This project is licensed under the MIT License.
