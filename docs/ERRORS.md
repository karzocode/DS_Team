# قائمة الأخطاء — Cinema Ticket Booking System (DSA Project)

مراجعة كاملة لكل ملفات المشروع بتاريخ 2026-12-04، على الفرع `arena/1fdd0854-ds-team` (من `b3a1fc8`).

طريقة الترقيم: `E-xx` = خطأ مؤكد (يمنع البناء أو يضرب وقت التشغيل أو سلوك غلط)، `W-xx` = تحذير/مشكلة جودة، `M-xx` = ملف ناقص أو مرجع مفقود.

> ملاحظة على التقسيم: **E-09, E-10, E-18** مش أخطاء compile حقيقية — حطيتهم في القسم الأول لقربهم الموضوعي من الملفات المكسورة، وكلهم موضّح داخل بندهم إنهم «مش خطأ compile».

> ملاحظة منهجية: مفيش `msbuild`/`mono` في بيئة المراجعة، فالتحقق تم بقراءة الكود + مطابقة كل حدث في `.Designer.cs` بالـ handler بتاعه، ومطابقة كل مفتاح `resources.GetObject(...)` بالـ `.resx`، ومطابقة كل عضو مستخدم في الكود بأعضائه المعرّفة. أي حكم «compile error» مبني على هذه المطابقة.

---

## أولاً: أخطاء تمنع البناء (Compile errors) — لازم تتصلّح الأول

### E-01 — `Services/SeatService.cs`: مساحة الأسماء غلط + الكلاس مش `static`
**السطر:** 6 و 8
```csharp
namespace DSA_project          // ← حرف p صغير
{
    public class SeatService    // ← المفروض static
```
**المشكلة:** كل باقي المشروع في `DSA_Project` (P كبيرة)، فكل استخدام لـ `SeatService` من `MovieService.cs:46` و `BookingService.cs:23` و `BookingService.cs:47` هيدّي:
`CS0246: The type or namespace name 'SeatService' could not be found`.
وكمان الكلاس بيتنادى عليه بطريقة static (`SeatService.AddMovie(...)`) وهو معرّف كلاس عادي مع دوال instance → `CS0120`.
**الحل:** `namespace DSA_Project` + `public static class SeatService` + كل الدوال `static`، والحقل `seatMaps` يبقى `private static readonly`.

### E-02 — `Services/SeatService.cs` + `Services/BookingService.cs`: توقيع الدوال مش متوافق
الكود بيستخدم `SeatService` بمدخل `Movie`:
```csharp
SeatService.AddMovie(movie);                       // MovieService.cs:46
SeatService.AreSeatsAvailable(movie, seatNames);   // BookingService.cs:23
SeatService.BookSeats(movie, confirmedBooking.Seats); // BookingService.cs:47
```
لكن المتاح فعلاً هو `AddMovie(string movieId)` / `AreSeatsAvailable(string movieId, string seatNames)`.
`Movie` مش بيتحوّل لـ `string` ضمنياً → `CS1503: cannot convert from 'DSA_Project.Movie' to 'string'` في 3 مواضع.
**الحل:** إما تضيف overloads بتاخد `Movie` (والأفضل: `string movie.Id`)، أو تغيّر النداءات لـ `SeatService.AddMovie(movie.Id)` … إلخ.

### E-03 — `Models/Movie.cs` ناقص خصائص مستخدمة في 5 ملفات
```csharp
public class Movie   // فيه: Id, Title, Genre, Duration, Rating, Description, ShowTime, Price, Showtime
```
مستخدم في المشروع: `movie.TicketPrice` (MovieService.cs:36, AdminMovieManagement.cs:67+95, SearchMovieForm.cs:69, BookingService.cs:38) و `movie.Showtimes` (MovieService.cs:37, AdminMovieManagement.cs:67, BookingHistory.cs:100, TicketService.cs:14).
مفيش `TicketPrice` ولا `Showtimes` → `CS1061` في كل المواضع دي.
**الحل:** ضيف
```csharp
public string Showtimes { get; set; }
public decimal TicketPrice { get; set; }
```
وشيل/وحّد `Price` و `ShowTime` (دول مش مستخدمين خالص — ازدواجية مضلّلة، شوف W-06).

