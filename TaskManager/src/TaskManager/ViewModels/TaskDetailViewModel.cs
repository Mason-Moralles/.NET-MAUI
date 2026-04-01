using System.Windows.Input;
using TaskManager.Data;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.ViewModels;

public class TaskDetailViewModel : BaseViewModel
{
    private readonly ITaskRepository _repository;
    private readonly ICameraService _cameraService;
    private readonly ILocationService _locationService;
    private readonly INotificationService? _notificationService;
    private readonly IBiometricService? _biometricService;
    private bool _saved;

    private TaskItem _currentTask = new();
    private bool _isNewTask;

    public TaskItem CurrentTask
    {
        get => _currentTask;
        set => SetProperty(ref _currentTask, value);
    }

    public bool IsNewTask
    {
        get => _isNewTask;
        set => SetProperty(ref _isNewTask, value);
    }

    // Редактируемые поля
    private string _taskTitle = string.Empty;
    public string TaskTitle
    {
        get => _taskTitle;
        set => SetProperty(ref _taskTitle, value);
    }

    private string _taskDescription = string.Empty;
    public string TaskDescription
    {
        get => _taskDescription;
        set => SetProperty(ref _taskDescription, value);
    }

    private DateTime _taskDueDate = DateTime.Today.AddDays(7);
    public DateTime TaskDueDate
    {
        get => _taskDueDate;
        set => SetProperty(ref _taskDueDate, value);
    }

    private bool _taskIsCompleted;
    public bool TaskIsCompleted
    {
        get => _taskIsCompleted;
        set => SetProperty(ref _taskIsCompleted, value);
    }

    private int _selectedPriorityIndex = 1;
    public int SelectedPriorityIndex
    {
        get => _selectedPriorityIndex;
        set => SetProperty(ref _selectedPriorityIndex, value);
    }

    // КТ-6: Платформенные данные
    private string? _photoPath;
    public string? PhotoPath
    {
        get => _photoPath;
        set
        {
            if (SetProperty(ref _photoPath, value))
                OnPropertyChanged(nameof(HasPhoto));
        }
    }

    private string? _locationName;
    public string? LocationName
    {
        get => _locationName;
        set
        {
            if (SetProperty(ref _locationName, value))
                OnPropertyChanged(nameof(LocationDisplayText));
        }
    }

    public bool HasPhoto => !string.IsNullOrEmpty(PhotoPath) && File.Exists(PhotoPath);
    public string LocationDisplayText => string.IsNullOrEmpty(LocationName)
        ? "📍 Место не указано"
        : $"📍 {LocationName}";

    public bool IsBiometricAvailable => _biometricService?.IsAvailable ?? false;
    public bool IsNotificationAvailable => _notificationService != null;

    // Команды
    public ICommand SaveCommand { get; }
    public ICommand ToggleCompletedCommand { get; }
    public ICommand GoBackCommand { get; }

    // КТ-6: Платформенные команды
    public ICommand TakePhotoCommand { get; }
    public ICommand PickPhotoCommand { get; }
    public ICommand GetLocationCommand { get; }
    public ICommand SetReminderCommand { get; }
    public ICommand BiometricAuthCommand { get; }

    public TaskDetailViewModel(
        ITaskRepository repository,
        ICameraService cameraService,
        ILocationService locationService,
        IServiceProvider serviceProvider)
    {
        _repository = repository;
        _cameraService = cameraService;
        _locationService = locationService;
        // Опциональные сервисы — могут быть не зарегистрированы на некоторых платформах
        _notificationService = serviceProvider.GetService<INotificationService>();
        _biometricService = serviceProvider.GetService<IBiometricService>();

        Title = "Детали задачи";

        // Базовые команды
        SaveCommand = new AsyncRelayCommand(OnSave);
        ToggleCompletedCommand = new RelayCommand(() => TaskIsCompleted = !TaskIsCompleted);
        GoBackCommand = new AsyncRelayCommand(async () => await Shell.Current.GoToAsync(".."));

        // Платформенные команды
        TakePhotoCommand = new AsyncRelayCommand(OnTakePhoto);
        PickPhotoCommand = new AsyncRelayCommand(OnPickPhoto);
        GetLocationCommand = new AsyncRelayCommand(OnGetLocation);
        SetReminderCommand = new AsyncRelayCommand(OnSetReminder);
        BiometricAuthCommand = new AsyncRelayCommand(OnBiometricAuth);
    }

    public void LoadTask(TaskItem? task)
    {
        if (task is null || task.Id == 0)
        {
            IsNewTask = true;
            Title = "Новая задача";
            CurrentTask = new TaskItem();
            TaskTitle = string.Empty;
            TaskDescription = string.Empty;
            TaskDueDate = DateTime.Today.AddDays(7);
            TaskIsCompleted = false;
            SelectedPriorityIndex = 1;
            PhotoPath = null;
            LocationName = null;
        }
        else
        {
            IsNewTask = false;
            Title = "Редактирование";
            CurrentTask = task;
            TaskTitle = task.Title;
            TaskDescription = task.Description;
            TaskDueDate = task.DueDate;
            TaskIsCompleted = task.IsCompleted;
            SelectedPriorityIndex = (int)task.Priority;
            PhotoPath = task.PhotoPath;
            LocationName = task.LocationName;
        }
    }

