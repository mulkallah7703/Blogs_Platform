# مقالاتي — ArticlProject (ASP.NET Core 3.1)

مشروع «مقالاتي» مبني حرفيًا حسب فيديوهات الدورة 076–147 (قائمة YouTube: PLhiFu-f80eo8dnOxALGCclPan-QdUa0Ob).
كل ما لم يتضح من الفيديو مسجّل في `GUESSES.md` مع رقم الفيديو والسبب.

## المتطلبات (على جهاز Windows)
- Visual Studio 2019 (أو 2022) مع ASP.NET and web development
- .NET Core 3.1 SDK (الملف `global.json` يثبّت 3.1.x — احذفه إن كان عندك SDK 3.1 بإصدار مختلف ولم يفتح الحل)
- SQL Server Express (الاسم `.\SQLEXPRESS`) وقاعدة بيانات فارغة اسمها **`13137 Project3Asp`**

## بنية الحل
| المشروع | المحتوى |
|---|---|
| `ArticlProject.Core` | الجداول: `Category`, `Author`, `AuthorPost` |
| `ArticlProject.Data` | `IDataHelper<Table>`، `SqlServerEF/DBContext`، `CategoryEntity`، `AuthorEntity`، `AuthorPostEntity`، Migrations |
| `ArticlProject` | الموقع: Razor Pages (Index, Article, AllUsers, AdminIndex) + MVC Controllers (Category, Author, Post) + Identity |
| `ArticlProject.Test` | مشروع اختبار MSTest كما في الكورس |

## تغيير الاتصال بقاعدة البيانات (مكانان فقط)
1. `ArticlProject/appsettings.json` → `ConnectionStrings:DefaultConnection` (جداول Identity)
2. `ArticlProject.Data/SqlServerEF/DBContext.cs` → `OnConfiguring` (جداول المقالات)

القيمة الحالية في الاثنين:
```
Server=.\SQLEXPRESS;Database=13137 Project3Asp;Trusted_Connection=True;MultipleActiveResultSets=true
```

## إنشاء الجداول (Package Manager Console في Visual Studio)
1. افتح `ArticlProject.sln` واجعل `ArticlProject` هو Startup Project.
2. جداول Identity — اختر Default project = **ArticlProject**:
   ```
   Update-Database -Context ApplicationDbContext
   ```
3. جداول المقالات — اختر Default project = **ArticlProject.Data**:
   ```
   Update-Database -Context DBContext
   ```
   (الـ Migrations: `AddCategoryTable` ثم `AddAuthor` ثم `AddAurhorTable` — الأسماء كما عند المدرب.)

## إنشاء الأدمن (كما في فيديو 089: الأدمن يُضاف من قاعدة البيانات)
قيم مؤقتة — **غيّر كلمة المرور بعد أول دخول**:
قيم مؤقتة:
- كلمة المرور المؤقتة: متوفرة عند صاحب المشروع (غيّرها بعد أول دخول)

الخطوات:
1. شغّل الموقع (F5) واضغط «اشتراك» وسجّل بالقيم أعلاه.
2. في صفحة تأكيد التسجيل اضغط رابط التأكيد (لا يوجد مرسل إيميل مفعّل، فالرابط يظهر في الصفحة).
3. نفّذ في SQL Server Management Studio:
   ```sql
   USE [13137 Project3Asp];
   INSERT INTO AspNetUserClaims (UserId, ClaimType, ClaimValue)
   SELECT Id, 'Admin', 'Admin' FROM AspNetUsers WHERE Email = 'admin@articl.test';
   ```
4. سجّل خروج ثم دخول، وستظهر لوحة التحكم (`/AdminIndex`).

## الإيميل
`Code/EmailSender.cs` موجود وبيانات SMTP فارغة، وتسجيله في `Startup.cs` معلّق (`//services.AddSingleton<IEmailSender, EmailSender>();`) كما في الكورس.

## الصفحات
- `/` الرئيسية: الأصناف، البحث، آخر المقالات، «تحميل المزيد»
- `/Article/{id}` تفاصيل مقالة — `/AllUsers` الناشرون
- `/AdminIndex` لوحة التحكم (إحصائيات) — `/Category` الأصناف (Admin) — `/Author` المستخدمون (Admin) — `/Post` المقالات
- `/Identity/Account/Login` و`Register` بالعربي (RTL)

## ملاحظات
- لا توجد إضافات خارج الفيديوهات. الأخطاء المطبعية للمدرب محفوظة (`ArticlProject`، `AddAurhorTable`، `Facbook` ...).
- ملفات التصميم في `wwwroot` مأخوذة من مستودع المدرب لأن ملف التصميم غير متاح خارج الفيديو (GUESSES #12).

## طريقة التشغيل
**الأسهل (بدون Visual Studio):**
1. تأكد أن SQL Server Express (`.\SQLEXPRESS`) يعمل، وأن قاعدة `13137 Project3Asp` موجودة وفيها الجداول (مطبّقة مسبقًا، ويمكن استعادتها من `13137_Project3Asp.bak`).
2. انقر مرتين على **`RUN.bat`** في مجلد المشروع. يشغّل الموقع بـ .NET Core 3.1 SDK المثبّت للمستخدم في `C:\Users\malak\.dotnet31` ثم يفتح المتصفح على:
   **http://localhost:5077**
3. لإيقاف الموقع أغلق نافذة الـ CMD (أو اضغط Ctrl+C).
- بديل: `run.ps1` (كليك يمين ← Run with PowerShell).
- إذا كان المسار مختلفًا على جهاز آخر، عدّل السطر `DOTNET_ROOT` داخل `RUN.bat`.

**للفتح داخل Visual Studio:** يحتاج .NET Core 3.1 SDK مثبّتًا على مستوى الجهاز (بصلاحيات مدير) من https://dotnet.microsoft.com/download/dotnet/3.1 ثم افتح `ArticlProject.sln` واجعل `ArticlProject` هو Startup Project واضغط F5.

**الدخول كأدمن:** الحساب `admin@articl.test` موجود مسبقًا في القاعدة (كلمة المرور المؤقتة متوفرة عند صاحب المشروع — غيّرها بعد أول دخول).