### E-04 — `Models/Booking.cs` فاضي تماماً، و4 ملفات بتستخدم أعضاؤه
`BookingService.cs` بيبني `Booking` بـ `Id, Customer, Movie, Seats, SeatCount, TotalPrice, BookingDate`، و`BookingHistory.cs` و `TicketService.cs` بيقروا نفس الأعضاء. الكلاس دلوقتي `// TODO` بس → `CS0117` في كل المواضع.
**الحل:** عرّف على الأقل:
```csharp
public string Id { get; set; }
public string Customer { get; set; }
public Movie Movie { get; set; }
public string Seats { get; set; }
public int SeatCount { get; set; }
public decimal TotalPrice { get; set; }
public DateTime BookingDate { get; set; }
```

### E-05 — `MovieDetailsForm.cs` بيستخدم أسماء كونترولز مش موجودة
الكود (سطر 26–45) بيستخدم: `movieTitle`, `movieInfo`, `movieDescription`, `movieShowTime`.
الـ Designer معرّف: `lblShowTime`, `lblDescription`, `lblInfo`, `label1` (ومفيش أي `movieTitle`/`movieInfo`/…).
→ 4 × `CS0103: The name 'movieTitle' does not exist in the current context` (ونفس الحكاية لـ `movieInfo`, `movieDescription`, `movieShowTime`).
كمان `movie.Price` (سطر 39) مش موجود في الموديل (شوف E-03).
**الحل:**
| في الكود | الصح |
|---|---|
| `movieTitle` | `label1` (أو أعِد تسمية الـ label في الـ Designer لـ `movieTitle`) |
| `movieInfo` | `lblInfo` |
| `movieDescription` | `lblDescription` |
| `movieShowTime` | `lblShowTime` |
والأفضل تعيد تسمية الـ labels في الـ Designer لأسماء معبّرة بدل `label1`.

### E-06 — `Welcome.cs`: `originalSize` و `originalLocation` مش معرّفين
`Welcome.cs:28-38` بيستخدم `originalSize` و `originalLocation` في `MouseEnter`/`MouseLeave`، ومفيش حقول بالاسم ده في الكلاس (الـ `Login.cs` عاملها صح). → `CS0103` × 4.
**الحل:** زي `Login.cs`:
```csharp
private Size originalSize;
private Point originalLocation;
// في Welcome_Load:
originalSize = pictureBox1.Size;
originalLocation = pictureBox1.Location;
```
(وخد بالك: `MouseLeave` بيرجّع `Location` بس الـ `MouseEnter` مش بيغيّرها — سلوك غير متسق، شوف W-09.)

### E-07 — `DataStructures/SeatArray.cs`: BOM متكرر جوه الملف + using غريب
الملف فيه `\uFEFF` في **آخر** الملف بعد قوس الإغلاق (المكان الغلط لعلامة BOM) — ده بيولّد `CS1056: Unexpected character '﻿'` في بعض إصدارات الـ compiler / وبيظهر كـ "invisible character" في Visual Studio. وفي نفس الملف:
```csharp
using System.Security.Cryptography.X509Certificates;   // مفيش أي استخدام ليه
```
**الحل:** احذف الـ BOM الزايد من آخر الملف (اتأكد إن الترميز UTF-8 **with BOM** في أول الملف بس)، واحذف الـ using.

### E-08 — `Forms/MyBookingForm.cs`: BOM متكرر جوه الملف
`\uFEFF` موجود عند آخر بايت في الملف (بعد `}`). نفس مشكلة E-07.
**الحل:** احذفه (وخلي BOM في أول الملف فقط، أو شيله من الأول والآخر وخلّي الملف UTF-8 عادي).

### E-09 — `SearchMovieForm.cs`: ربط الأحداث من الـ constructor (نمط مكرر/هشّ)
```csharp
public SearchMovieForm()
{
    InitializeComponent();
    picSearch.Click += picSearch_Click;          // ← مش مربوط في الـ Designer، فمفيش تكرار دلوقتي
    dgvMovies.CellDoubleClick += dgvMovies_CellDoubleClick;
}
```
`picSearch.Click` مش مربوط في الـ Designer (سطر 66–78 في `SearchMovieForm.Designer.cs` مفيهوش `Click`)، فالسطر ده **مش خطأ compile** لكنه نمط خطر: أي حد يضيف الربط في الـ Designer بعد كده هيبقى الحدث مربوط مرتين والـ handler هيشتغل مرتين. (الـ `CellDoubleClick` برضه مربوط في الكود مش في الـ Designer — نمط مش متسق.)
**الحل:** انقل الربطين للـ Designer (`SearchMovieForm.Designer.cs`) زي باقي الفورمات، وشيلهم من الـ constructor.