    // КТ-5: IsBusy при сохранении — сохраняем через репозиторий напрямую
    private async Task OnSave()
    {
        if (string.IsNullOrWhiteSpace(TaskTitle))
        {
            await Shell.Current.DisplayAlertAsync("Ошибка", "Введите название задачи", "OK");
            return;
        }

        IsBusy = true;
        try
        {
            ApplyFieldsToTask();
            await _repository.SaveTaskAsync(CurrentTask);
            _saved = true;
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Ошибка", $"Не удалось сохранить: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ApplyFieldsToTask()
    {
        CurrentTask.Title = TaskTitle;
        CurrentTask.Description = TaskDescription;
        CurrentTask.DueDate = TaskDueDate;
        CurrentTask.IsCompleted = TaskIsCompleted;
        CurrentTask.Priority = (TaskPriority)SelectedPriorityIndex;
        CurrentTask.PhotoPath = PhotoPath;
        CurrentTask.LocationName = LocationName;
        CurrentTask.UpdatedAt = DateTime.UtcNow;
    }

    // КТ-6: Сделать фото
    private async Task OnTakePhoto()
    {
        if (!_cameraService.IsCameraAvailable)
        {
            await Shell.Current.DisplayAlertAsync("Камера", "Камера недоступна — используйте выбор из галереи", "OK");
            await OnPickPhoto();
            return;
        }

        IsBusy = true;
        try
        {
            var path = await _cameraService.CapturePhotoAsync();
            if (path != null)
            {
                PhotoPath = path;
                await Shell.Current.DisplayAlertAsync("Фото", "Фото прикреплено к задаче ✓", "OK");
            }
        }
        finally { IsBusy = false; }
    }

    // КТ-6: Выбрать фото из галереи
    private async Task OnPickPhoto()
    {
        IsBusy = true;
        try
        {
            var path = await _cameraService.PickPhotoAsync();
            if (path != null)
            {
                PhotoPath = path;
                await Shell.Current.DisplayAlertAsync("Фото", "Фото прикреплено к задаче ✓", "OK");
            }
        }
        finally { IsBusy = false; }
    }

    // КТ-6: Получить геолокацию
    private async Task OnGetLocation()
    {
        IsBusy = true;
        try
        {
            var location = await _locationService.GetCurrentLocationAsync();
            if (location != null)
            {
                LocationName = location.DisplayName;
                await Shell.Current.DisplayAlertAsync(
                    "Геолокация",
                    $"Координаты получены:\n{location.DisplayName}",
                    "OK");
            }
            else
            {
                await Shell.Current.DisplayAlertAsync(
                    "Геолокация",
                    "Не удалось получить местоположение. Проверьте разрешения и GPS.",
                    "OK");
            }
        }
        finally { IsBusy = false; }
    }

    // КТ-6: Запланировать напоминание
    private async Task OnSetReminder()
    {
        if (_notificationService == null)
        {
            await Shell.Current.DisplayAlertAsync("Уведомления", "Сервис уведомлений недоступен на этой платформе", "OK");
            return;
        }

        var title = string.IsNullOrWhiteSpace(TaskTitle) ? "Задача" : TaskTitle;
        await _notificationService.ScheduleNotificationAsync(
            id: CurrentTask.Id == 0 ? Environment.TickCount : CurrentTask.Id,
            title: $"⏰ Напоминание: {title}",
            message: $"Срок: {TaskDueDate:dd.MM.yyyy}",
            scheduledTime: TaskDueDate.Date.AddHours(9)); // Напоминание в 9:00 в день срока

        await Shell.Current.DisplayAlertAsync(
            "Напоминание",
            $"Уведомление запланировано на {TaskDueDate:dd.MM.yyyy} в 09:00",
            "OK");
    }

    // КТ-6: Биометрическая аутентификация
    private async Task OnBiometricAuth()
    {
        if (_biometricService == null || !_biometricService.IsAvailable)
        {
            await Shell.Current.DisplayAlertAsync(
                "Биометрия",
                "Биометрическая аутентификация недоступна на этом устройстве",
                "OK");
            return;
        }

        var success = await _biometricService.AuthenticateAsync(
            $"Подтвердите личность для работы с задачей \"{TaskTitle}\"");

        await Shell.Current.DisplayAlertAsync(
            "Биометрия",
            success ? "✅ Аутентификация успешна" : "❌ Аутентификация не пройдена",
            "OK");
    }

    /// <summary>Была ли задача уже сохранена через OnSave.</summary>
    public bool WasSaved => _saved;

    public TaskItem GetUpdatedTask() => CurrentTask;
}
