# I en C Kitchenware: Point of Sale System

A desktop point-of-sale (POS) and inventory system for **I en C Kitchenware**, built with **VB.NET Windows Forms**, a **Microsoft Access** database and **Crystal Reports**.

## Features

- **Login with roles:** Admins get full access. Users (cashiers and stockmen) get limited access.
- **User management:** Add, edit, search and delete user accounts.
- **Stock management:** Keep the product inventory with item pictures and critical-stock levels.
- **Cashier:** Ring up sales, change quantities, void items and take payments, with a printed receipt.
- **Reports:** Transaction, stock, user and receipt reports through Crystal Reports, plus export to Microsoft Excel.
- **Activity log:** Records user activity in the system.

## Built with

| Component | Version |
|---|---|
| Language | Visual Basic .NET |
| Framework | .NET Framework 4.5 (Windows Forms) |
| IDE | Visual Studio 2015 or later |
| Database | Microsoft Access (`.mdb`, Jet OLEDB 4.0) |
| Reporting | SAP Crystal Reports for Visual Studio (runtime 13.0) |

## Requirements

1. **Windows**
2. **Visual Studio** 2015 or newer, with the *.NET desktop development* workload
3. **SAP Crystal Reports for Visual Studio** (developer version and runtime 13.0)
4. **Microsoft Excel** (only needed for the Excel export)

> The database uses the 32-bit **Microsoft Jet 4.0** provider, so the project must build as **x86**. If it builds as *Any CPU* or x64, you get the error *"provider is not registered on the local machine"*.

## Getting started

```cmd
git clone https://github.com/Fotatoe24/IenC-POS.git
cd IenC-POS
```

1. Open `userform.sln` in Visual Studio.
2. Set the platform to **x86** in the toolbar.
3. Press **F5** to build and run.

The app loads its data from the folder the program runs in (`userform\bin\Debug\`):

| Folder | Contents |
|---|---|
| `database\Database1.mdb` | Main database: users, stock, transactions, voids, activity log |
| `images\` | UI images |
| `stockpic\` | Product pictures |
| `reports\` | Crystal Reports files |
| `archive\` | Archived data |

## Project structure

```
userform.sln                 Visual Studio solution
userform/
├── log_in-form.vb           Login screen
├── Selectionform.vb         Main menu (User / Stocks / Cashier / Report)
├── User_form.vb             User management
├── Stock_form.vb            Inventory management
├── cashier_form.vb          Point of sale
├── Receipform.vb            Receipt
├── Report_form.vb           Reports
├── Crystalrpt_Form.vb       Crystal Reports viewer
├── Activitylog.vb           Activity log
├── Connection.vb            Database connection and shared variables
├── Crpt*.rpt                Crystal Reports templates
└── bin/Debug/               Runtime data (database, images, stock pictures)
Setup/Setup.vdproj           Installer project
```

## Keyboard shortcuts

### User and Stock forms

| Action | Shortcut |
|---|---|
| New | `Ctrl + N` |
| Save | `Ctrl + S` |
| Edit | `Ctrl + E` |
| Search | `Ctrl + F` |
| Delete | `Ctrl + Delete` |
| Cancel | `Ctrl + X` |
| Export to Excel | `Alt + E` |
| Crystal Report | `Alt + C` |
| Exit | `Alt + F4` |
| First record | `Ctrl + ↑` |
| Next record | `Ctrl + →` |
| Previous record | `Ctrl + ←` |
| Last record | `Ctrl + ↓` |

### Cashier

| Action | Keys |
|---|---|
| Pay / transact | Stock ID field + `Num Lock` |
| Deduct quantity | Stock ID field + `F1` |
| Void selected item | Stock ID field + `Delete` |
| Void all | Quantity field + `Esc` |
| Cancel payment | Amount field + `Num Lock` |
| Log out | Stock ID field + `Esc` |
| Export to Excel | `Alt + E` |
| Crystal Report | `Alt + C` |

## Building the installer

The `Setup` project creates `setup.exe` and `Setup.msi`. To build it in Visual Studio, you need the **Microsoft Visual Studio Installer Projects** extension.

## Authors

Developed as a CSE final project.
