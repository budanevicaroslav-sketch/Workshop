# Робочі нотатки

## ЛР 2: Модель предметної області(`WorkshopProject`)

- **`decimal` для `MaterialCost` і `SalePrice`**: обрано для точного подання грошових сум без похибок двійкового округлення, характерних для `double` і `float`.
- **`DateOnly` та `DateOnly?` для `StartedOn`, `DeadlineOn` і `CompletedOn`**: для контролю строків виготовлення виробів потрібна лише календарна дата без часу доби. Тип із підтримкою `null` (`DateOnly?`) для `CompletedOn` дозволяє залишати поле порожнім, поки замовлення ще виконується.
- **`string` та `string?`**: обов’язкові текстові властивості (`ProductName`, `MaterialsSummary`) оголошено як `string` з початковим значенням `""`, а необов’язкові примітки (`Notes`) — як `string?` (дозволяє `null` за активного режиму `<Nullable>enable</Nullable>`).
- **`enum ProjectStage`**: використано тип-перелік замість звичайного рядка, оскільки життєвий цикл виробу в майстерні має фіксований набір етапів (`Draft`, `Materials`, `Production`, `Finishing`, `Completed`), і `enum` унеможливлює помилки введення довільного тексту.

## ЛР 3: Контекст даних та міграція SQLite

- **Фабрика контекстів (`AddDbContextFactory<WorkshopContext>`)**: використано фабрику замість звичайного `AddDbContext`, оскільки в компонентах Blazor та згенерованих сторінках кожна операція з базою має створювати власний короткочасний екземпляр контексту та звільняти його після завершення.
- **Перетворення `decimal` у `double` (`HasConversion<double>()`)**: у моделі `WorkshopProject` є грошові властивості `MaterialCost` і `SalePrice`. Оскільки SQLite не має вбудованого типу для точних десяткових дробів і за замовчуванням зберігає `decimal` як текст (що ламає числове сортування та агрегатні функції `Sum`/`Average` у SQL), у методі `OnModelCreating` задано їх збереження у вигляді `double`.

## ЛР 4: Згенеровані сторінки CRUD та пагінація

1. **Директива `@page` та формування адреси сторінки:** директива `@page "/workshopprojects"` на початку `Index.razor` задає маршрут, за яким компонент відкривається у браузері. Генератор створює адресу автоматично, перетворюючи назву типу моделі `WorkshopProject` у множину малими літерами (`workshopprojects`).
2. **Відсутність директиви `@rendermode`:** у згенерованих сторінках немає `@rendermode`, тому вони працюють у режимі статичного серверного відтворення (Static SSR). Кожен клік за посиланням або відправлення форми виконує звичайний HTTP-запит на сервер без постійного з'єднання SignalR, через що інтерактивні кнопки `@onclick` не спрацьовують — саме тому навігація між сторінками зроблена звичайними посиланнями `<a>` із параметром `?page=`.
3. **`@inject IDbContextFactory<WorkshopContext>`:** замість прямого впровадження контексту бази даних сторінка отримує фабрику, а в методі `OnInitialized` (або в обробниках форм) викликає `DbFactory.CreateDbContext()`. Це гарантує, що для кожної операції створюється окремий короткочасний примірник контексту, який після завершення роботи звільняється через `DisposeAsync()` або конструкцію `using`.
4. **Параметр `Items` компонента `QuickGrid` і тип `IQueryable`:** у вираз `Items="@context.WorkshopProjects.OrderBy(p => p.Id).Skip(...).Take(...)"` передається об'єкт `IQueryable`, а не завантажений у пам'ять список. Завдяки цьому Entity Framework Core перетворює сортування (`OrderBy`) та відбір сторінки (`Skip`/`Take`) у SQL-запит із `ORDER BY`, `LIMIT` та `OFFSET`, і база даних повертає лише 10 записів поточної сторінки замість усієї таблиці.
5. **Компонент `EditForm`, `FormName` та `[SupplyParameterFromForm]`:** у компонентах `Create.razor` та `Edit.razor` форма `EditForm` приймає атрибут `FormName` (наприклад, `"create"`), який ідентифікує конкретну форму під час статичного POST-запиту. Атрибут `[SupplyParameterFromForm]` над властивістю `WorkshopProject` вказує Blazor автоматично заповнити поля цієї моделі даними, які користувач надіслав із форми.

## ЛР 7: Зв’язки між типами (довідники)

У моделі предметної області використано два довідники — `ProductCategory` (категорія виробу) та `Master` (майстер-виконавець), зв’язки яких спрямовані від довідників до основного типу `WorkshopProject` (відношення «один до багатьох»: одна категорія або один майстер може відповідати багатьом проєктам майстерні, тому зовнішні ключі `ProductCategoryId` та `MasterId` розміщено у класі `WorkshopProject`).

Такий напрям обрано тому, що категорії виробів і перелік майстрів є повторюваними значеннями довідкового характеру: винесення їх в окремі таблиці усуває дублювання та помилки під час ручного введення тексту. Для обох зв’язків задано поведінку `DeleteBehavior.Restrict`, щоб запобігти випадковому каскадному видаленню проєктів майстерні при спробі видалити категорію чи майстра, які вже використовуються в записах.

## Лабораторна робота № 8 — Запити LINQ та асинхронний доступ до даних

### Пошук кирилицею в SQLite
Для забезпечення нечутливого до регістру пошуку українською мовою до моделі `WorkshopProject` додано службову властивість `ProductNameSearch`, яка заповнюється значенням `ProductName.ToLowerInvariant()` перед збереженням запису у `Create.razor` та `Edit.razor`.

### Перевірені файли щодо асинхронності доступу до даних
Пошуком по проєкту (`ToList(`, `First(`, `FirstOrDefault(`, `SaveChanges(`, `Any(`, `.Result`, `.Wait()`) перевірено відсутність синхронних звертань до БД у таких файлах:
- `Components/Pages/WorkshopProjectPages/Index.razor` (`CreateDbContextAsync`, `ToListAsync`)
- `Components/Pages/WorkshopProjectPages/Create.razor` (`CreateDbContextAsync`, `ToListAsync`, `SaveChangesAsync`)
- `Components/Pages/WorkshopProjectPages/Edit.razor` (`CreateDbContextAsync`, `FirstOrDefaultAsync`, `ToListAsync`, `SaveChangesAsync`, `AnyAsync`)
- `Components/Pages/WorkshopProjectPages/Details.razor` (`FirstOrDefaultAsync`)
- `Components/Pages/WorkshopProjectPages/Delete.razor` (`FirstOrDefaultAsync`, `SaveChangesAsync`)
- `Components/Pages/ProductCategoryPages/` та `Components/Pages/MasterPages/` (асинхронні операції читання та збереження довідників)