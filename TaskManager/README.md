# TaskManager — Менеджер задач

## Общая информация

| | |
|---|---|
| **Предмет** | Кроссплатформенная разработка на .NET MAUI |
| **Контрольные точки** | КТ-3, КТ-4, КТ-5, КТ-6, КТ-7 |
| **Описание** | Приложение для управления задачами. Демонстрирует MVVM, SQLite, REST API с синхронизацией, платформенные возможности и процесс публикации |
| **Тема** | Тёмная (Dark UI) |
| **Платформы** | Android, Windows |

---

## Скриншоты

| Экран | Описание |
|-------|----------|
| Список задач | CollectionView + SearchBar + SwipeView (КТ-3) |
| Детали задачи | Редактирование + платформенные возможности (КТ-3/6) |
| Свайп «Выполнено» | Свайп влево для перевода в статус «Выполнено» (КТ-3) |
| Платформенные функции | Камера, геолокация, уведомления, биометрия (КТ-6) |

### Мобильная версия

<p align="center">
  <img src="images/моб-Список задач.png" alt="Мобильная версия - список задач" width="260" />
  <img src="images/моб-Свайп Выполнено.png" alt="Мобильная версия - свайп для завершения" width="260" />
  <img src="images/моб-платформенные-задачи-1.png" alt="Мобильная версия - платформенные возможности 1" width="260" />
</p>

<p align="center">
  <img src="images/моб-платформенные-задачи-2.png" alt="Мобильная версия - платформенные возможности 2" width="260" />
  <img src="images/моб-платформенные-задачи-3.png" alt="Мобильная версия - платформенные возможности 3" width="260" />
</p>

### Windows версия

<p align="center">
  <img src="images/пк-Список задач.png" alt="Windows версия - список задач" width="420" />
  <img src="images/пк-Свайп Выполнено.png" alt="Windows версия - свайп для завершения" width="420" />
</p>

<p align="center">
  <img src="images/пк-Детали задачи.png" alt="Windows версия - детали задачи" width="420" />
  <img src="images/пк-Детали задачи-1.png" alt="Windows версия - детали задачи, дополнительный экран" width="420" />
</p>

---

## Реализованный функционал

### КТ-3. MVVM: список и детальная страница

- [+] **Модель `TaskItem`** — `Id, Title, Description, DueDate, IsCompleted, Priority` + вычисляемые свойства (`PriorityDisplay`, `PriorityColor`, `StatusIcon`, `FormattedDate`, `IsOverdue`)
- [+] **`TaskPriority` enum** — Low / Medium / High
- [+] **`BaseViewModel`** — `INotifyPropertyChanged`, `SetProperty<T>`, `IsBusy`, `Title`
- [+] **`RelayCommand`** — синхронный `ICommand` с `CanExecute`, `RaiseCanExecuteChanged`
- [+] **`AsyncRelayCommand`** — асинхронный `ICommand` с предотвращением двойного запуска
- [+] **`TaskListViewModel`** — `ObservableCollection<TaskItem> Tasks`, `SelectedTask`, `SearchText`, `ShowCompletedOnly`
- [+] **`TaskListViewModel` — команды** — `LoadTasksCommand`, `SelectTaskCommand`, `AddTaskCommand`, `ToggleFilterCommand`, `DeleteTaskCommand`, `DeleteAllTasksCommand`, `CompleteTaskCommand`
- [+] **`TaskDetailViewModel`** — `CurrentTask`, редактируемые свойства (`TaskTitle`, `TaskDescription`, `TaskDueDate`, `TaskIsCompleted`, `SelectedPriorityIndex`)
- [+] **`TaskDetailViewModel` — команды** — `SaveCommand`, `ToggleCompletedCommand`, `GoBackCommand`
- [+] **`TaskListPage`** — `CollectionView` с `DataTemplate`, `SwipeView` для перевода в статус «Выполнено»
- [+] **Кнопка «Удалить всё»** — 🗑️ на панели управления с подтверждением по биометрии
- [+] **`SearchBar`** — двусторонняя привязка к `SearchText`, фильтрация по Title/Description
- [+] **Фильтр по статусу** — `ToggleFilterCommand` переключает показ только выполненных
- [+] **`TaskDetailPage`** — форма редактирования с Entry, Editor, DatePicker, Picker, Switch
- [+] **Навигация Список → Деталь** — `Shell.GoToAsync("taskDetail?taskId=N")`, `[QueryProperty]`
- [+] **Отражение изменений в списке** — `OnDisappearing` обновляет список только после сохранения (флаг `WasSaved`)
- [+] **DI в `MauiProgram.cs`** — ViewModels и Pages зарегистрированы в контейнере
- [+] **Конвертеры** — `CompletedToStrikethroughConverter`, `OverdueToColorConverter`, `InvertedBoolConverter`