### E-10 — (ملاحظة كود) `Services/SeatService.cs`: شرط مكرر/مش منطقي في `TryGetPosition`
```csharp
if (seatName.Length < 2 || seatName.Length > 2)   // = Length != 2
```
مش خطأ compile، لكنه كود مش واضح ومكرر (نفس المنطق مكتوب صح في `SeatSelection.cs:254`). → يستخدم `!= 2`.

---

## ثانياً: أخطاء وقت التشغيل (Runtime) — البناء بينجح والتطبيق بيقع أو بيعمل غلط

### E-11 — منطق الحجز كله مفصول عن الواجهة (أهم عيب وظيفي في المشروع)
`SeatSelection.picCheckout_Click` بيعمل:
```csharp
MyBookingForm bookingForm = new MyBookingForm();   // ← كونستركتر فاضي: كل حاجة "" و 0
bookingForm.ShowDialog();
```
فالشاشة بتفتح وفيها `Movie=""`, `ShowTime=""`, `Seats=""`, `Tickets=0`, `TotalPrice=0`, و`canConfirm=false` → زر التأكيد **معطّل دايماً** ومفيش أي طريقة تكمل الحجز.
و`BookingService.Confirm(...)` **مش بينادى عليه من أي مكان في المشروع** (تأكدت بالبحث) → ولا حجز بيتسجل، ولا `UndoStack`/`SeatService` بيتحدّثوا، ولا تذكرة بتطلع.
**الحل:** في `picCheckout_Click`:
```csharp
string seats = string.Join(", ", selectedSeatNames);
var booking = BookingService.Confirm(MovieService.SelectedMovie, seats, selectedSeatNames.Count);
using (var f = new MyBookingForm(booking.Movie.Title, booking.Movie.Showtimes, booking.Seats, booking.SeatCount, booking.Movie.TicketPrice))
    f.ShowDialog();
```
وبعد نجاح الحجز: `SelectedMovie = null` واقفل الشاشة.

### E-12 — `MovieDetailsForm` بيتبني بالكونستركتر الفاضي بعد ما `SelectedMovie` اتحط
`SearchMovieForm.cs:100-102`:
```csharp
MovieService.SelectedMovie = movie;
using (MovieDetailsForm details = new MovieDetailsForm())   // ← كونستركتر فاضي، movie = null
    details.ShowDialog(this);
```
النتيجة: شاشة التفاصيل بتفتح بـ "Movie not found" دايماً، و`picChooseSeats` بيعمل `return` فمش هتوصل لاختيار الكراسي من هنا خالص.
**الحل:** `new MovieDetailsForm(movie)`.

### E-13 — `SeatSelection` مش بيقرأ الأفلام المباعة فعلاً (بيعيد تثبيت 5 مقاعد ثابتة)
`GenerateSeats()` (سطر 50–55) بيعمل hard-code لـ `A3, A4, B5, C2, D6` في **كل فيلم وكل مرة**، ومش بيسأل `SeatService`/`SeatArray` خالص. يعني:
- نفس المقاعد بتبان محجوزة لأي فيلم (حتى لو مش متحجزة).
- الحجوزات الحقيقية اللي بتتعمل في `SeatService` مش بتظهر هنا.
- لو المستخدم حجز A1 قبل كده، الشاشة هتعرضه متاح تاني.
**الحل:** خزّن حالة كل فيلم في `SeatService` (أو `SeatArray`) واقرأها في `GenerateSeats`:
```csharp
for (...) if (SeatService.IsBooked(MovieService.SelectedMovie.Id, name)) seatMap[r,c] = 1;
```
وشيل الـ hard-code.

### E-14 — `SeatService` بيستخدم `movieId` كأنه اسم الفيلم
```csharp
if (movieId == "Interstellar") { /* pre-booked */ }
```
لكن `MovieService.Register` بينادي `SeatService.AddMovie(movie)` والـ id الحقيقي `MOV001`. فحتى لو صلّحنا E-01/E-02، الـ pre-booked هتتحسب غلط أو مش هتتحسب. الأفضل تخزين حالة المقاعد لكل `movie.Id` وتشيل الشرط ده.

