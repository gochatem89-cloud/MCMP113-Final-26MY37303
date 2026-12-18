\# Testing Checklist - Mini Bank Account



\*\*Student:\*\* Goch Atem Dau Deng (`26MY37303`)  

\*\*Course:\*\* MCMP113 (2026–2027 Fall)



\## Test Cases



| # | Action / Input | Expected Result | Status |

|---|---|---|---|

| 1 | Invalid menu choice (`gitbpull` or `9`) | Prints `Please enter a whole number from 0 to 5.` and re-prompts | Passed |

| 2 | Deposit (`1`) -> `250.50` | Balance updates to `250.50`, transaction recorded | Pending |

| 3 | Withdraw (`2`) -> `500` (insufficient funds) | Prints `Insufficient funds. Current balance is 250.50.` | Pending |

| 4 | Withdraw (`2`) -> `50.50` | Balance updates to `200.00`, withdrawal recorded | Pending |

| 5 | Check Balance (`3`) | Displays `Current balance: 200.00` | Pending |

| 6 | Transaction History Submenu (`4`) -> `1`, `2`, `3`, `0` | Shows last 10, totals, largest transaction, then returns | Pending |

| 7 | Interest Calculator (`5`) -> `1000`, `5`, `2` | Simple interest `100.00`, Final amount `1100.00` | Pending |

| 8 | Exit (`0`) | Prints `Goodbye!` and closes cleanly | Pending |

