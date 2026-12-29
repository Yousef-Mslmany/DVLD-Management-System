# DVLD — Driver & Vehicle Licensing Department Management System

![C#](https://img.shields.io/badge/C%23-.NET%20Framework-512BD4?logo=dotnet&logoColor=white)
![WinForms](https://img.shields.io/badge/UI-Windows%20Forms-0078D6?logo=windows&logoColor=white)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Architecture](https://img.shields.io/badge/Architecture-3--Tier-2EA44F)
![License](https://img.shields.io/badge/License-MIT-blue)

A full-featured desktop application for managing the **Driver & Vehicle Licensing Department (DVLD)** workflows, built with **C#**, **.NET Windows Forms**, **ADO.NET**, and **SQL Server** using a clean **3-Tier Architecture**.

---

## Key Features

* **People Management:** Full CRUD operations with dynamic filtering, national number validation, and profile image handling.
* **Users & Authentication:** Role/activity status management, credential verification, password changes, and "Remember Me" login support.
* **Local Driving License Applications:** End-to-end workflow from submitting a new application to passing required tests and issuing the license.
* **Test Appointments & Scheduling:** Structured management for Vision, Written, and Street tests, including retake test handling and appointment locking.
* **License Services:**
  * Issue First-Time Local Driving Licenses
  * Issue International Driving Licenses
  * Renew Expired Licenses
  * Replace Lost or Damaged Licenses
  * Detain & Release Licenses with fine tracking
* **Drivers & License History:** Complete view of registered drivers along with their local and international license history.
* **System Configuration:** Manage application types, test types, and service fees.

---

## Architecture & Project Structure

The solution (`DVLD-Management-System.sln`) follows a **3-Tier Architecture** to separate UI logic, business rules, and database operations:

```text
DVLD-Management-System/
├── DVLD_Presentation/     # Windows Forms UI, reusable UserControls, and global helpers
├── DVLD_Business/         # Business logic layer, validations, and domain entities
├── DVLD_DataAccess/       # ADO.NET data access layer and parameterized SQL queries
├── Database/
│   ├── DVLD_Database.sql  # Full database schema and seed data script
│   └── DVLD_ERD.png       # Entity-Relationship Diagram
├── Screenshots/           # Application UI screenshots
└── LICENSE.txt            # MIT License
```

---

## Database Schema (ERD)

![DVLD Entity-Relationship Diagram](Database/DVLD_ERD.png)

---

## Application Screenshots

| Login Screen | Main Dashboard |
| :---: | :---: |
| ![Login Screen](Screenshots/01-Login.png) | ![Main Dashboard](Screenshots/02-Main-Dashboard.png) |

| Manage People | Local Driving License Applications |
| :---: | :---: |
| ![Manage People](Screenshots/03-Manage-People.png) | ![Local Applications](Screenshots/04-Local-Applications.png) |

| Driver License Info | License History |
| :---: | :---: |
| ![License Info](Screenshots/05-License-Info.png) | ![License History](Screenshots/06-License-History.png) |

### Test Appointments
![Test Appointments](Screenshots/07-Test-Appointments.png)

---

## Getting Started

### Prerequisites
* Windows OS
* Visual Studio (with `.NET desktop development` workload)
* Microsoft SQL Server & SQL Server Management Studio (SSMS)

### Installation & Setup

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/Yousef-Mslmany/DVLD-Management-System.git](https://github.com/Yousef-Mslmany/DVLD-Management-System.git)
   ```
2. **Set up the database:**
   * Open SQL Server Management Studio (SSMS).
   * Open and execute `Database/DVLD_Database.sql` to create the `DVLD` database with its tables and sample data.
3. **Configure the connection string:**
   * Open `DVLD-Management-System.sln` in Visual Studio.
   * Update the SQL Server connection string inside the `DVLD_DataAccess` project (or `App.config`) to match your local SQL Server instance.
4. **Build and Run:**
   * Set `DVLD_Presentation` as the Startup Project.
   * Press `F5` to build and launch the application.

### Demo Credentials
Use the following sample account included in the database script to explore the system:
* **Username:** `user4`
* **Password:** `1234`

---

## Acknowledgments

This project was independently analyzed, designed, and implemented as part of the structured software engineering roadmap by **Dr. Mohammed Abu-Hadhoud** ([ProgrammingAdvices](https://programmingadvices.com/)).

---

## License

This project is licensed under the MIT License — see the [LICENSE.txt](LICENSE.txt) file for details.

---

## Author

**Yousef Mslmany**
* GitHub: [@Yousef-Mslmany](https://github.com/Yousef-Mslmany)