### E-15 — `DataStructures/SeatArray.cs`: مفيش تهيئة + كود ميت
```csharp
public static byte GetStatus(string movied, int row, int column)
{
    return movieSeats[movied][row, column];   // KeyNotFoundException لو الفيلم مش موجود
}
```
- `movieSeats` dictionary ثابت فاضي، ومفيش أي كود في المشروع بيضيف فيه (تأكدت: `SeatArray.` مش مستخدم في أي مكان).
- مفيش تحقق من حدود `row/column` → `IndexOutOfRangeException`.
- الاسم `movied` فيه typo.
**الحل:** إما تحذف `SeatArray.cs` وتستخدم `SeatService` بس (فيها نفس الوظيفة — تكرار/ازدواجية، شوف W-01)، أو تدمجها في `SeatService` مع `TryGetValue` وتحقق حدود.

### E-16 — `SeatSelection` / `MyBookingForm` / `MovieDetailsForm` / `BookingHistory` بيعملوا `Close()` وهما مش `ShowDialog`
`BookingHistory.picBack_Click` بيعمل:
```csharp
Form nextForm = customerView ? (Form)new Home() : new AdminDashboard();
nextForm.Show();
Close();
```
ده مظبوط. لكن `MovieDetailsForm.picBack_Click` بيعمل `this.Close()` وبعدها `SearchMovieForm` بيكمل الشغل (Because OpenForm)، و`SeatSelection.picBack_Click` بيعمل `Close()` بينما الشاشة دي بتفتح بـ `Show()` من `MovieDetailsForm` (سطر 56) — فلو المستخدم رجع من اختيار الكراسي، شاشة التفاصيل مخفية (`Hide()`) ومش هترجع تظهر → المستخدم بيتعلق في شاشة مقفولة. (شوف W-04 للتفاصيل.)

### E-17 — الحلقات المفتوحة على الشاشة الرئيسية والـ Admin Dashboard
`Home.cs` و `AdminDashboard.cs` كل الـ event handlers فيهم `// TODO` فاضية. النتيجة عند التشغيل:
- تسجيل دخول ناجح → `Home` أو `AdminDashboard` بيظهر، وكل الأزرار (Search / My Bookings / Logout / Movie Management / Booking History) **مش بتعمل حاجة**.
- لو المشروع دخل بيه المستخدم، السلسلة بتقف عند الشاشة دي تماماً.
**الحل:** الربط المطلوب (نفس النمط الموجود في باقي الفورمات):
```csharp
// Home
picSearchMovies_Click → new SearchMovieForm().Show(); Hide();
picMyBookings_Click   → new BookingHistory(true).Show(); Hide();
picLogout_Click       → AuthenticationService.CurrentCustomer = null; new Login().Show(); Hide();
// AdminDashboard
MovieManagePic_Click  → new AdminMovieManagement().Show(); Hide();
pictureBox3_Click     → new BookingHistory().Show(); Hide();
LogoutPic_Click       → AuthenticationService.CurrentCustomer = null; new Login().Show(); Hide();
```
(+ `Home_Load` / `AdminDashboard_Load` لتحميل البيانات في الجريدز — حاليًا `dgvRecentBookings` فاضي دايماً.)

### E-18 — (ملاحظة تسمية) `AdminDashboard`: كونترول `BookingPic` مربوط بـ handler اسمه `pictureBox3_Click`
`AdminDashboard.Designer.cs:89` بيربط `this.BookingPic.Click += this.pictureBox3_Click;` — شغال، بس التسمية مربكة (مش خطأ). اتسابت هنا للتسجيل لأن أي إعادة تسمية في الـ Designer هتكسر الربط لو مش متزامنة.

---

## ثالثاً: أخطاء منطقية / تصميم (أهمها للمناقشة في التسليم)

### E-19 — `BookingQueue` مش طابور حقيقي (Enqueue ثم Dequeue فورًا)
```csharp
requests.Enqueue(request);
Booking confirmedBooking = requests.Dequeue();   // بيرجع نفس العنصر
```
الطابور مش بيعمل أي دور (FIFO مش مستخدم)، والكود بيدّي إحساس إن فيه معالجة طلبات. لو الهدف تعليمي، الأفضل يكون فيه `PendingRequests` بتتعالج في مكان تاني أو تشيل الـ Queue وتوضح إنه غير مستخدم.

### E-20 — `TicketService` مش مستخدم أبدًا
`CreateTicketText` متعمول ومش بينادى عليه من أي شاشة (الـ `MyBookingForm` بيعرض `MessageBox` ثابت "Booking confirmed successfully!" بدل التذكرة). → التذكرة الإلكترونية مش بتظهر للمستخدم.
**الحل:** بعد `BookingService.Confirm` اعرض `TicketService.CreateTicketText(booking)` في `MessageBox` أو `TextBox` في `MyBookingForm`.

