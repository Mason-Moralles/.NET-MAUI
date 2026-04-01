using TaskManager.ViewModels;

namespace TaskManager.Views;

[QueryProperty(nameof(TaskId), "taskId")]
public partial class TaskDetailPage : ContentPage
{
    private readonly TaskDetailViewModel _viewModel;
    private readonly TaskListViewModel _listViewModel;

    public string TaskId
    {
        set
        {
            if (int.TryParse(value, out var id))
            {
                var task = _listViewModel.GetTaskById(id);
                _viewModel.LoadTask(task);
            }
        }
    }

    public TaskDetailPage(TaskDetailViewModel detailViewModel, TaskListViewModel listViewModel)
    {
        InitializeComponent();
        _viewModel = detailViewModel;
        _listViewModel = listViewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();
        // Если задача уже сохранена через кнопку «Сохранить» — только обновляем список
        if (_viewModel.WasSaved)
        {
            await _listViewModel.LoadTasksAsync();
        }
    }
}
