# شرح مختصر للمناقشة — مشروع مقالاتي

**الفكرة:** موقع لنشر المقالات بالعربي. الزائر يتصفح المقالات حسب الصنف ويبحث فيها، والمستخدم المسجّل يكتب مقالاته ويعدّل ملفه، والأدمن يدير الأصناف والمستخدمين وكل المقالات ويرى إحصائيات.

**التقنيات:** ASP.NET Core 3.1، Razor Pages للواجهة العامة، MVC Controllers للوحة التحكم، Entity Framework Core 3.1 مع SQL Server، ASP.NET Core Identity لتسجيل الدخول، Bootstrap بتصميم RTL.

**التقسيم إلى طبقات (3 مشاريع):**
1. `Core`: الكلاسات (الجداول) `Category`, `Author`, `AuthorPost` مع Data Annotations للتحقق ورسائل عربية.
2. `Data`: واجهة عامة `IDataHelper<Table>` فيها (GetAllData, GetDataByUser, Search, Find, Add, Edit, Delete)، وتنفيذها بـ EF Core في `CategoryEntity`, `AuthorEntity`, `AuthorPostEntity` عبر `DBContext`. هذا هو Repository Pattern: الواجهة لا تعرف نوع قاعدة البيانات.
3. الموقع: يحقن `IDataHelper<...>` في الـ Controllers والصفحات عن طريق Dependency Injection (`AddSingleton` في Startup).

**العلاقات:** صنف واحد ← عدة مقالات، كاتب واحد ← عدة مقالات (`AuthorPost` فيه `CategoryId` و`AuthorId`).

**الصلاحيات:** Policies اسمها `User` و`Admin` مبنية على Claims. عند التسجيل يُعطى المستخدم Claim `User` ويُنشأ له سجل في جدول `Author`. الأدمن يُضاف بإضافة Claim `Admin` من قاعدة البيانات. الصفحات محمية بـ `[Authorize("Admin")]` أو `[Authorize]`.

**ميزات:** رفع الصور (`FilesHelper` داخل `wwwroot/Images`)، البحث، الترقيم (Paging)، لوحة تحكم بإحصائيات (كل المقالات، مقالات الشهر الماضي، هذه السنة)، صفحات Identity معرّبة.

**Migrations:** قاعدة واحدة `13137 Project3Asp` فيها جداول Identity (ApplicationDbContext) وجداول المقالات (DBContext).

**أسئلة متوقعة:**
- لماذا IDataHelper؟ لفصل منطق البيانات عن الواجهة وسهولة تغيير قاعدة البيانات.
- ما الفرق بين Razor Pages وMVC هنا؟ الصفحات العامة Razor Pages، ولوحة التحكم Controllers + Views، ويعملان معًا بـ `MapRazorPages` و`MapControllerRoute`.
- ما فائدة Claims/Policy؟ تحديد من يدخل لوحة التحكم بدون أدوار معقدة.