### E-21 — `SeatService.RemoveMovie` مش مستخدم + حذف فيلم بيسيب حجوزات
`MovieService.Remove(id)` بيشيل من `movies` و`movieIndex` بس (و `SelectedMovie`)، ومش بينادي `SeatService.RemoveMovie` ولا بيتعامل مع `BookingService` → حجوزات الفيلم المحذوف تفضل في الهيستوري وبتظهر في `BookingHistory` باسم فيلم اتحذف (الـ `booking.Movie` فيه reference للـ object القديم).
**الحل:** في `Remove`: `SeatService.RemoveMovie(id)` + سياسة واضحة للحجوزات (رفض الحذف لو فيه حجوزات، أو تعليمها كـ "cancelled").

### E-22 — `MovieService.Remove` بيستخدم `SelectedMovie == movie` (reference) مع إعادة استخدام أسماء
سطر 73: مقارنة reference — شغالة، لكن لو الفيلم المحذوف هو المختار، الشاشات اللي فاتحة بـ `SelectedMovie = null` هتقع (SeatSelection بيتعامل مع `MovieService.SelectedMovie`؟ لأ، بيستخدم `seatMap` محلي — لكن لما نصلح E-13 هيبقى `SelectedMovie == null` → NullReference).
**الحل:** أي شاشة تعتمد على `SelectedMovie` تتأكد من `null` وتعرض رسالة "اختار فيلم أولاً".

### E-23 — `AuthenticationService` تخزين باسوردات plaintext + مفيش تسجيل مستخدم
مقبول لمشروع تعليمي (فيه تعليق يوضح ده)، لكن يستحق الذكر في التقرير:
- `Password` مقروء نصياً، `admin/1234` و `user/1234` ثابتين.
- مفيش `Register` / تغيير كلمة سر / `Logout` مركزي (`CurrentCustomer` بيتصفّر يدويًا).
- `Authenticate` مش بيعمل trim للباسورد (بس بيعمله للـ username) — غير متسق.

### E-24 — `MyBookingForm` بيعرض "Booking confirmed" بدون أي حجز فعلي، ومفيش مسار لإلغاء
`picConfirm_Click` بيعمل `MessageBox` + `DialogResult.OK` بس. ولا بينادى `BookingService`. (نفس E-11/E-20 من زاوية الشاشة.)
كمان `picBack_Click` (السهم العلوي) بيعمل `Close()` بـ `DialogResult` = default (None) → الـ caller مش عارف إذا اتلغى ولا لأ. **الحل:** `DialogResult = DialogResult.Cancel` قبل `Close()`.

### E-25 — `AddMovie` فورم: `MovieShowtimes` مش بيتحقق منه + `Showtimes` بتتخزن كنص واحد
`txtShowtimes.Text.Trim()` ممكن تبقى فاضية تماماً، والفيلم يتضاف بـ Showtimes فاضي → في `AdminMovieManagement` بيظهر عمود فاضي و`TicketService` بيعرض "N/A". **الحل:** تحقق `IsNullOrWhiteSpace` → رسالة "Showtimes is required".

### E-26 — `AddMovie` الاسم مش متسق مع `AddMovieForm`
كلاس `AddMovie` في ملف `AddMovieForm.cs` وDesigner `AddMovieForm.Designer.cs` وresx `AddMovieForm.resx`. شغال، بس مربك. (الـ resx محتاج `LogicalName` صح — وده متظبط حاليًا في الـ csproj، شوف M-03.)

### E-27 — `Fix-BuildErrors.bat` بيدوّر على ملفات مش موجودة وبيطبع "all required files are present" غلط
`:check` بيعمل `for /r ... in ("%~nx1")` — بيدور على اسم الملف في كل الشجرة. الملفات المطلوبة موجودة حاليًا، لكن السكربت **مش بيتحقق من** `Models/Booking.cs` ولا `Services/SeatService.cs` ولا أي من `DataStructures/` (اللي فيها الأخطاء الحقيقية). فهو بيقول "كل الملفات موجودة" ويوصل لخطوة البناء ويفشل بـ E-01→E-10. ده سكربت "إصلاح" مضلّل: هو **مش بيصلّح أي خطأ كود**، بس mark-of-the-web و`bin`/`obj`.

