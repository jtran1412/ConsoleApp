# ConsoleApp

A simple .NET console application targeting `net9.0`. It presents a menu to:

- Add two numbers
- Display numbers from 1 to N
- Greet a user by name

## Prerequisites

- **.NET SDK 9.0** or later
  - Check your version:
    ```bash
    dotnet --version
    ```
  - If you need the SDK, install from `https://dotnet.microsoft.com/download`.

## Getting Started

From the project directory (`ConsoleApp`):

- **Restore (optional, happens on build):**
  ```bash
  dotnet restore
  ```

- **Build:**
  ```bash
  dotnet build
  ```

- **Run:**
  ```bash
  dotnet run
  ```

## Usage

When the app starts, choose an option:

- `1` Add two numbers
  - Enter the first integer
  - Enter the second integer
  - The sum is printed

- `2` Display numbers up to N
  - Enter an integer `N`
  - Numbers `1..N` are printed, one per line

- `3` Greet user
  - Enter your name
  - A greeting is printed

## Project Structure

```
ConsoleApp/
  ConsoleApp.csproj
  Program.cs
  README.md
  obj/            # build artifacts
```

## Notes

- Input is parsed with `int.Parse` for numeric options; non-integer input will throw. Use valid integers when prompted.
- Target framework is `net9.0` (see `ConsoleApp.csproj`). Update if your environment uses a different SDK.

