# ClassSlot — Make-up Class Scheduling & Polling System

ASP.NET WebForm (.NET Framework 4.8, C#) + SQL Server 2016+ web application for proposing, approving, polling, and finalizing make-up class schedules across three roles: **Admin**, **Lecturer (`GiangVien`)**, and **Student (`SinhVien`)**.

## Repository Structure

```text
class-slot-aspx/
├── class-slot-aspx.sln        # Visual Studio Solution (VS 2019 / 2022 / 2026 compatible)
├── database/
│   └── script.sql             # 7-table 3NF schema, constraints, indexes & sample data
├── docs/
│   ├── TEAM_GUIDE.md              # Consolidated spec, setup guide & team work breakdown
│   ├── dacta_website_xeplichhocbu.md
│   └── phancong_congviec_nhom.md
└── ClassSlot/                 # ASP.NET WebForm Web Application (.NET Framework 4.8)
    ├── Core/                  # BasePage (authentication & role authorization)
    ├── DAL/                   # DbHelper (pure ADO.NET parameterized queries)
    ├── BLL/                   # Business logic, SHA-256 hashing, 16-period & overlap checker
    ├── Controls/              # Shared User Controls (ucThongBao, ucBangThongKe)
    ├── Site.Master            # Shared Bootstrap 5 layout with role-based navigation
    ├── Login.aspx             # Unified login entry point
    ├── Dashboard.aspx         # Role-based overview & notifications
    ├── Admin_*.aspx           # Member 2 (Admin module)
    ├── GV_*.aspx              # Member 1 (Lecturer module)
    └── SV_*.aspx              # Member 3 (Student module)
```

## Local Setup

1. **Database:** Open SQL Server Management Studio (SSMS) or run `sqlcmd` against your SQL Server instance (`.\SQLEXPRESS` by default) and execute `database/script.sql`.
   ```powershell
   sqlcmd -S ".\SQLEXPRESS" -E -f 65001 -i ".\database\script.sql"
   ```
2. **Connection String:** `ClassSlot/Web.config` defaults to `Data Source=.\SQLEXPRESS;Initial Catalog=QL_LichHocBu;Integrated Security=True;`. If your machine uses a different SQL Server instance, adjust it locally without committing `Web.config`.
3. **Run in Visual Studio:** Open `class-slot-aspx.sln`, restore NuGet packages if prompted, and press **F5**.

## Sample Accounts (Password: `123456`)

| Role | Demo Username | Additional Seeded IDs / Notes |
| :--- | :--- | :--- |
| Admin | `admin` (`AD001`) | Manages users, approves/rejects requests, assigns rooms |
| Lecturer | `gv_khoa` (`GV001`) | Also `gv_tuan` (`GV002`); classes `LTW26101`, `PTTK26101`, `CSDL26101` |
| Student | `sv01` (`0024410001`) | Also `0024410002`–`0024410006` (`0024410005` pending on `LTW26101`; `0024410006` not yet enrolled) |

## Team Git Workflow

- Do **not** push directly to `main`; create a feature branch (`feat/admin-module` or `feat/student-module`) and open a Pull Request.
- Do **not** add new `.aspx`/`.cs` files or modify shared files (`ClassSlot.csproj`, `Web.config`, `Site.Master`, `DAL/`, `Core/`, `Controls/`). All module files are pre-scaffolded on `main`.
