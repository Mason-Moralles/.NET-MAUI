using System.Collections.ObjectModel;
using System.Windows.Input;
using TaskManager.Data;
using TaskManager.Models;
using TaskManager.Services;
using Microsoft.Extensions.DependencyInjection;

namespace TaskManager.ViewModels;

public class TaskListViewModel : BaseViewModel
{
    private readonly ITaskRepository _repository;
    private readonly CsvExportService _csvService;
    private readonly IBiometricService? _biometricService;
    private List<TaskItem> _allTasks = [];
    private ObservableCollection<TaskItem> _tasks = [];
    private TaskItem? _selectedTask;
    private string _searchText = string.Empty;
    private bool _showCompletedOnly;

    public ObservableCollection<TaskItem> Tasks
    {
        get => _tasks;
        set => SetProperty(ref _tasks, value);
    }

    public TaskItem? SelectedTask
    {
        get => _selectedTask;
        set => SetProperty(ref _selectedTask, value);
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                ApplyFilter();
        }
    }

    public bool ShowCompletedOnly
    {
        get => _showCompletedOnly;
        set
        {
            if (SetProperty(ref _showCompletedOnly, value))
                ApplyFilter();
        }
    }

    public ICommand LoadTasksCommand { get; }
    public ICommand SelectTaskCommand { get; }
    public ICommand AddTaskCommand { get; }
    public ICommand ToggleFilterCommand { get; }
    public ICommand DeleteTaskCommand { get; }
    public ICommand DeleteAllTasksCommand { get; }
    public ICommand CompleteTaskCommand { get; }
    public ICommand ExportCsvCommand { get; }
    public ICommand ImportCsvCommand { get; }

    public TaskListViewModel(ITaskRepository repository, CsvExportService csvService, IServiceProvider serviceProvider)
    {
        _repository = repository;
        _csvService = csvService;
        _biometricService = serviceProvider.GetService<IBiometricService>();
        Title = "Мои задачи";

        LoadTasksCommand = new AsyncRelayCommand(LoadTasksAsync);
        SelectTaskCommand = new AsyncRelayCommand(OnTaskSelected);
        AddTaskCommand = new AsyncRelayCommand(OnAddTask);
        ToggleFilterCommand = new RelayCommand(() => ShowCompletedOnly = !ShowCompletedOnly);
        DeleteTaskCommand = new AsyncRelayCommand(OnDeleteTask);
        DeleteAllTasksCommand = new AsyncRelayCommand(OnDeleteAllTasks);
        CompleteTaskCommand = new AsyncRelayCommand(OnCompleteTask);
        ExportCsvCommand = new AsyncRelayCommand(OnExportCsv);
        ImportCsvCommand = new AsyncRelayCommand(OnImportCsv);
    }

    public async Task LoadTasksAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            _allTasks = await _repository.GetAllTasksAsync();
            ApplyFilter();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Ошибка", $"Не удалось загрузить задачи: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ApplyFilter()
    {
        var filtered = _allTasks.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            filtered = filtered.Where(t =>
                t.Title.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase) ||
                t.Description.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase));
        }

        if (ShowCompletedOnly)
        {
            filtered = filtered.Where(t => t.IsCompleted);
        }

        Tasks = new ObservableCollection<TaskItem>(filtered.OrderBy(t => t.IsCompleted).ThenBy(t => t.DueDate));
    }

    private async Task OnTaskSelected(object? parameter)
    {
        if (SelectedTask is null) return;
        await Shell.Current.GoToAsync($"taskDetail?taskId={SelectedTask.Id}");
        SelectedTask = null;
    }

    private async Task OnAddTask(object? parameter)
    {
        await Shell.Current.GoToAsync("taskDetail?taskId=0");
    }

    private async Task OnDeleteTask(object? parameter)
    {
        if (parameter is TaskItem task)
        {
            bool confirm = await Shell.Current.DisplayAlertAsync("Удаление", $"Удалить задачу \"{task.Title}\"?", "Да", "Нет");
            if (confirm)
            {
                await _repository.DeleteTaskAsync(task);
                await LoadTasksAsync();
            }
        }
    }

    private async Task OnDeleteAllTasks(object? parameter)
    {
        if (!_allTasks.Any())
        {
            await Shell.Current.DisplayAlertAsync("Информация", "Нет задач для удаления", "OK");
            return;
        }

        // Биометрическая проверка перед массовым удалением
        if (_biometricService is { IsAvailable: true })
        {
            var authenticated = await _biometricService.AuthenticateAsync("Подтвердите удаление всех задач");
            if (!authenticated)
            {
                await Shell.Current.DisplayAlertAsync("Отмена", "Биометрическая проверка не пройдена", "OK");
                return;
            }
        }

        bool confirm = await Shell.Current.DisplayAlertAsync("Удаление", "Удалить ВСЕ задачи? Это действие необратимо.", "Да, удалить все", "Отмена");
        if (confirm)
        {
            foreach (var task in _allTasks.ToList())
            {
                await _repository.DeleteTaskAsync(task);
            }
            await LoadTasksAsync();
        }
    }

    private async Task OnCompleteTask(object? parameter)
    {
        if (parameter is TaskItem task)
        {
            task.IsCompleted = true;
            task.UpdatedAt = DateTime.UtcNow;
            await _repository.SaveTaskAsync(task);
            await LoadTasksAsync();
        }
    }

    private async Task OnExportCsv(object? parameter)
    {
        try
        {
            var allTasks = await _repository.GetAllTasksAsync();
            var filePath = await _csvService.ExportTasksAsync(allTasks);
            await Shell.Current.DisplayAlertAsync("Экспорт", $"Задачи экспортированы в:\n{filePath}", "OK");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Ошибка", $"Ошибка экспорта: {ex.Message}", "OK");
        }
    }

    private async Task OnImportCsv(object? parameter)
    {
        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Выберите CSV файл",
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, new[] { ".csv" } },
                    { DevicePlatform.Android, new[] { "text/csv" } }
                })
            });

            if (result == null) return;

            var importedTasks = await _csvService.ImportTasksAsync(result.FullPath);
            foreach (var task in importedTasks)
            {
                await _repository.SaveTaskAsync(task);
            }

            await LoadTasksAsync();
            await Shell.Current.DisplayAlertAsync("Импорт", $"Импортировано задач: {importedTasks.Count}", "OK");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Ошибка", $"Ошибка импорта: {ex.Message}", "OK");
        }
    }

    public TaskItem? GetTaskById(int id) => _allTasks.FirstOrDefault(t => t.Id == id);

    public async Task SaveTaskAsync(TaskItem task)
    {
        await _repository.SaveTaskAsync(task);
        await LoadTasksAsync();
    }
}