### КТ-4. Работа с локальными данными

- [+] **`ITaskRepository`** — интерфейс с `GetAllTasksAsync`, `GetTaskByIdAsync`, `SaveTaskAsync`, `DeleteTaskAsync`
- [+] **`SQLiteTaskRepository`** — реализация через `sqlite-net-pcl`, `SQLiteAsyncConnection`
- [+] **SQLite атрибуты** — `[PrimaryKey, AutoIncrement]` на `TaskItem.Id`
- [+] **Инициализация БД** — `CreateTableAsync<TaskItem>()` при первом обращении (auto-migration)
- [+] **Seed-данные** — 7 задач создаются при первом запуске (пустая БД)
- [+] **Create** — `InsertAsync` для новых задач (`Id == 0`)
- [+] **Read** — `Table<TaskItem>().ToListAsync()` и `FirstOrDefaultAsync(t => t.Id == id)`
- [+] **Update** — `UpdateAsync` для существующих задач (`Id != 0`)
- [+] **Delete** — `DeleteAsync(task)` с подтверждением через `DisplayAlertAsync`
- [+] **Delete All** — массовое удаление всех задач с биометрической защитой
- [+] **Данные сохраняются** — SQLite в `FileSystem.AppDataDirectory`, персистентны между запусками
- [+] **`CsvExportService`** — `ExportTasksAsync` записывает задачи в CSV-файл
- [+] **`CsvExportService`** — `ImportTasksAsync` парсит CSV (корректная обработка кавычек)
- [+] **Импорт через FilePicker** — пользователь выбирает файл, задачи добавляются в БД
- [+] **Обработка ошибок** — `try/catch` в репозитории и ViewModel, `DisplayAlert` при ошибке
- [+] **DI** — `SQLiteTaskRepository` зарегистрирован как `Singleton`

### КТ-5. Работа с API и сетью

- [+] **`ITaskApiService`** — интерфейс: `GetTasksAsync`, `GetTaskByIdAsync`, `CreateTaskAsync`, `UpdateTaskAsync`, `DeleteTaskAsync`
- [+] **`TaskApiService`** — реализация через `HttpClient`, `BaseAddress = https://jsonplaceholder.typicode.com/`, `Timeout = 30s`
- [+] **Полный REST-клиент** — GET, POST, PUT, DELETE с `EnsureSuccessStatusCode`
- [+] **DTO `TaskApiModel`** — `[JsonPropertyName]` атрибуты, `System.Text.Json`
- [+] **JSON-сериализация** — `ReadFromJsonAsync<T>`, `PostAsJsonAsync`, `JsonSerializer.Deserialize`
- [+] **`SyncTaskRepository`** — cloud-first: сначала API, при ошибке — fallback на SQLite
- [+] **Кэш** — API-данные сохраняются в SQLite при успешной синхронизации
- [+] **Sync при Save/Delete** — fire-and-forget попытка sync в облако, ошибка молча проглатывается
- [+] **Polly retry** — 3 попытки с экспоненциальной задержкой (2, 4, 8 секунд) через `Microsoft.Extensions.Http.Polly`
- [+] **`IsBusy` / `ActivityIndicator`** — показывается при загрузке, скрывает список через `InvertedBoolConverter`
- [+] **Обработка ошибок** — `catch (Exception)` в `SyncTaskRepository` (оба уровня: API + ViewModel)
- [+] **Разрешение конфликтов** — cloud-first с `MergeApiIntoLocal`: API обновляет Title/IsCompleted, локальные поля (Description, Priority, DueDate, Photo, Location) сохраняются
- [+] **Однократная синхронизация** — API-синхронизация выполняется один раз за сессию (флаг `_hasSynced`), что предотвращает дублирование задач при навигации
- [+] **Состояние загрузки на `TaskDetailPage`** — `IsBusy` отслеживается в обоих ViewModel (TaskList + TaskDetail)
- [+] **`DisplayAlertAsync`** — все вызовы `DisplayAlert` заменены на `DisplayAlertAsync` (совместимость с .NET 10)

### КТ-6. Платформенные возможности