### E-28 — `Properties/Resources.resx` فيه entries فاضية/تجريبية
`Name1` = "this is my long string", `Color1` = Blue, `Bitmap1`, `Icon1` — كلها entries الـ template الافتراضي ومش مستخدمة، ومش متولّد لها properties في `Resources.Designer.cs` (لأن الملف الـ Designer مفيهوش أي property أصلًا، ولا فيه أي `Properties.Resources.X` مستخدم في المشروع). أول مرة حد يفتح `Resources.resx` في الـ Designer ويعمل Save، VS هيولّد properties — مش خطأ، لكنه حشو.

---

## رابعاً: تحذيرات جودة (Warnings)

- **W-01 — ازدواجية حالة المقاعد في 3 أماكن:** `SeatSelection.seatMap` (محلي)، `SeatService.seatMaps` (static dictionary)، `SeatArray.movieSeats` (static dictionary ميت). لازم مصدر واحد للحقيقة. ده أخطر عيب معماري في المشروع.
- **W-02 — `TicketPrice` vs `Price` و `Showtimes` vs `ShowTime` vs `Showtime`:** 4 خصائص لنفس المفهوم في `Movie` (`ShowTime` string، `Showtime` object، `Showtimes` string، `Price` decimal، `TicketPrice` decimal) و3 منهم مش مستخدمين. هيسبب لبس كبير في التسليم.
- **W-03 — `Movie.Showtime` (من نوع `Showtime`) مش بيتملى في أي مكان:** مفيش أي `new Showtime` في المشروع كله → `movieShowTime` في `MovieDetailsForm` هيعرض دايماً "No showtime available" حتى بعد إصلاح E-05/E-13.
- **W-04 — التنقل بين الشاشات مش متسق:** خلطة بين `Show()` + `Hide()` في بعض الأماكن و`ShowDialog()` في أماكن تانية و`Close()` في تالتة. النتيجة: شاشات بتفضل شغالة في الخلفية (تسريب)، وشاشات بتقفل وتسيب المستخدم في الفراغ. (E-16 مثال حي.)
- **W-05 — مفيش `FormClosed`/`Application.Exit`:** لو المستخدم قفل الشاشة الرئيسية بالـ Alt+F4 (الفورمات `FormBorderStyle.None` فمفيش زر إغلاق)، العملية ممكن تفضل شغالة.
- **W-06 — `.resx` حجمها 156MB:** 11 ملف `.resx` بإجمالي ~156MB (أكبرهم `Home.resx` 21MB) وكلها base64 لصور. ده مسيء جدًا للريبو (`.git` بقى 109MB)، وأي clone/fetch هيبقى بطيء جدًا، وGitHub بيدّي تحذير فوق 50MB ويرفض فوق 100MB للملف الواحد. **الحل:** نقل الصور لملفات `Resources/Images/*.png` أو Git LFS.
- **W-07 — مفيش `.gitignore`:** `bin/`, `obj/`, `.vs/`, `*.user` هيبدأوا يتحطوا في الـ commits أول ما حد يبني. (الـ `Fix-BuildErrors.bat` بيمسحهم يدوي — علامة إن المشكلة بتحصل فعلاً.)
- **W-08 — كل الـ entries `Name1`/`Bitmap1`/`Icon1` موجودة في كل واحد من الـ 11 resx** كـ leftovers من الـ template (~نسخة من نفس الحشو في كل ملف).
- **W-09 — `Welcome` hover غير متماثل:** `MouseEnter` بيكبّر الـ picture box من غير ما يغيّر الـ Location (الـ `MouseLeave` بيرجّع `Location` بس مش بيتغيّر أصلاً) → الصورة بتتحرك لتحت/يمين أثناء الـ hover. نظيرها في `Login.cs` متظبط (بيعمل offset للـ Location).
- **W-10 — `CultureInfo.CurrentCulture` مع `"C2"`:** المبالغ بتظهر بـ `‏ج.م` أو `$` حسب لغة الجهاز (`TicketService`, `BookingHistory`, `MyBookingForm`). على جهاز عربي هتظهر "‏ج.م‏" — مقبول، لكن يستحسن `CultureInfo.GetCultureInfo("en-EG")` أو عملة ثابتة (EGP).
- **W-11 — `catch (InvalidOperationException)` بس في `AdminMovieManagement.picAddMovie_Click`:** `MovieService.Add` ممكن يرمي `ArgumentException` (title فاضي) أو `ArgumentNullException` → unhandled crash. التحقق في `AddMovie` بيمنع الحالة عمليًا، لكن الأفضل `catch (Exception ex)` مع رسالة.
- **W-12 — `SearchMovieForm` بيعيد بناء الـ Columns في كل `Load` + `TextChanged` بيعيد `LoadMovies` على كل حرف** بدون debounce — مع 4 أفلام مفيش مشكلة، لكن ده نمط مش متوسّع.
- **W-13 — `MovieBST.Insert` بينادي `Search` قبل الإدخال (خطوتين) — مش خطأ، بس O(2h)**. والأهم: `MovieService.Add` بيتحقق من التكرار بنفسه وبعدين `Insert` بيتحقق تاني — ازدواجية تحقق.
- **W-14 — `BookingHistoryList.Items` بيرجّع الـ `LinkedList` نفسه (mutable)** → أي حد يقدر يعدّل الهيستوري من بره. يفضل `IEnumerable<Booking>` read-only.
- **W-15 — `UndoStack.Pop()` مش بيتحقق من الفراغ** → `InvalidOperationException` لو اتنادى على stack فاضي (الـ caller بيتحقق بـ `count`، لكن الـ API نفسه مش آمن).
- **W-16 — `UndoStack.count` property بحرف صغير** — مخالف لـ .NET naming (PascalCase) ومربك مع `Count` في باقي الكلاسات (`BookingQueue.Count`, `BookingHistoryList.Count`).
- **W-17 — `BookingQueue.Dequeue` بيرمي `InvalidOperationException`، والـ `BookingService.Confirm` مش بيتعامل معاها** (لو فيه حالة معينة الطابور بقى فاضي). عمليًا مستحيل دلوقتي بسبب Enqueue/Dequeue المتتاليين (E-19)، بس هي قنبلة موقوتة لو التصميم اتغيّر.
- **W-18 — `MovieDictionary.Add` بيستخدم `items[movie.Id] = movie` (overwrite صامت)** بينما `MovieBST.Insert` بيرفض التكرار على مستوى العنوان — قاعدتين مختلفتين لنفس الشيء. ولو `movie.Id` null → `ArgumentNullException` غير معالَج.
- **W-19 — `MovieService.nextMovieNumber` بيبدأ من 5** — لو الفيلم `MOV005` اتحذف، الرقم مش بيتعاد استخدامه (ده صح)، لكن لو حد أضاف أفلام كتير وعدّل الـ seed ده يبقى مصدر IDs متفاوت. مقبول، بس يفضل `Max(existing)+1` أو Guid.
- **W-20 — `MovieBST.Delete` بيستخدم successor من اليمين (in-order successor)** — صح، بس لو فيه عنوانين متساويين بـ `OrdinalIgnoreCase` (مستحيل بسبب فحص التكرار) يبقى undefined. لا مشكلة عملية.
- **W-21 — `Login.cs`: `Login_Load` بياخد أبعاد `pictureBox1` كأبعاد زر** — التسمية `btnLogin` للـ handler على `pictureBox` مربكة (مش خطأ).
- **W-22 — مفيش أي اختبارات (tests) ولا مشروع `Tests`** — لمشروع DSA فيه 6 هياكل بيانات، ده نقص مهم للتسليم.
- **W-23 — `Program.cs` فيه `using System.Linq; using System.Threading.Tasks; using System.Collections.Generic;` غير مستخدمين** — noise في كل الملفات تقريبًا (نفس الحكاية في فورمات كتير).
- **W-24 — الترميز (encoding) غير متسق:** بعض الملفات UTF-8 with BOM، بعضها بدون BOM، بعضها CRLF وبعضها LF (شوف الجدول تحت). ده بيسبب diffs ضخمة على Git وبيصعّب المراجعة. الملفات المتأثرة بـ BOM في مكان غلط: `DataStructures/SeatArray.cs` و `Forms/MyBookingForm.cs` (E-07/E-08). باقي الملفات CRLF: `MovieBST.cs`, `MovieDictionary.cs`, `MovieService.cs`, `AddMovieForm.cs`, `AdminMovieManagement.cs`, `SearchMovieForm.cs` — والأغلبية LF.
- **W-25 — أسماء حقول مربكة:** `OverViewPic`, `BookingPic` (الـ handler اسمها `pictureBox3_Click`)، `MovieManagePic` — PascalCase واحدة وواحدة camelCase من غير `_` — نمط مش متسق مع `picBack`, `dgvMovies`.

