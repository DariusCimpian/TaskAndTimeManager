using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Proiect2MIP.Models;

// Facem clasa 'partial' și moștenim ObservableObject pentru ca bifa să se actualizeze vizual corect
public partial class StudyTask : ObservableObject
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Title { get; set; }

    public int SubjectId { get; set; }

    // Folosim ObservableProperty pentru IsCompleted ca să reacționeze interfața instant
    [ObservableProperty]
    private bool _isCompleted;

    // Proprietate nouă pentru afișare (Nu o salvăm în baza de date)
    [Ignore]
    public string SubjectName { get; set; }

    [Ignore]
    public string SubjectColor { get; set; } = "#000000"; // Default negru
}