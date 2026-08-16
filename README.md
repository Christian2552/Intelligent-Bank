# Intelligent Bank - Desktop Banking & Money Transfer Application

Desktop application built with **C#** and **.NET 9** connected to a **MySQL** database.
It allows users to manage bank accounts, make deposits, execute instant transfers via IBAN, and track live transaction history.

---

## Features & Roles

- **Guest / Unauthenticated User**:
  - Access the Authentication screen to register a new profile or sign in.
- **Registered Bank User**:
  - View live account balance, assigned IBAN, and account currency.
  - Perform instant deposits into personal account balance.
  - Execute secure peer-to-peer transfers to other registered users via IBAN.
  - Built-in transaction checks (prevents self-transfers, invalid IBANs, and insufficient funds).
  - View real-time transaction history (`Received ↙` / `Sent ↗`) in a formatted DataGridView.
  - Manually refresh live account balance and transaction history.

---

## Project Structure

```text
Intelligent Bank
│
├── Program.cs                         - Main application entry point launching Authentication Screen
├── Intelligent Bank.csproj             - Project file containing .NET 9 WinForms and EF Core dependencies
│
├── UI & Forms (Windows Forms)
│   ├── Authentication_Screen.cs      - GUI logic for dynamic Sign In and Sign Up view toggling
│   ├── Authentication_Screen.Designer.cs - Visual layout definitions for authentication controls
│   ├── HomeScreen.cs                 - Main banking dashboard (Balance, Deposit, Transfer, History)
│   └── HomeScreen.Designer.cs        - Visual layout definitions for dashboard controls
│
└── Models_DB / Data Layer
    ├── User.cs                        - User entity model & authentication business logic (Login/Register)
    ├── BankAccount.cs                 - BankAccount entity model (IBAN, Balance, Currency, UserID)
    ├── Transaction.cs                 - Transaction entity model (SenderID, ReceiverID, Amount, Date)
    └── BankDbContext.cs               - EF Core DbContext mapping entities to the MySQL database
````
---

## Application Flow & Navigation

### 1. Authentication Menu
* **Sign Up**: Enter First Name, Last Name, Date of Birth, Email, Password, and PIN to create an account.
* **Sign In**: Enter registered Email and Password to log into the main dashboard.

---

### 2. Main Banking Dashboard (HomeScreen)
* **User Management & Status**:
  * View account holder name, assigned IBAN, current balance, and currency.
* **Banking Operations**:
  * **+ Deposit**: Add funds to the account using interactive input dialogs.
  * **Transfer**: Transfer money to another account by entering the target IBAN and amount.
  * **Reset History**: Instantly refresh live balance and update the transaction history grid.
  * **Exit**: Safely close the application.
* **Transaction History Grid**:
  * View timestamped incoming (`Received ↙`) and outgoing (`Sent ↗`) transfer history.

---

## Tech Stack & Dependencies

* **Language & Runtime**: C# (.NET 9.0 Windows Forms)
* **Database Provider**: Entity Framework Core 9 (Pomelo MySQL)
* **Database**: MySQL Server

### NuGet Packages
* `Pomelo.EntityFrameworkCore.MySql` (v9.0.0) — High-performance MySQL provider for EF Core
* `Microsoft.EntityFrameworkCore.Tools` (v10.0.11) — EF Core tooling and migration support

---

## Database Configuration

Ensure you have a local or remote MySQL instance running.

Example database table requirements:

```sql
CREATE DATABASE IF NOT EXISTS intelligent_bank;
USE intelligent_bank;

-- 1. Users Table
CREATE TABLE users (
    UserID INT AUTO_INCREMENT PRIMARY KEY,
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    DateBirth DATE NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    Passwrd VARCHAR(100) NOT NULL,
    PIN VARCHAR(10) NOT NULL
);

-- 2. Bank Accounts Table
CREATE TABLE bankaccount (
    BankAccID INT AUTO_INCREMENT PRIMARY KEY,
    UserID INT NOT NULL,
    IBAN VARCHAR(34) NOT NULL UNIQUE,
    Balance DECIMAL(18, 2) NOT NULL DEFAULT 0.00,
    Currency VARCHAR(10) NOT NULL DEFAULT 'BGN',
    FOREIGN KEY (UserID) REFERENCES users(UserID) ON DELETE CASCADE
);

-- 3. Transactions Table
CREATE TABLE transactions (
    TransactionId INT AUTO_INCREMENT PRIMARY KEY,
    SenderAccountId INT NOT NULL,
    ReceiverAccountId INT NOT NULL,
    Amount DECIMAL(18, 2) NOT NULL,
    TransactionDate DATETIME NOT NULL,
    FOREIGN KEY (SenderAccountId) REFERENCES bankaccount(BankAccID),
    FOREIGN KEY (ReceiverAccountId) REFERENCES bankaccount(BankAccID)
);
    