---

## خامساً: ملفات ناقصة / مراجع معلّقة (Missing files)

| # | المرجع | مكان المرجع | الحالة |
|---|--------|-------------|--------|
| **M-01** | `DSA Project/Docs/` | `README.md:28` ("راجع أوراق التاسكات داخل DSA Project/Docs/") | **المجلد مش موجود خالص** — مفيش أي ملف task sheets في الريبو |
| **M-02** | `DSA Project/Properties/Resources.resx` → `Resources.Designer.cs` | `DSA Project.csproj` بيولّد `Resources.Designer.cs` من resx | الـ Designer **موجود** لكنه فاضي من كل الـ properties (`Name1`, `Color1`, `Bitmap1`, `Icon1` مش متولّدين) — يشتغل، بس أول Save من الـ Designer هيعمل diff كبير. مش ناقص فعليًا، لكنه غير متزامن. |
| **M-03** | `AddMovieForm.resx` → LogicalName | `DSA Project.csproj` (`<LogicalName>DSA_Project.AddMovie.resources</LogicalName>`) | **متظبط صح** دلوقتي (تعليق في الـ csproj بيوضح إنه كان بيكسر)، بس الـ `LogicalName` لباقي الفورمات متحدد بنفس النمط — أي فورم جديد لازم يتضاف له سطر، وإلا `MissingManifestResourceException` وقت الفتح. **ده فخ صيانة.** |
| **M-04** | `.gitignore` | جذر الريبو | **مش موجود** (W-07) |
| **M-05** | `DSA Project.sln` → `Solution Items` | الـ sln بيعرّف مجلد حل وهمي باسم `Solution Items` بـ GUID `{8EC462FD-...}` لكن **مفيش أي `ProjectSection` ولا ملفات متضمّنة فيه** — مجلد فارغ في الـ Solution Explorer. |
| **M-06** | `Models/Booking.cs` | `csproj:54` | موجود في الـ csproj كملف compile، لكن **محتواه TODO فاضي** (E-04) |
| **M-07** | `Models/Showtime.cs` | موجود | كلاس كامل، لكن **مفيش أي مكان بينشئه** (W-03) — يعني شاشة التفاصيل مش هتعرض مواعيد أبدًا |
| **M-08** | `Forms/Home.Designer.cs` → `panel1/2/3` | الكود | مجرد panels بصور خلفية (movie cards) ومفيش ربط كليك عليهم (الـ `TODO` في `Home.cs:12`)، فكروت الأفلام مش قابلة للضغط |
| **M-09** | `Forms/AdminDashboard.Designer.cs` → `lblMoviesCount/lblBookingsCount/lblAvailableCount/lblTicketsSold` | الكود | Labels معرّفة بنصوص `label1..label4` الافتراضية، ومفيش كود بيحدّثها (E-17) — هتفضل مكتوب عليها "label1" الخ |
| **M-10** | `Forms/MovieDetailsForm.Designer.cs` → `label1/lblInfo/lblDescription/lblShowTime` | الكود | أسماء افتراضية + `Text = "label1..label4"`، والـ `.cs` بيستخدم أسماء تانية أصلاً (E-05) |
| **M-11** | `Forms/MyBookingForm.Designer.cs` → `picBack` | الكود (`MyBookingForm.cs:96`) | الـ handler `picBack_Click` معرّف، لكن الـ Designer **مفيهوش** `picBack` — اسمه `picBackTop` ومربوط بـ `picBack_Click`. شغال بال coincidence، والـ `picBack_Click` اسمه مضلّل. |
| **M-12** | `README.md` | جذر الريبو | بيقول "المشروع يبني (Build) مباشرةً بدون أخطاء ويشغّل شاشة Welcome" — **ده غير صحيح دلوقتي** بسبب E-01 → E-08. لازم يتحدّث. |
| **M-13** | `App.config` | `csproj` | موجود ومربوط صح (`supportedRuntime v4.8`) — لا مشكلة |

---

## ترتيب الإصلاح المقترح (لو هتصلّح بالتتابع)

1. **Blockers (compile):** E-01 → E-02 → E-03 → E-04 → E-05 → E-06 → E-07 → E-08.
2. **تشغيل أساسي:** E-17 (شاشات Home/Admin) → E-12 (MovieDetails) → E-11 (الحجز كله).
3. **صحة البيانات:** E-13 (حالة المقاعد) → E-14 → E-15 → E-21 → E-20 (التذكرة).
4. **تنظيف/جودة:** E-09, E-19, E-22, E-24, E-25, E-27, E-28 + W-01 → W-25 تدريجيًا.
5. **الريبو:** W-06/W-07 (الحجم والـ .gitignore) قبل أي push كبير.

---

*عدد الأخطاء المؤكدة: 28 (E) + 25 تحذير (W) + 13 ملف/مرجع ناقص أو غير متزامن (M).*
