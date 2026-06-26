# Matrix Solver

This is a small .NET web app for doing basic matrix operations in the browser. It lets you enter two matrices, choose an operation, and see the result along with the step-by-step calculation.

## What it does

You can currently work with:

- Addition
- Subtraction
- Multiplication
- Transpose

The app shows the result as a matrix and also lists the individual calculation steps so it is easier to follow what happened.

## Tech stack

- ASP.NET Core with Razor components
- C#
- .NET 9

## Run locally

From the project folder, run:

```bash
dotnet run --project MatrixSolver
```

Then open the local URL shown in the terminal.

## Run tests

```bash
dotnet test MatrixSolver.Tests
```

## Project layout

- MatrixSolver: the main web app
- MatrixSolver.Tests: unit tests for the calculator service

If you want to tweak the UI or add more operations, the main logic is in the calculator service and the page itself lives under the Components folder.
