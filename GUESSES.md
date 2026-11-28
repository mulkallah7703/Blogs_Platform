# GUESSES.md — ما لم يتضح من الفيديو (Phase 1)

| # | الفيديو | الدقيقة (تقريبًا) | الشيء | السبب / التخمين |
|---|---|---|---|---|
| 1 | 004–005 | 02:30 | اسم المشروع التجريبي | النص الصوتي ينطق "ISP.NET Demo"؛ الشاشة (OCR فيديو 021) تؤكد `AspDotNetDemo`. **مؤكد من الشاشة**. |
| 2 | 077 | 02:10 | اسم الحل في مقالاتي | الشاشة تُظهر `ArticlProject` (بدون حرف e) و`ArticlProject.Core` — يُنسخ كما هو (R2). |
| 3 | 103 | 00:20 | Connection string القاعدة | الكورس: `Server=.\SQLEXPRESS;Database=ArticlProjectDB;T…` (النص مقطوع في الشاشة؛ المتوقع `Trusted_Connection=True;`). يُستبدل اسم القاعدة بـ `13137 Project3Asp` حسب طلب المستخدم. |
| 4 | 009 / 007 / 005 | — | محتوى `_ViewImports` وملفات القالب الافتراضية | المدرب يشرحها بالكلام ولا يعرض النص كاملًا؛ يُستخدم محتوى قالب VS 2019 / .NET Core 3.1 الافتراضي. |
| 5 | 017 | 02:30 | اسم مفتاح appsettings (عنوان About) | غير واضح من النص (يُقرأ "Hello from Settings"/"About Page Title")؛ يُثبَّت من OCR 017. |
| 6 | 037, 090–092 | — | إصدار حزم EF Core | الصوت يذكر 5.0.17 ثم 6.0.8 (شاشة)؛ المستودع المرجعي يستعمل 3.1.25 (متوافق مع .NET Core 3.1/Identity). يُحسم بلقطة 092. |

| 7 | 077–147 | — | النصوص العربية على الشاشة (Display Name، ErrorMessage، عناوين الصفحات) | محرك OCR المتاح لا يقرأ العربية؛ تُقرأ من لقطات الفيديو عند التنفيذ، مع مطابقة مستودع المدرب `reference/instructor_repo` (مرجع فقط). |
| 8 | 115 | 03:30 | `public Category CategoryId` في AuthorPost | خطأ مطبعي ظاهر في الفيديو أثناء الكتابة؛ النسخة النهائية `public Category Category`. |
| 9 | 103 vs repo | 00:20 | اسم قاعدة البيانات في الكورس | الفيديو: `ArticlProjectDB`؛ المستودع النهائي: `DBArtical`. كلاهما يُستبدل بـ `13137 Project3Asp` (طلب المستخدم). |
| 10 | 147 | — | هل يُستعمل مستودع المدرب GitHub | يُستعمل للتحقق فقط ما لم يأذن المستخدم بغير ذلك. |
| 11 | 077 | 01:00 | قالب مشروع الويب | التنفيذ الأول استخدم قالب MVC خطأً؛ صُحّح إلى "ASP.NET Core Web App" (Razor Pages) + Individual Accounts. الدليل: بنية المستودع، `UseExceptionHandler("/Error")`، وOCR 090 لا يُظهر إلا `AddRazorPages` قبل الفيديو 095. |
| 12 | 078 | — | ملفات التصميم (wwwroot: css, js, fonts, img, bootstrap) | ملف التصميم الذي وزّعه المدرب غير متاح خارج الفيديو؛ نُسخ wwwroot من مستودع المدرب كما هو. |
| 13 | 078–142 | — | الحالات الوسيطة للملفات | كل مجموعة فيديوهات أُضيفت بالنسخة النهائية للملف (المطابقة للفيديو ≈86% في مقارنة OCR بالمستودع)، فالـ commits الوسيطة تقريبية وليست لقطة حرفية لكل دقيقة. استثناء: Register بدون إنشاء Author حتى مجموعة 102–113، و`_LayoutAdmin` أُضيف مع مجموعة Author لأنه يعتمد على `IDataHelper<Author>`. |
| 14 | 095 → 122 | — | التوجيه (Routing) | 095: `services.AddMvc(op => op.EnableEndpointRouting = false)` + `app.UseMvcWithDefaultRoute()`؛ 122: استُبدلت بـ `AddControllersWithViews()` + `MapControllerRoute` كما في المستودع. نُفّذ الاثنان بالترتيب. |
| 15 | 092–093 | — | Connection string داخل `DBContext.OnConfiguring` | الكورس/المستودع: `.//SQLServer` و`DBArtical`؛ استُبدل بـ `Server=.\SQLEXPRESS;Database=13137 Project3Asp;Trusted_Connection=True;MultipleActiveResultSets=true` في المكانين (قرار المستخدم 1). |
| 16 | 093–114 | — | أسماء الـ Migrations | مطابقة للمستودع: `AddCategoryTable`، `AddAuthor`، `AddAurhorTable` (الخطأ المطبعي محفوظ). Migration `AddUserDemo` عند المدرب (جدول تجريبي حُذف في AddAuthor، يظهر حذفه فقط في OCR 105) لم يُعرض في الفيديوهات فلم يُنشأ. تواريخ الملفات من جهازنا (2026) لا 2022. |
| 17 | 087 | — | EmailSender | بيانات SMTP تُركت فارغة `""` (قرار المستخدم 4)؛ التسجيل في Startup معلّق كما في الكورس، فيعمل مُرسِل Identity الافتراضي ويظهر رابط التأكيد في صفحة RegisterConfirmation. |
| 18 | 089 | 07:30 | إنشاء الأدمن | المدرب يقول إن الأدمن واحد ويُضاف من قاعدة البيانات (Claim "Admin"). قيم الأدمن المؤقتة وسكربت SQL في README (قرار المستخدم 6). |
| 19 | 083 | — | حزمة `Microsoft.VisualStudio.Web.CodeGeneration.Design` 3.1.5 | تُضاف تلقائيًا عند Scaffold Identity في VS؛ أُضيفت يدويًا بنفس الإصدار. |
| 20 | — | — | ترتيب الـ using | VS رتّبها في المستودع؛ ملفات القالب عندنا بترتيب القالب الأصلي (لا أثر وظيفي). |
