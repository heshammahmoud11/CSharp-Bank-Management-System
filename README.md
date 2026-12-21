# 🏦 Bank Management System — V1.0

A **C# console application** that manages bank clients and their money, built from scratch with **C# fundamentals and Object-Oriented Design**.

V1 focuses on a **clean, layered architecture**: screens only talk to the user, one service holds all the business rules, and models hold the data. Every later version (login, database, GUI) builds on this structure.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-OOP-239120?logo=csharp)
![Version](https://img.shields.io/badge/version-1.0-blue)
![Storage](https://img.shields.io/badge/storage-text%20files-lightgrey)

---

## 📑 Contents
- [Features](#-features)
- [Architecture](#-architecture)
- [How an Operation Works](#-how-an-operation-works)
- [Data Storage](#-data-storage)
- [Design Decisions](#-design-decisions)
- [Project Structure](#-project-structure)
- [How to Run](#-how-to-run)
- [Known Limitations](#-known-limitations-v1)
- [Roadmap](#-roadmap)

---

## ✨ Features

The program starts with a role menu: **Client** or **Employee**.

```
Main Menu
├── [1] I am a Client
│   ├── [1] Deposit               add money (with confirmation)
│   ├── [2] Withdraw              take money (confirmation + balance check)
│   ├── [3] Check Balance         account summary
│   ├── [4] Transaction History   table of all deposits / withdrawals
│   └── [0] Back
├── [2] I am an Employee
│   ├── [1] List All Clients
│   ├── [2] Add New Client
│   ├── [3] Find Client
│   ├── [4] Delete Client         (with confirmation)
│   ├── [5] Update Client         (names, email, phone — not balance)
│   └── [0] Back
└── [0] Exit
```

| Area | What V1 does |
|---|---|
| **Client management** | Add, find, list, update, delete clients — saved to `Clients.txt` |
| **Money operations** | Deposit and withdraw with validation (no zero/negative amounts, no overdraft) |
| **Transaction history** | Every successful deposit/withdraw is recorded in `Transactions.txt` and shown per account |
| **Safety** | Confirmation before every money operation and delete; **undo** if saving to the file fails |
| **Input handling** | Invalid menu choices, numbers and empty text are re-asked, never crash the program |
| **"Search again"** | If an account number is not found, the user can try again without going back to the menu |

---

## 🧱 Architecture

![Architecture V1](docs/architecture-v1.png)

V1 uses **3 layers**. Each layer has one job and only talks to the layer below it.

| Layer | Classes | Responsibility | Never does |
|---|---|---|---|
| **1 · Presentation** | `clsMainMenu`, `clsClientScreen`, `clsEmployeeScreen`, and one screen class per operation, `clsScreen` (base), `clsInputReader` | Read input, show menus, tables and messages | Touch files, change balances |
| **2 · Business** | `clsBankService` | Validation, business rules, saving/loading, transaction history | Use `Console` |
| **3 · Models** | `clsPerson`, `clsClient`, `clsEmployee`, `clsTransaction` | Hold data and protect their own rules (e.g. a `Balance` can only change through `Deposit` / `Withdraw`) | Know about files or screens |
| **Data** | `Clients.txt`, `Transactions.txt` | Plain-text storage, one record per line | — |

**Dependency injection:** `Program.Main()` creates **one** `clsBankService` and passes it through the constructors of every screen. All screens share the same in-memory client list, so a change made in one screen is visible in all others.

**Shared helpers** (no copy-paste between screens):
- `clsScreen` (abstract) — `DrawHeader`, `DrawLine`, `Pause`, `ShowClientCard`, `ShowAccountSummary`, `ReadExistingClient`, `ShowResultMessage`
- `clsInputReader` (static) — `ReadText`, `ReadYesNo`, `ReadDecimal`

---

## 🔄 How an Operation Works

Example: a **deposit**. Every operation follows the same pattern — the screen asks, the service decides, the screen reports.

```mermaid
sequenceDiagram
    actor User
    participant Screen as clsDepositScreen
    participant Service as clsBankService
    participant Client as clsClient
    participant Files as .txt files

    User->>Screen: account number
    Screen->>Service: FindClient(acc)
    Service-->>Screen: client (or null → "search again?")
    User->>Screen: amount + confirm (Y/N)
    Screen->>Service: PerformDeposit(acc, amount)
    Service->>Client: Deposit(amount)
    Client-->>Service: Success / InvalidAmount
    Service->>Files: save Clients.txt
    alt save failed
        Service->>Client: Withdraw(amount)  (undo)
        Service-->>Screen: eSavedFailed
    else save OK
        Service->>Files: append line to Transactions.txt
        Service-->>Screen: eSuccess
    end
    Screen->>User: result message + new balance
```

The service always answers with a result enum, and the screen `switch`es on it to show the right message:

```csharp
enum enClientOperationResult
{
    eSuccess, eInvalidData, eAlreadyExists, eNotFound, eSavedFailed, eInsufficientBalance
}
```

---

## 💾 Data Storage

Both files use `#//#` as the field separator, one record per line.

**`Clients.txt`**
```
AccountNumber#//#FirstName#//#LastName#//#Email#//#Phone#//#Balance
A100#//#Hesham#//#M.Ali#//#hesham@example.com#//#9839823#//#2965782.00
```

**`Transactions.txt`**
```
AccountNumber#//#Type#//#Amount#//#BalanceAfter#//#Date
A100#//#eDeposit#//#9283#//#2965782.00#//#2026-12-22 01:07:37
```

| Operation | How the file is written | Why |
|---|---|---|
| Add client, record transaction | **Append** one line | Fast, the rest of the file is untouched |
| Delete, update, deposit, withdraw | **Rewrite** the whole clients file | A line in the middle has to change |

Numbers and dates are written with `CultureInfo.InvariantCulture` and the date format `yyyy-MM-dd HH:mm:ss`, so the files read the same on any PC language setting.

---

## 🧠 Design Decisions

- **Screens never touch files** — swapping `.txt` for a database later only changes `clsBankService`.
- **The service validates again**, even if the screen already checked (defense in depth).
- **Result enums instead of exceptions** for normal outcomes like "not found" or "insufficient balance".
- **Undo on save failure** — memory and file never disagree about a client's money.
- **Transaction history is read-only** — `clsTransaction` properties are get-only and the history is returned as `IReadOnlyList`.
- **What is stored ≠ what is shown** — the file stores `eDeposit`, the screen shows `Deposit`.

---

## 📁 Project Structure

```
Bank-Management-System-V1.0/
├── Program.cs                      entry point — creates the service, opens the main menu
│
├── clsBankService.cs               business layer (all rules + file access)
│
├── clsPerson.cs                    models
├── clsClient.cs
├── clsEmployee.cs
├── clsTransaction.cs
│
├── clsScreen.cs                    shared screen helpers (abstract base)
├── clsInputReader.cs               shared input helpers (static)
├── clsMainMenu.cs                  menus
├── clsClientScreen.cs
├── clsEmployeeScreen.cs
├── clsDepositScreen.cs             one class per operation
├── clsWithdrawScreen.cs
├── clsCheckBalanceScreen.cs
├── clsTransactionHistoryScreen.cs
├── clsListAllClients.cs
├── clsAddNewClientScreen.cs
├── clsFindClientScreen.cs
├── clsDeleteClientScreen.cs
├── clsUpdateClientScreen.cs
│
├── Clients.txt                     data
├── Transactions.txt
└── docs/architecture-v1.png
```

---

## ▶️ How to Run

### Requirements
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Any OS (Windows, Linux, macOS) — the program runs in the terminal

Check your installation:
```bash
dotnet --version
```

### Steps

**1. Clone the repository**
```bash
git clone https://github.com/heshammahmoud11/CSharp-Bank-Management-System.git
cd CSharp-Bank-Management-System
```

**2. Set the data file paths** ⚠️

In V1 the file paths are written directly in `clsBankService.cs`. Open it and change these two lines to where `Clients.txt` and `Transactions.txt` are on **your** computer:

```csharp
private readonly string _clientFilePath      = @"/your/path/Clients.txt";
private readonly string _TransactionFilePath = @"/your/path/Transactions.txt";
```
> Windows example: `@"C:\Projects\CSharp-Bank-Management-System\Clients.txt"`

**3. Build and run**
```bash
dotnet run
```

**4. Try it**
- Choose `[2] I am an Employee` → `[1] List All Clients` to see the sample data
- Choose `[1] I am a Client` → `[1] Deposit`, enter an account number such as `A100`
- Then `[4] Transaction History` with the same account to see the new record

---

## ⚠️ Known Limitations (V1)

- File paths are **hard-coded** (see step 2 above).
- **No login** — any user can open any account by typing its number.
- A manually damaged line in a `.txt` file can stop the program while loading.
- If saving the transaction history fails after the balance was saved, the history line is lost (no database transaction yet).
- The withdraw screen previews the new balance before the service checks for insufficient balance.

---

## 🗺️ Roadmap

**V2**
- Relative file paths (works on any PC without editing code)
- Client login — clients see only their own account
- Organized folders: `Screens/`, `Services/`, `Models/`, `Data/`
- Safer file reading (skip or report broken lines)
- Transfer between accounts

**V3**
- SQL Server database instead of text files
- Database transactions (balance + history saved together, or not at all)
- New-customer sign-up with employee approval

---

## 👤 Author

**Hesham** — self-taught developer learning C# and OOP.
GitHub: [@heshammahmoud11](https://github.com/heshammahmoud11)
