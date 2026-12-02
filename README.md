<div align="center" dir="rtl">

# Factory Production Dashboard

**داشبورد پایش تولید کارخانه — ASP.NET Core MVC + SQL Server + jQuery + Chart.js**

[![.NET](https://img.shields.io/badge/.NET-10.0-purple?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-red?style=for-the-badge&logo=microsoftsqlserver)](https://www.microsoft.com/sql-server)
[![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)](LICENSE)

</div>

---

## 📋 درباره ی پروژه

یک داشبورد صنعتی برای **پایش تولید کارخانه** که شامل:

- **مدیریت ایستگاه های کاری** (CRUD کامل)
- **ثبت تولید و ضایعات** روزانه/شیفتی
- **داشبورد لحظه ای** با نمودار و auto-refresh
- **گزارش OEE** (Overall Equipment Effectiveness)
- **فیلترهای پیشرفته** بر اساس ایستگاه و تاریخ

---

## 🛠️ فناوری ها

| لایه | فناوری |
| :--- | :--- |
| **Backend** | ASP.NET Core MVC (.NET 10) |
| **ORM** | Entity Framework Core 10 |
| **Database** | SQL Server (LocalDB) |
| **Frontend** | Razor Views, Bootstrap 5, jQuery |
| **Charts** | Chart.js 4 |
| **Architecture** | MVC, Repository Pattern (via EF Core), Dependency Injection |

---

## 🏗️ معماری
	FactoryDashboard.Web/
	├── Controllers/          # HomeController, WorkstationsController, ProductionLogsController
	├── Models/               # Workstation, ProductionLog, WorkstationStatus (enum)
	├── ViewModels/           # ProductionLogListViewModel, ProductionLogCreateViewModel
	├── Data/                 # AppDbContext (EF Core)
	├── Views/                # Razor Views (Home, Workstations, ProductionLogs)
	├── wwwroot/              # CSS, JS (dashboard.js), lib
	└── Program.cs            # DI, DbContext registration

### نکات معماری:

- **Dependency Injection:** `AppDbContext` به صورت `Scoped` تزریق می شود.
- **Async/Await:** تمام عملیات دیتابیس async هستند.
- **Computed Properties:** `GoodUnits`, `DefectRate`, `ShiftName` در `ProductionLog` (با `[NotMapped]`).
- **Data Annotations:** اعتبارسنجی در مدل ها (`[Required]`, `[Range]`, `[StringLength]`).
- **Seed Data:** داده های اولیه با `HasData` (مقادیر ثابت).

---

## 🚀 اجرا

### پیش نیاز ها

- .NET 10 SDK
- SQL Server (LocalDB) یا SQL Server Express
- Visual Studio 2022 (یا VS Code + CLI)

### مراحل

	1. Clone:
		git clone https://github.com/MortezaZareiZakliki/factory-production-dashboard.git
		cd factory-production-dashboard

	2. Restore packages:
		dotnet restore

	3. Update database (migrations):
		dotnet ef database update

	4. Run:
		dotnet run

	سپس در مرورگر: `https://localhost:5001`

---

## 📊 صفحات اصلی

| مسیر | توضیح |
| :--- | :--- |
| `/` | داشبورد اصلی (کارت های خلاصه، نمودار 7 روز اخیر، نمودار ایستگاه ها) |
| `/Workstations` | مدیریت ایستگاه های کاری (CRUD) |
| `/ProductionLogs` | ثبت و مدیریت لاگ های تولید (با فیلتر) |
| `/Home/OeeReport` | گزارش OEE با فیلتر تاریخ |

---

## 🎯 قابلیت های کلیدی

### 1. داشبورد لحظه ای

- کارت های خلاصه: تعداد ایستگاه ها، تولید امروز، نرخ ضایعات
- نمودار میله‌ای: تولید 7 روز اخیر (سالم/معیوب)
- نمودار دونات: تولید امروز هر ایستگاه
- **Auto-refresh** هر 30 ثانیه با jQuery AJAX
- دکمه ی **Refresh Now**

### 2. مدیریت تولید

- ثبت تولید روزانه/شیفتی هر ایستگاه
- محاسبه ی خودکار `GoodUnits` و `DefectRate`
- فیلتر بر اساس ایستگاه و بازه ی تاریخ
- Summary cards (Total Produced, Defective, Defect Rate)

### 3. گزارش OEE

- محاسبه ی `Availability × Performance × Quality`
- نمایش OEE برای هر ایستگاه (با رنگ بندی: سبز/زرد/قرمز)
- فیلتر تاریخ
- نمودار مقایسه ای

---

## 📸 اسکرین شات

![Dashboard](docs/screenshots/dashboard.jpg)
![OEE Report](docs/screenshots/oee.jpg)

---

## 🧪 تست

> **توجه:** تست های خودکار هنوز اضافه نشده اند. در نسخه های بعدی، `xUnit` برای تست سرویس ها و کنترلرها اضافه می شود.

---

## 🗺️ نقشه ی راه آینده

- [ ] افزودن **احراز هویت** (ASP.NET Core Identity)
- [ ] افزودن **تست های واحد** (xUnit)
- [ ] **Docker** کردن پروژه
- [ ] افزودن **گزارش های PDF** (QuestPDF)
- [ ] **API** جداگانه برای موبایل
- [ ] **Background Service** برای محاسبه ی خودکار OEE

---

## 👤 نویسنده

**مرتضی زارعی زکلیکی**

- GitHub: [@MortezaZareiZakliki](https://github.com/MortezaZareiZakliki)

---

## 📄 لایسنس

این پروژه تحت لایسنس MIT منتشر شده است. برای جزئیات، فایل [LICENSE](LICENSE) را ببینید.