- [+] **`ICameraService`** — интерфейс: `IsCameraAvailable`, `CapturePhotoAsync`, `PickPhotoAsync` → `Services/ICameraService.cs`
- [+] **`CameraService`** — кроссплатформенная реализация через `MediaPicker.Default` → `Services/CameraService.cs`
- [+] **`ILocationService`** — интерфейс + `LocationData` record → `Services/ILocationService.cs`
- [+] **`LocationService`** — кроссплатформенная реализация через `Geolocation.Default` → `Services/LocationService.cs`
- [+] **`INotificationService`** — интерфейс: `ShowInstantNotificationAsync`, `ScheduleNotificationAsync`, `CancelNotificationAsync` → `Services/INotificationService.cs`
- [+] **Android `NotificationService`** — `NotificationManagerCompat` + `NotificationChannel` + `AlarmManager` для планирования → `Platforms/Android/Services/NotificationService.cs`
- [+] **Windows `NotificationService`** — `ToastNotificationManager` + `ScheduledToastNotification` → `Platforms/Windows/Services/NotificationService.cs`
- [+] **`IBiometricService`** — интерфейс: `IsAvailable`, `AuthenticateAsync` → `Services/IBiometricService.cs`
- [+] **Android `BiometricService`** — `BiometricManager` (API 29+) / `BiometricPrompt` (API 28+) → `Platforms/Android/Services/BiometricService.cs`
- [+] **Windows `BiometricService`** — `UserConsentVerifier` (Windows Hello) → `Platforms/Windows/Services/BiometricService.cs`
- [+] **Прикрепление фото к задаче** — `TakePhotoCommand` / `PickPhotoCommand` → `TaskDetailViewModel`, `TaskItem.PhotoPath`
- [+] **Уведомления о задачах** — `SetReminderCommand` → планирование уведомления на дату DueDate
- [+] **Геолокация для задачи** — `GetLocationCommand` → координаты в `TaskItem.LocationName`
- [+] **Биометрическая защита** — `BiometricAuthCommand` в деталях + проверка перед массовым удалением всех задач
- [+] **Обработка разрешений** — `Permissions.RequestAsync<Camera>()`, `Permissions.RequestAsync<LocationWhenInUse>()`
- [+] **DI с conditional compilation** — `#if ANDROID ... #elif WINDOWS` в `MauiProgram.cs`

### КТ-7. Развёртывание и публикация

- [+] **Кастомная иконка** — `Resources/AppIcon/appicon.svg` + `appiconfg.svg` (тема: clipboard + checkmark)
- [+] **Кастомный Splash Screen** — `Resources/Splash/splash.svg` (совпадает с иконкой)
- [+] **Release-конфигурация Android** — `AndroidKeyStore`, `AndroidSigningKeyStore`, `AndroidPackageFormat=apk`
- [+] **Release-конфигурация Windows** — секция для MSIX + сертификат в `.csproj`
- [+] **Метаданные** — `ApplicationTitle`, `ApplicationDisplayVersion=1.0.0`, `ApplicationId=com.companyname.taskmanager`
- [+] **Описание процесса публикации** — см. раздел «Публикация» ниже

---

## Метаданные приложения (КТ-7)

| Поле | Значение |
|------|---------|
| **Название** | TaskManager — Менеджер задач |
| **Идентификатор** | `com.companyname.taskmanager` |
| **Версия** | 1.0.0 (build 1) |
| **Категория** | Продуктивность / Инструменты |
| **Платформы** | Android 5.0+ (API 21), Windows 10 1709+ |
| **Описание** | Кроссплатформенное приложение для управления задачами. Поддерживает создание, редактирование, удаление задач с приоритетами и сроками. Синхронизация с облаком, экспорт/импорт CSV, прикрепление фото, геолокация, уведомления, биометрическая аутентификация. |

---

## Публикация приложения (КТ-7)

### Публикация для Android (APK / AAB)

#### 1. Создание хранилища ключей (keystore)

```bash
# Генерация keystore (выполнить один раз)
keytool -genkeypair \
  -v \
  -keystore taskmanager.keystore \
  -alias taskmanager \
  -keyalg RSA \
  -keysize 2048 \
  -validity 10000 \
  -storepass <ПАРОЛЬ_ХРАНИЛИЩА> \
  -keypass <ПАРОЛЬ_КЛЮЧА> \
  -dname "CN=TaskManager, O=Student, L=Moscow, C=RU"
```

Поместите файл `taskmanager.keystore` в корень проекта (`src/TaskManager/`).

#### 2. Конфигурация подписи в `.csproj`

В файле `TaskManager.csproj` уже настроена Release-секция:

```xml
<PropertyGroup Condition="'$(Configuration)' == 'Release' AND ...android...">
    <AndroidPackageFormat>apk</AndroidPackageFormat>
    <AndroidKeyStore>true</AndroidKeyStore>
    <AndroidSigningKeyStore>taskmanager.keystore</AndroidSigningKeyStore>
    <AndroidSigningKeyAlias>taskmanager</AndroidSigningKeyAlias>
    <AndroidSigningStorePass>env:KEYSTORE_PASS</AndroidSigningStorePass>
    <AndroidSigningKeyPass>env:KEY_PASS</AndroidSigningKeyPass>
</PropertyGroup>
```

