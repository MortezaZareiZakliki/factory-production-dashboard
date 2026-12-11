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

- **مدیریت ایستگاه های کاری** (CRUD کامل با احراز هویت)
- **ثبت تولید و ضایعات** روزانه/شیفتی
- **داشبورد لحظه ای** با نمودار و auto-refresh
- **گزارش OEE** (Overall Equipment Effectiveness)
- **فیلترهای پیشرفته** بر اساس ایستگاه و تاریخ
- **پیش بینی هوش مصنوعی** (نرخ ضایعات و تشخیص ناهنجاری)
- **احراز هویت و کنترل دسترسی** (ASP.NET Core Identity)

---

## اکوسیستم هوش مصنوعی

این پروژه به عنوان **بخش رابط کاربری و مدیریت داده** یک اکوسیستم بزرگ تر عمل می کند. سرویس هوش مصنوعی به صورت یک **میکروسرویس جداگانه** با Python و FastAPI توسعه یافته است:

- **Repository:** [factory-ai-service](https://github.com/MortezaZareiZakliki/factory-ai-service)
- **Stack:** Python 3.12 · FastAPI · scikit-learn · SQL Server
- **قابلیت ها:**
  - پیش بینی نرخ ضایعات بر اساس پارامترهای فرآیندی (دما، فشار، زمان اختلاط و...)
  - تشخیص ناهنجاری (Anomaly Detection) در بچ های تولیدی

### معماری ارتباط

	ASP.NET Core (Dashboard) → HTTP/JSON → FastAPI (AI Service)
	↓						↓
	SQL Server				scikit-learn Models


داشبورد داده های تولید را در SQL Server ذخیره می کند و در لحظه ی نیاز، آن ها را از طریق API به سرویس FastAPI می فرستد تا نتیجه ی پیش بینی را دریافت و نمایش دهد.

---

## احراز هویت و کنترل دسترسی

پروژه از ASP.NET Core Identity برای مدیریت کاربران و نقش ها استفاده می کند:

- **ثبت نام و ورود:** کاربران می توانند ثبت نام کنند و وارد سیستم شوند
- **نقش ها (Roles):** دسترسی کامل به ویرایش و حذف ایستگاه ها Admin نقش دارد.
- **محافظت از صفحات:** تمام صفحات CRUD و داشبورد با [Authorize] محافظت شده اند.

**نکته:** برای تست، می توانید از کاربر ادمین پیش فرض استفاده کنید (در SeedData تعریف شده است).
 
---

## 🛠️ فناوری ها

| لایه | فناوری |
| :--- | :--- |
| **Backend** | ASP.NET Core MVC (.NET 10) |
| **ORM** | Entity Framework Core 10 |
| **Database** | SQL Server (LocalDB) |
| **Frontend** | Razor Views, Bootstrap 5, jQuery |
| **Charts** | Chart.js 4 |
| **AI Service** | Python 3.12, FastAPI, scikit-learn |
| **Authentication** | ASP.NET Core Identity (Cookie-based) |
| **HTTP Client** | `IHttpClientFactory` (Resilient) |
| **Architecture** | MVC, Repository Pattern (via EF Core), Dependency Injection |

---

## 🏗️ معماری
	FactoryDashboard.Web/
	├── Controllers/          # HomeController, WorkstationsController, ProductionLogsController
	├── Models/               # Workstation, ProductionLog, WorkstationStatus (enum), WorkstationTranslation
	├── ViewModels/           # ProductionLogListViewModel, ProductionLogCreateViewModel, WorkstationCreateViewModel
	├── Services/			  # AiServiceClient, IAiServiceClient
	├── Data/                 # AppDbContext (EF Core), SeedData, DbSeeder
	├── Views/                # Razor Views (Home, Workstations, ProductionLogs)
	├── wwwroot/              # CSS, JS (dashboard.js), lib
	└── Program.cs            # DI, DbContext registration, HttpClient registration, Identity

### نکات معماری:

- **Dependency Injection:** `AppDbContext` و `IAiServiceClient` و `Identity` به صورت `Scoped` تزریق می شود.
- **Async/Await:** تمام عملیات دیتابیس async هستند.
- **Graceful Degradation:** در صورت قطعی سرویس AI، داشبورد کرش نمی کند و پیام خطا نمایش می دهد.
- **Computed Properties:** `GoodUnits`, `DefectRate`, `ShiftName` در `ProductionLog` (با `[NotMapped]`).
- **Data Annotations:** اعتبارسنجی در مدل ها (`[Required]`, `[Range]`, `[StringLength]`).
- **Seed Data:** داده های اولیه با `HasData` (مقادیر ثابت).

---

## 🚀 اجرا

### پیش نیاز ها

- .NET 10 SDK
- SQL Server (LocalDB) یا SQL Server Express
- Visual Studio 2022 (یا VS Code + CLI)
- Python 3.12 (برای اجرای سرویس AI)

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

## نکته
نکته: برای فعال سازی قابلیت های هوش مصنوعی، سرویس factory-ai-service را نیز در پورت 8000 اجرا کنید.
در غیر این صورت، داشبورد همچنان کار می کند اما کارت های AI پیام «سرویس در دسترس نیست» نشان می دهند.

---

## 📊 صفحات اصلی

| مسیر | توضیح |
| :--- | :--- |
| `/` | داشبورد اصلی (کارت های خلاصه، نمودار ۷ روز اخیر، نمودار ایستگاه ها، کارت های AI) |
| `/Workstations` | مدیریت ایستگاه های کاری (CRUD) |
| `/ProductionLogs` | ثبت و مدیریت لاگ های تولید (با فیلتر) |
| `/Home/OeeReport` | گزارش OEE با فیلتر تاریخ |
| `/Identity/Account/Login` | صفحه‌ی ورود |
| `/Identity/Account/Register` | صفحه‌ی ثبت نام |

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

### 4. هوش مصنوعی (AI) 

- پیش‌ ینی نرخ ضایعات: بر اساس پارامترهای فرآیندی (دما، فشار، زمان اختلاط، حجم بچ)

- تشخیص ناهنجاری: شناسایی بچ های تولیدی با شرایط غیرعادی
- پیش بینی قبل از ثبت: اپراتور می تواند قبل از ذخیره ی نهایی، نتیجه ی پیش بینی را ببیند
- Graceful Degradation: در صورت قطعی سرویس AI، داشبورد به کار خود ادامه می دهد

### 5. احراز هویت و کنترل دسترسی

- ثبت نام و ورود با ASP.NET Core Identity
- نقش `Admin` با دسترسی کامل به حذف و ویرایش 
- محافظت از تمام صفحات با `[Authorize]`

### 6. چندزبانه (Localization)

- پشتیبانی از فارسی و انگلیسی با تغییر خودکار RTL/LTR
- تاریخ شمسی و میلادی
- ذخیره‌ی زبان انتخابی در Cookie

---

## 📸 اسکرین شات

![Dashboard](docs/screenshots/dashboard.jpg)
![OEE Report](docs/screenshots/oee.jpg)
![AI Prediction](docs/screenshots/ai-prediction-anomaly.jpg)

---

## 🧪 تست

> **توجه:** تست های خودکار هنوز اضافه نشده اند. در نسخه های بعدی، `xUnit` برای تست سرویس ها و کنترلرها اضافه می شود.

---

## 🗺️ نقشه ی راه آینده

- [ ] افزودن **تست های واحد** (xUnit)
- [ ] **Docker** کردن پروژه
- [ ] افزودن **گزارش های PDF** (QuestPDF)
- [ ] **API** جداگانه برای موبایل
- [ ] **Background Service** برای محاسبه ی خودکار OEE
- [ ] **CI/CD Pipeline** CI/CD Pipeline

---

## 👤 نویسنده

**مرتضی زارعی زکلیکی**

- GitHub: [@MortezaZareiZakliki](https://github.com/MortezaZareiZakliki)

---

## 📄 لایسنس

این پروژه تحت لایسنس MIT منتشر شده است. برای جزئیات، فایل [LICENSE](LICENSE) را ببینید.
