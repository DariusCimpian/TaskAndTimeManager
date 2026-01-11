using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proiect2MIP.Models;
using Proiect2MIP.Services;

namespace Proiect2MIP.ViewModels;

public partial class StatsViewModel : ObservableObject
{
    private readonly DatabaseService _databaseService;

    public StatsViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
        Stats = new ObservableCollection<SubjectStat>();
    }

    [ObservableProperty]
    private ObservableCollection<SubjectStat> _stats;

    // Modificăm tipul proprietății totale ca să fie string formatat corect direct din ViewModel
    [ObservableProperty]
    private string _totalTimeFormatted;

    [ObservableProperty]
    private bool _isBusy;

    [RelayCommand]
    async Task LoadStatsAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            var sessions = await _databaseService.GetSessionsAsync();
            var subjects = await _databaseService.GetSubjectsAsync();

            Stats.Clear();
            var tempStats = new List<SubjectStat>();
            TimeSpan grandTotal = TimeSpan.Zero;

            foreach (var subject in subjects)
            {
                var subjectSessions = sessions.Where(s => s.SubjectId == subject.Id).ToList();

                TimeSpan subjectTotal = TimeSpan.Zero;
                foreach (var s in subjectSessions)
                {
                    subjectTotal += (s.EndTime - s.StartTime);
                }

                grandTotal += subjectTotal;

                // Afișăm materia chiar dacă are timp 0, sau poți pune > 0 dacă preferi
                if (subjectTotal.TotalSeconds > 10) // Ignorăm testele de 2-3 secunde
                {
                    tempStats.Add(new SubjectStat
                    {
                        Name = subject.Name,
                        Color = subject.Color,
                        TotalDuration = subjectTotal
                    });
                }
            }

            // Sortare
            tempStats = tempStats.OrderByDescending(s => s.TotalDuration).ToList();

            // Calcul Progres
            double maxMinutes = tempStats.FirstOrDefault()?.TotalDuration.TotalMinutes ?? 1;
            if (maxMinutes == 0) maxMinutes = 1;

            foreach (var stat in tempStats)
            {
                stat.Progress = stat.TotalDuration.TotalMinutes / maxMinutes;
                Stats.Add(stat);
            }

            // Formatăm Totalul General aici, folosind aceeași logică de rotunjire
            double totalMin = Math.Round(grandTotal.TotalMinutes);
            int h = (int)totalMin / 60;
            int m = (int)totalMin % 60;

            if (h > 0) TotalTimeFormatted = $"{h}h {m}m";
            else TotalTimeFormatted = $"{m}m";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

// --- CLASA CORECTATĂ PENTRU AFIȘARE ---
public class SubjectStat
{
    public string Name { get; set; }
    public string Color { get; set; }
    public TimeSpan TotalDuration { get; set; }
    public double Progress { get; set; }

    // AICI ERA PROBLEMA: Folosim Math.Round pentru a rotunji secundele la minute
    public string FormattedTime
    {
        get
        {
            // Rotunjim la cel mai apropiat minut întreg
            // 1m 50s -> devine 2m
            // 1m 10s -> devine 1m
            double totalMinutesRounded = Math.Round(TotalDuration.TotalMinutes);

            if (totalMinutesRounded < 1)
            {
                // Dacă e sub 30 secunde, arătăm totuși "< 1m" ca să nu pară 0
                return TotalDuration.TotalSeconds > 0 ? "< 1m" : "0m";
            }

            if (totalMinutesRounded < 60)
            {
                return $"{totalMinutesRounded}m";
            }
            else
            {
                int h = (int)totalMinutesRounded / 60;
                int m = (int)totalMinutesRounded % 60;
                return $"{h}h {m}m";
            }
        }
    }
}