#### 3. Сборка Release APK

```bash
# Установить переменные окружения с паролями
# Windows (PowerShell):
$env:KEYSTORE_PASS = "ваш_пароль"
$env:KEY_PASS = "ваш_пароль"

# Собрать подписанный APK
dotnet publish src/TaskManager/TaskManager.csproj \
  -c Release \
  -f net10.0-android

# Результат: src/TaskManager/bin/Release/net10.0-android/publish/com.companyname.taskmanager-Signed.apk
```

#### 4. Публикация в Google Play

1. Зарегистрируйте аккаунт разработчика в [Google Play Console](https://play.google.com/console)
2. Создайте новое приложение → укажите название «TaskManager — Менеджер задач»
3. Заполните карточку: описание, скриншоты (минимум 2), категория «Продуктивность»
4. Загрузите APK/AAB в раздел «Релизы» → «Рабочая версия»
5. Отправьте на проверку

### Публикация для Windows (MSIX / Unpackaged)

#### Вариант A: Unpackaged (EXE) — для прямого распространения

```powershell
dotnet publish src/TaskManager/TaskManager.csproj -c Release -f net10.0-windows10.0.19041.0

# Результат: src/TaskManager/bin/Release/net10.0-windows10.0.19041.0/publish/
# Папку можно заархивировать и распространять напрямую.
```

#### Вариант B: MSIX — для Microsoft Store

1. В `.csproj` измените `<WindowsPackageType>` на `MSIX`
2. Создайте самоподписанный сертификат:

```powershell
New-SelfSignedCertificate `
  -Type Custom `
  -Subject "CN=TaskManagerDev" `
  -KeyUsage DigitalSignature `
  -FriendlyName "TaskManager Dev Certificate" `
  -CertStoreLocation "Cert:\CurrentUser\My" `
  -TextExtension @("2.5.29.37={text}1.3.6.1.5.5.7.3.3", "2.5.29.19={text}")

# Экспорт в .pfx:
$cert = Get-ChildItem Cert:\CurrentUser\My | Where-Object { $_.Subject -eq "CN=TaskManagerDev" }
Export-PfxCertificate -Cert $cert -FilePath TaskManager_TemporaryKey.pfx -Password (ConvertTo-SecureString -String "пароль" -Force -AsPlainText)
```

3. Укажите сертификат в `.csproj` и соберите:

```bash
dotnet publish src/TaskManager/TaskManager.csproj \
  -c Release \
  -f net10.0-windows10.0.19041.0 \
  -p:WindowsPackageType=MSIX
```

4. Загрузите MSIX в [Microsoft Partner Center](https://partner.microsoft.com/dashboard)

### Тестирование Release-сборки

```bash
# Android: установить APK на устройство/эмулятор
adb install -r bin/Release/net10.0-android/publish/com.companyname.taskmanager-Signed.apk

# Windows: запустить EXE
.\bin\Release\net10.0-windows10.0.19041.0\publish\TaskManager.exe
```
---

## Архитектура

**Паттерн:** MVVM (Model-View-ViewModel) + Repository + Sync

```
TaskManager/
├── Models/
│   └── TaskItem.cs              — Доменная модель + SQLite атрибуты
├── ViewModels/
│   ├── BaseViewModel.cs         — INotifyPropertyChanged + SetProperty + IsBusy
│   ├── RelayCommand.cs          — RelayCommand + AsyncRelayCommand (ICommand)
│   ├── TaskListViewModel.cs     — Список, фильтрация, CRUD-команды, CSV
│   └── TaskDetailViewModel.cs  — Редактирование задачи + платформенные команды
├── Views/
│   ├── TaskListPage.xaml(.cs)   — CollectionView + SwipeView + SearchBar
│   └── TaskDetailPage.xaml(.cs) — Форма редактирования + QueryProperty
├── Data/
│   ├── ITaskRepository.cs       — Абстракция хранилища
│   ├── SQLiteTaskRepository.cs  — SQLite реализация (sqlite-net-pcl) + миграции
│   └── SyncTaskRepository.cs   — Cloud-first + local fallback + conflict resolution
├── Services/
│   ├── ITaskApiService.cs       — REST API абстракция (КТ-5)
│   ├── TaskApiService.cs        — HttpClient реализация (КТ-5)
│   ├── CsvExportService.cs      — CSV export/import (КТ-4)
│   ├── ICameraService.cs        — Интерфейс камеры (КТ-6)
│   ├── CameraService.cs         — MediaPicker реализация (КТ-6)
│   ├── ILocationService.cs      — Интерфейс геолокации (КТ-6)
│   ├── LocationService.cs       — Geolocation реализация (КТ-6)
│   ├── INotificationService.cs  — Интерфейс уведомлений (КТ-6)
│   └── IBiometricService.cs     — Интерфейс биометрии (КТ-6)
├── DTOs/
│   └── TaskApiModel.cs          — DTO для API (System.Text.Json)
├── Converters/
│   └── BoolConverters.cs        — 3 конвертера для XAML
├── Platforms/
│   ├── Android/Services/
│   │   ├── NotificationService.cs — Android уведомления (AlarmManager) (КТ-6)
│   │   └── BiometricService.cs    — Android биометрия (BiometricPrompt) (КТ-6)
│   └── Windows/Services/
│       ├── NotificationService.cs — Windows toast (ToastNotificationManager) (КТ-6)
│       └── BiometricService.cs    — Windows Hello (UserConsentVerifier) (КТ-6)
├── AppShell.xaml(.cs)           — Shell навигация + Routing.RegisterRoute
└── MauiProgram.cs               — DI-контейнер
```

**Data flow:**
```
View (XAML)
  ↕ Bindings
ViewModel (ObservableCollection, ICommand)
  ↕ DI
SyncTaskRepository
  ├─→ TaskApiService (HTTP/Polly) → jsonplaceholder.typicode.com
  └─→ SQLiteTaskRepository (sqlite-net-pcl) → tasks.db
```

---

## Технологии

| Технология | Версия | Назначение |
|------------|--------|------------|
| .NET | 10.0 | Runtime |
| .NET MAUI | 10.0 | UI Framework |
| sqlite-net-pcl | latest | Локальная БД |
| SQLitePCLRaw.bundle_green | latest | SQLite native driver |
| System.Text.Json | built-in | JSON сериализация |
| Microsoft.Extensions.Http.Polly | latest | Retry-политики |

---

## Запуск проекта

### Требования

```
.NET SDK 10.0+
MAUI workload: dotnet workload install maui
```

### Установка и запуск

```bash
# Клонировать репозиторий
git clone <repo-url>
cd .NET-MAUI/TaskManager

# Восстановить пакеты
dotnet restore src/TaskManager/TaskManager.csproj

# Сборка и запуск — Windows
dotnet build src/TaskManager/TaskManager.csproj -f net10.0-windows10.0.19041.0 -t:Run

# Сборка — Android
dotnet build src/TaskManager/TaskManager.csproj -f net10.0-android -t:Run
```

### Поддерживаемые платформы

| Платформа | Статус | Примечание |
|-----------|--------|-----------|
| Windows | ✅ | Проверено, сборка без ошибок |
| Android | ✅ | Сборка без ошибок |

---

## Структура файлов проекта

```
TaskManager/
├── README.md
└── src/
    └── TaskManager/
        ├── TaskManager.csproj
        ├── App.xaml(.cs)
        ├── AppShell.xaml(.cs)
        ├── MauiProgram.cs
        ├── Models/TaskItem.cs
        ├── ViewModels/
        │   ├── BaseViewModel.cs
        │   ├── RelayCommand.cs
        │   ├── TaskListViewModel.cs
        │   └── TaskDetailViewModel.cs
        ├── Views/
        │   ├── TaskListPage.xaml(.cs)
        │   └── TaskDetailPage.xaml(.cs)
        ├── Data/
        │   ├── ITaskRepository.cs
        │   ├── SQLiteTaskRepository.cs
        │   └── SyncTaskRepository.cs
        ├── Services/
        │   ├── ITaskApiService.cs
        │   ├── TaskApiService.cs
        │   ├── CsvExportService.cs
        │   ├── ICameraService.cs
        │   ├── CameraService.cs
        │   ├── ILocationService.cs
        │   ├── LocationService.cs
        │   ├── INotificationService.cs
        │   └── IBiometricService.cs
        ├── DTOs/TaskApiModel.cs
        ├── Converters/BoolConverters.cs
        ├── Platforms/
        │   ├── Android/Services/
        │   │   ├── NotificationService.cs
        │   │   └── BiometricService.cs
        │   └── Windows/Services/
        │       ├── NotificationService.cs
        │       └── BiometricService.cs
        └── Resources/
            ├── AppIcon/appicon.svg, appiconfg.svg
            ├── Splash/splash.svg
            └── Styles/Colors.xaml, Styles.xaml
```
