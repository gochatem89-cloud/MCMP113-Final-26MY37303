# MCMP113 Final Project - Mini Bank Account

**Student:** Goch Atem Dau Deng (`26MY37303`)  
**Course:** MCMP113 Introduction to Basic Algorithms and Programming (2026–2027 Fall)  
**Target Framework:** .NET 11 (`net11.0`)

## Overview
A console-based Mini Bank Account application in C# that tracks a running account balance, records deposits and withdrawals in a fixed-size array (`double[100]`), provides a transaction-history submenu, calculates simple interest, and validates user input.

## Features
- **Deposit Money (`1`):** Validates positive amounts, updates the balance, and records the transaction.
- **Withdraw Money (`2`):** Blocks withdrawals when balance is `0.00` or funds are insufficient, updates the balance, and records a negative transaction entry.
- **Check Balance (`3`):** Displays the current balance formatted to two decimal places.
- **Transaction History Submenu (`4`):**
  - View last 10 transactions
  - View total deposits & withdrawals
  - View largest transaction (by absolute value)
- **Interest Calculator (`5`):** Computes simple interest and final amount for a principal, annual rate (%), and 1–50 years.
- **Exit (`0`):** Exits the application loop.

## How to Build and Run
1. Clone or pull the repository:
   ```bash
   git clone [https://github.com/gochatem89-cloud/MCMP113-Final-26MY37303.git](https://github.com/gochatem89-cloud/MCMP113-Final-26MY37303.git)
   cd MCMP113-Final-26MY37303
## Sample Console Run
```text
===== MINI BANK ACCOUNT =====
1) Deposit Money
2) Withdraw Money
3) Check Balance
4) Transaction History (submenu)
5) Interest Calculator
0) Exit
Your choice: 1

--- Deposit Money ---
Enter deposit amount: 250.50
Deposited: 250.50
New balance: 250.50
