<div align="center" dir="rtl">

# معماری پروژه

**داشبورد پایش تولید کارخانه — ASP.NET Core MVC + SQL Server + jQuery + Chart.js**

</div>


## لایه ها

### 1. Controllers
- **HomeController:** داشبورد + API endpoints (GetDashboardData, GetOeeReport)
- **WorkstationsController:** CRUD ایستگاه های کاری
- **ProductionLogsController:** ثبت و مدیریت لاگ های تولید (با فیلتر)

### 2. Models
- **Workstation:** ایستگاه کاری (Id, Name, Code, HourlyCapacity, Status, CreatedAt)
- **ProductionLog:** لاگ تولید (Id, WorkstationId, LogDate, Shift, ProducedUnits, DefectiveUnits, Notes, CreatedAt)
- **WorkstationStatus:** enum (Active, Maintenance, Offline)

### 3. ViewModels
- **ProductionLogListViewModel:** برای صفحه ی لیست (با فیلتر و summary)
- **ProductionLogCreateViewModel:** برای فرم ثبت

### 4. Data
- **AppDbContext:** DbSet ها + تنظیمات رابطه + seed data

### 5. Views
- **Home/Index:** داشبورد
- **Home/OeeReport:** گزارش OEE
- **Workstations/:** Index, Create, Edit, Details, Delete
- **ProductionLogs/:** Index, Create, Delete

## جریان داده

    Browser → Controller → AppDbContext → SQL Server
                ↓
            View (Razor)
                ↓
            HTML/CSS/JS → Browser

## تصمیمات معماری

- **Async/Await:** تمام عملیات I/O async (بهبود مقیاس پذیری).
- **DI:** `AppDbContext` به‌صورت `Scoped` تزریق می شود.
- **Computed Properties:** `[NotMapped]` برای `GoodUnits`, `DefectRate`, `ShiftName`.
- **Seed Data:** مقادیر ثابت (نه `DateTime.Now`) برای جلوگیری از خطای migration.
- **Client-side formatting:** `DateTime.ToString()` در حافظه (نه در SQL) برای جلوگیری از خطای EF Core.