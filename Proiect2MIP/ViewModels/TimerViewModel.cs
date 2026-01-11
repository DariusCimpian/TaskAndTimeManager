using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proiect2MIP.Models;
using Proiect2MIP.Services;

namespace Proiect2MIP.ViewModels;

public partial class TimerViewModel : ObservableObject
{
    private readonly DatabaseService _databaseService;
    private IDispatcherTimer _timer;
    private TimeSpan _remainingTimeSpan;

    public TimerViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
        AvailableSubjects = new ObservableCollection<Subject>();

        // 1. Încărcăm duratele salvate (sau valori standard)
        FocusMinutes = Preferences.Get("FocusMinutes", 25);
        BreakMinutes = Preferences.Get("BreakMinutes", 5);

        // 2. Setări inițiale
        IsBreakMode = false;
        _remainingTimeSpan = TimeSpan.FromMinutes(FocusMinutes);
        UpdateTimeDisplay();

        _timer = Application.Current.Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += OnTimerTick;
    }

    // --- PROPRIETĂȚI ---

    [ObservableProperty]
    private string _timeDisplay;

    [ObservableProperty]
    private double _progress = 1.0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotRunning))] // Actualizează UI când pornește/oprește
    private bool _isRunning;
    public bool IsNotRunning => !IsRunning;

    [ObservableProperty]
    private string _startStopButtonText = "Start";

    [ObservableProperty]
    private bool _isBreakMode; // True = Pauză, False = Studiu

    // Culori și Texte Dinamice
    public string CurrentModeColor => IsBreakMode ? "#2ECC71" : "#E67E22"; // Verde sau Portocaliu
    public string CurrentModeText => IsBreakMode ? "Mod Pauză" : "Mod Studiu";

    // Setări Durată
    [ObservableProperty]
    private int _focusMinutes;

    [ObservableProperty]
    private int _breakMinutes;

    // Selector Materie
    [ObservableProperty]
    private ObservableCollection<Subject> _availableSubjects;

    [ObservableProperty]
    private Subject _selectedSubject;

    // --- METODE PENTRU SETĂRI (Se apelează când tragi de Slider) ---

    partial void OnFocusMinutesChanged(int value)
    {
        Preferences.Set("FocusMinutes", value);
        if (!IsBreakMode && !IsRunning)
        {
            _remainingTimeSpan = TimeSpan.FromMinutes(value);
            UpdateTimeDisplay();
        }
    }

    partial void OnBreakMinutesChanged(int value)
    {
        Preferences.Set("BreakMinutes", value);
        if (IsBreakMode && !IsRunning)
        {
            _remainingTimeSpan = TimeSpan.FromMinutes(value);
            UpdateTimeDisplay();
        }
    }

    // --- LOGICA TIMER ---

    private void OnTimerTick(object sender, EventArgs e)
    {
        _remainingTimeSpan = _remainingTimeSpan.Subtract(TimeSpan.FromSeconds(1));
        UpdateTimeDisplay();

        var totalMinutes = IsBreakMode ? BreakMinutes : FocusMinutes;
        Progress = _remainingTimeSpan.TotalSeconds / (totalMinutes * 60.0);

        if (_remainingTimeSpan.TotalSeconds <= 0)
        {
            StopTimer();
            if (IsBreakMode)
            {
                Shell.Current.DisplayAlert("Gata Pauza!", "Înapoi la treabă.", "OK");
                SetMode(false);
            }
            else
            {
                SessionCompletedAsync();
            }
        }
    }

    private async void SessionCompletedAsync()
    {
        try { HapticFeedback.Perform(HapticFeedbackType.LongPress); } catch { }

        // Salvăm doar dacă e selectată o materie
        if (SelectedSubject != null)
        {
            var session = new StudySession
            {
                SubjectId = SelectedSubject.Id,
                EndTime = DateTime.Now,
                StartTime = DateTime.Now.Subtract(TimeSpan.FromMinutes(FocusMinutes))
            };
            await _databaseService.SaveSessionAsync(session);
        }

        bool takeBreak = await Shell.Current.DisplayAlert("Felicitări!", "Sesiune finalizată! Iei o pauză?", "Da", "Nu");
        if (takeBreak) SetMode(true);
        else ResetTimer();
    }

    private void UpdateTimeDisplay() => TimeDisplay = _remainingTimeSpan.ToString(@"mm\:ss");

    private void StopTimer()
    {
        _timer.Stop();
        IsRunning = false;
        StartStopButtonText = "Start";
    }

    private void SetMode(bool isBreak)
    {
        StopTimer();
        IsBreakMode = isBreak;
        OnPropertyChanged(nameof(CurrentModeColor));
        OnPropertyChanged(nameof(CurrentModeText));
        _remainingTimeSpan = TimeSpan.FromMinutes(IsBreakMode ? BreakMinutes : FocusMinutes);
        Progress = 1.0;
        UpdateTimeDisplay();
    }

    // --- COMENZI ---

    [RelayCommand]
    void ToggleMode() => SetMode(!IsBreakMode);

    [RelayCommand]
    void ResetTimer()
    {
        StopTimer();
        _remainingTimeSpan = TimeSpan.FromMinutes(IsBreakMode ? BreakMinutes : FocusMinutes);
        Progress = 1.0;
        UpdateTimeDisplay();
    }

    [RelayCommand]
    async Task ToggleTimerAsync()
    {
        // Validare: Nu poți începe fără materie (decât dacă e pauză)
        if (!IsBreakMode && SelectedSubject == null)
        {
            await Shell.Current.DisplayAlert("Eroare", "Te rog alege o materie din listă!", "OK");
            return;
        }

        if (IsRunning)
        {
            StopTimer();
            StartStopButtonText = "Continuă";
        }
        else
        {
            IsRunning = true;
            StartStopButtonText = "Pauză";
            _timer.Start();
        }
    }

    // Încărcarea materiilor (critică)
    [RelayCommand]
    async Task InitializeAsync()
    {
        var subjects = await _databaseService.GetSubjectsAsync();
        AvailableSubjects.Clear();
        foreach (var sub in subjects) AvailableSubjects.Add(sub);

        // Selectăm automat prima materie dacă există (ca să nu fie null)
        if (AvailableSubjects.Count > 0 && SelectedSubject == null)
        {
            SelectedSubject = AvailableSubjects[0];
        }
    }
}