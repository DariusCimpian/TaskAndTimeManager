using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proiect2MIP.Models;
using Proiect2MIP.Services;

namespace Proiect2MIP.ViewModels;

[QueryProperty(nameof(FilterSubjectId), "SubjectId")]
public partial class TasksViewModel : ObservableObject
{
    private readonly DatabaseService _databaseService;
    private List<StudyTask> _allTasksCache = new(); // Lista completă (ascunsă)

    public TasksViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
        Tasks = new ObservableCollection<StudyTask>();
        AvailableSubjects = new ObservableCollection<Subject>();
        _filterStatusIndex = 0; // Default: Toate
    }

    // --- PROPRIETĂȚI ---

    [ObservableProperty]
    private ObservableCollection<StudyTask> _tasks;

    [ObservableProperty]
    private ObservableCollection<Subject> _availableSubjects;

    [ObservableProperty]
    private string _newTaskTitle;

    [ObservableProperty]
    private Subject _selectedSubjectForTask;

    [ObservableProperty]
    private int _filterSubjectId;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _searchText;
    partial void OnSearchTextChanged(string value) => ApplyFilters();

    // 0 = Toate, 1 = Active, 2 = Finalizate
    [ObservableProperty]
    private int _filterStatusIndex;
    partial void OnFilterStatusIndexChanged(int value) => ApplyFilters();

    // --- METODE ---

    [RelayCommand]
    async Task InitializeAsync()
    {
        IsBusy = true;
        await LoadSubjectsAsync();
        await LoadTasksAsync();
        IsBusy = false;
    }

    async Task LoadSubjectsAsync()
    {
        var subjects = await _databaseService.GetSubjectsAsync();
        AvailableSubjects.Clear();
        foreach (var s in subjects) AvailableSubjects.Add(s);

        if (FilterSubjectId != 0)
            SelectedSubjectForTask = AvailableSubjects.FirstOrDefault(s => s.Id == FilterSubjectId);
    }

    async Task LoadTasksAsync()
    {
        _allTasksCache.Clear();

        // 1. Luăm task-urile din DB
        List<StudyTask> dbTasks;
        if (FilterSubjectId != 0)
            dbTasks = await _databaseService.GetTasksBySubjectAsync(FilterSubjectId);
        else
            dbTasks = await _databaseService.GetTasksAsync();

        // 2. IMPORTANT: "Lipim" numele materiei de fiecare task
        var subjects = await _databaseService.GetSubjectsAsync();
        foreach (var task in dbTasks)
        {
            var subj = subjects.FirstOrDefault(s => s.Id == task.SubjectId);
            if (subj != null)
            {
                task.SubjectName = subj.Name;
                task.SubjectColor = subj.Color;
            }
            else
            {
                task.SubjectName = "General";
            }
        }

        _allTasksCache.AddRange(dbTasks);
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        IEnumerable<StudyTask> filteredQuery = _allTasksCache;

        // 1. Filtru Text
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            filteredQuery = filteredQuery.Where(t =>
                t.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                (t.SubjectName != null && t.SubjectName.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));
        }

        // 2. Filtru Status (Aici era problema)
        switch (FilterStatusIndex)
        {
            case 0: // Toate (Nu filtrăm nimic după status)
                break;
            case 1: // Active (Doar cele nebifate -> IsCompleted == false)
                filteredQuery = filteredQuery.Where(t => !t.IsCompleted);
                break;
            case 2: // Gata (Doar cele bifate -> IsCompleted == true)
                filteredQuery = filteredQuery.Where(t => t.IsCompleted);
                break;
        }

        // Actualizăm lista vizibilă
        Tasks.Clear();
        foreach (var task in filteredQuery)
        {
            Tasks.Add(task);
        }
    }

    [RelayCommand]
    async Task AddTaskAsync()
    {
        if (string.IsNullOrWhiteSpace(NewTaskTitle) || SelectedSubjectForTask == null)
        {
            await Shell.Current.DisplayAlert("Eroare", "Scrie titlul și alege materia!", "OK");
            return;
        }

        var newTask = new StudyTask
        {
            Title = NewTaskTitle,
            SubjectId = SelectedSubjectForTask.Id,
            IsCompleted = false,
            SubjectName = SelectedSubjectForTask.Name, // Setăm manual pt afișare imediată
            SubjectColor = SelectedSubjectForTask.Color
        };

        await _databaseService.SaveTaskAsync(newTask);

        // Adăugăm la cache și reîmprospătăm
        _allTasksCache.Add(newTask);
        ApplyFilters();

        NewTaskTitle = string.Empty;
    }

    [RelayCommand]
    async Task ToggleCompleteAsync(StudyTask task)
    {
        if (task == null) return;

        // 1. Salvăm în DB starea nouă
        await _databaseService.SaveTaskAsync(task);

        // 2. Dacă suntem pe filtrul "Toate", nu facem nimic (rămâne bifat vizual).
        //    Dacă suntem pe "Active" sau "Gata", trebuie să reîmprospătăm lista ca să dispară/apară.
        if (FilterStatusIndex != 0)
        {
            // O mică pauză ca utilizatorul să vadă bifa înainte să dispară task-ul
            await Task.Delay(300);
            ApplyFilters();
        }
    }

    [RelayCommand]
    async Task DeleteTaskAsync(StudyTask task)
    {
        bool confirm = await Shell.Current.DisplayAlert("Ștergere", "Elimini acest task?", "Da", "Nu");
        if (!confirm) return;

        await _databaseService.DeleteTaskAsync(task);
        _allTasksCache.Remove(task);
        Tasks.Remove(task);
    }
}