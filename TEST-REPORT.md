# تقرير الاختبار — Phase 4/5 (جهاز Windows MALAKALLAH، 28-Nov-2026)
البيئة: .NET Core SDK 3.1.426 (C:\Users\malak\.dotnet31) — SQL Server `.\SQLEXPRESS` — قاعدة `13137 Project3Asp` — الموقع على http://localhost:5077 — اختبار آلي بـ Playwright (Edge headless). المستخدمان التجريبيان: admin@articl.test (أدمن مؤقت) و user1@articl.test (مستخدم عادي، كلمته المؤقتة في سكربت الاختبار فقط).

| الميزة | النتيجة |
|---|---|
| Build / Migrations (Identity ثم DBContext) / الجداول الـ11 | نجح |
| Register: حقول فارغة (تحقق من جهة الخادم لصفحات Identity) | نجح |
| Register → رابط التأكيد → تأكيد → Login | نجح |
| إضافة Claim الأدمن بـ SQL ثم دخول لوحة التحكم | نجح |
| Category: إنشاء ×3، قائمة، تعديل، حذف، بحث | نجح |
| Author: قائمة، تعديل (Bio/Twitter/رفع صورة) | نجح |
| Post: إنشاء ×2 مع صورة، قائمة، تفاصيل، تعديل، حذف، بحث | نجح |
| صفحات عامة: / ، بحث، تصفية بالصنف، /Article/{id}، /AllUsers، /AdminIndex، /Privacy | نجح (200) |
| صلاحيات: زائر ← Login، مستخدم عادي ← AccessDenied لـ /Category و/Author، يرى مقالاته فقط | نجح |
| إدخال غير صالح (Category فارغ / Post فارغ / Author FullName فارغ) | لا يُحفظ شيء والصفحة تبقى بلا رسالة خطأ (انظر GUESSES 21) |
| Category بحرف واحد (MinLength 2) | **يُحفظ** — لا فحص ModelState في الـ Controller ولا jQuery validation (سلوك الكورس، GUESSES 21) |
| حفظ صحيح بعد إدخال فارغ في نفس الجلسة | **يفشل حتى إعادة تشغيل التطبيق** (Singleton DbContext، GUESSES 22) |
| تعديل مقالة بدون صورة جديدة | يمسح الصورة القديمة (GUESSES 24) |
