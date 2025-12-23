# Как просмотреть базу данных FitnessSystemDb

## Информация о базе данных

- **Сервер**: `(localdb)\MSSQLLocalDB`
- **База данных**: `FitnessSystemDb`
- **Строка подключения**: `Server=(localdb)\\mssqllocaldb;Database=FitnessSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true`

## Способы подключения

### 1. Через Visual Studio (Рекомендуется)

1. Откройте проект в Visual Studio
2. Перейдите в **View → SQL Server Object Explorer** (или нажмите `Ctrl+\, Ctrl+S`)
3. Разверните `(localdb)\MSSQLLocalDB` → **Databases** → **FitnessSystemDb**
4. Разверните **Tables** для просмотра таблиц
5. Правый клик на таблице → **View Data** для просмотра данных

### 2. Через SQL Server Management Studio (SSMS)

1. Скачайте и установите SSMS: https://aka.ms/ssmsfullsetup
2. Запустите SSMS
3. В окне подключения:
   - **Server name**: `(localdb)\MSSQLLocalDB`
   - **Authentication**: Windows Authentication
4. Нажмите **Connect**
5. В обозревателе объектов разверните **Databases** → **FitnessSystemDb**

### 3. Через Azure Data Studio (Кроссплатформенный)

1. Скачайте и установите Azure Data Studio: https://aka.ms/azuredatastudio
2. Запустите Azure Data Studio
3. Нажмите **New Connection**
4. Заполните:
   - **Server**: `(localdb)\MSSQLLocalDB`
   - **Authentication type**: Integrated
   - **Database**: `FitnessSystemDb`
5. Нажмите **Connect**

### 4. Через командную строку (sqlcmd)

#### Быстрый просмотр всех данных:
```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d FitnessSystemDb -i ViewDatabase.sql
```

#### Интерактивный режим:
```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d FitnessSystemDb
```

Затем выполните SQL команды:
```sql
SELECT * FROM Users;
GO
SELECT * FROM TrainingSessions;
GO
EXIT
```

#### Просмотр конкретной таблицы:
```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d FitnessSystemDb -Q "SELECT * FROM Users"
```

### 5. Через .NET приложение (LINQPad или собственный скрипт)

Можно создать простой консольный проект для просмотра данных через Entity Framework.

## Структура базы данных

База данных содержит следующие таблицы:

- **Users** - Пользователи системы (Id, FullName, Email, Role)
- **Trainers** - Тренеры (Id, UserId, Specialization)
- **Clients** - Клиенты (Id, UserId, Phone)
- **TrainingTypes** - Типы тренировок (Id, Name, Description)
- **TrainingSessions** - Тренировочные занятия (Id, TrainingTypeId, TrainerId, Date, Time, Duration, IsGroup, MaxParticipants)
- **Enrollments** - Записи клиентов на тренировки (Id, ClientId, TrainingSessionId)

## Полезные SQL запросы

### Просмотр всех пользователей:
```sql
SELECT * FROM Users;
```

### Просмотр расписания тренировок:
```sql
SELECT 
    ts.Id,
    tt.Name AS TrainingType,
    u.FullName AS TrainerName,
    ts.Date,
    ts.Time,
    ts.Duration,
    ts.IsGroup,
    ts.MaxParticipants,
    COUNT(e.Id) AS EnrolledCount
FROM TrainingSessions ts
INNER JOIN TrainingTypes tt ON ts.TrainingTypeId = tt.Id
INNER JOIN Trainers tr ON ts.TrainerId = tr.Id
INNER JOIN Users u ON tr.UserId = u.Id
LEFT JOIN Enrollments e ON ts.Id = e.TrainingSessionId
GROUP BY ts.Id, tt.Name, u.FullName, ts.Date, ts.Time, ts.Duration, ts.IsGroup, ts.MaxParticipants
ORDER BY ts.Date, ts.Time;
```

### Просмотр записей клиентов:
```sql
SELECT 
    u.FullName AS ClientName,
    tt.Name AS TrainingType,
    ts.Date,
    ts.Time
FROM Enrollments e
INNER JOIN Clients c ON e.ClientId = c.Id
INNER JOIN Users u ON c.UserId = u.Id
INNER JOIN TrainingSessions ts ON e.TrainingSessionId = ts.Id
INNER JOIN TrainingTypes tt ON ts.TrainingTypeId = tt.Id
ORDER BY ts.Date, ts.Time;
```

## Примечания

- База данных создается автоматически при первом запуске приложения (через `context.Database.EnsureCreated()`)
- Тестовые данные загружаются автоматически через `DbInitializer.Initialize()`
- Если база данных не создалась, запустите приложение один раз: `dotnet run` в папке `FitnessSystem`








