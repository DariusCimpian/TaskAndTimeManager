using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proiect2MIP.Models;
using Proiect2MIP.Services;

namespace Proiect2MIP.ViewModels;

public partial class SubjectsViewModel : ObservableObject
{
    private readonly DatabaseService _databaseService;

    public SubjectsViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;

        // Inițializăm lista goală
        Subjects = new ObservableCollection<Subject>();
    }

    // --- PROPRIETĂȚI OBSERVABILE (legate de UI) ---

    // Lista de materii care va fi afișată în CollectionView
    [ObservableProperty]
    ObservableCollection<Subject> subjects;

    // Proprietăți pentru câmpurile de input (Adăugare/Editare)
    [ObservableProperty]
    string nameInput;

    [ObservableProperty]
    string colorInput = "#3498DB"; // O culoare default (Albastru)

    // Ținem minte dacă edităm o materie existentă
    [ObservableProperty]
    Subject selectedSubject;

    [ObservableProperty]
    bool isBusy;

    // --- COMENZI (Acțiunile butoanelor) ---

    // 1. Încărcarea datelor (apelată la OnAppearing)
    [RelayCommand]
    async Task LoadSubjectsAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            var subjectsList = await _databaseService.GetSubjectsAsync();

            if (Subjects.Count > 0)
                Subjects.Clear();

            foreach (var subject in subjectsList)
                Subjects.Add(subject);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Eroare", $"Nu s-au putut încărca materiile: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    // 2. Salvarea (Adăugare sau Actualizare)
    [RelayCommand]
    async Task SaveSubjectAsync()
    {
        if (string.IsNullOrWhiteSpace(NameInput))
        {
            await Shell.Current.DisplayAlert("Eroare", "Te rog introdu un nume pentru materie.", "OK");
            return;
        }

        if (IsBusy) return;

        try
        {
            IsBusy = true;

            // Construim obiectul
            var subjectToSave = new Subject
            {
                Name = NameInput,
                Color = ColorInput
            };

            // Dacă avem un SelectedSubject, înseamnă că suntem în mod de EDITARE
            if (SelectedSubject != null)
            {
                subjectToSave.Id = SelectedSubject.Id; // Păstrăm ID-ul vechi

                // Actualizăm în DB
                await _databaseService.SaveSubjectAsync(subjectToSave);

                // Actualizăm și în lista din UI (ca să nu reîncărcăm tot)
                var index = Subjects.IndexOf(SelectedSubject);
                Subjects[index] = subjectToSave;

                // Resetăm selecția
                SelectedSubject = null;
            }
            else
            {
                // Mod ADĂUGARE (Id este 0 implicit)
                await _databaseService.SaveSubjectAsync(subjectToSave);
                Subjects.Add(subjectToSave);
            }

            // Resetăm câmpurile de input
            NameInput = string.Empty;
            ColorInput = "#3498DB";
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Eroare", $"Nu s-a putut salva: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    // 3. Ștergerea
    [RelayCommand]
    async Task DeleteSubjectAsync(Subject subject)
    {
        if (subject == null) return;

        bool confirm = await Shell.Current.DisplayAlert("Confirmare",
            $"Ești sigur că vrei să ștergi '{subject.Name}'?", "DA", "NU");

        if (!confirm) return;

        try
        {
            IsBusy = true;
            await _databaseService.DeleteSubjectAsync(subject);
            Subjects.Remove(subject);

            // Dacă ștergem elementul pe care tocmai îl editam, curățăm input-urile
            if (SelectedSubject == subject)
            {
                SelectedSubject = null;
                NameInput = string.Empty;
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Eroare", "Ștergerea a eșuat.", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    // 4. Selectarea pentru editare (Când dai tap pe un element din listă)
    [RelayCommand]
    void SetEditMode(Subject subject)
    {
        SelectedSubject = subject;
        NameInput = subject.Name;
        ColorInput = subject.Color;
    }

    // 5. Anulare editare (Buton "Cancel")
    [RelayCommand]
    void ClearSelection()
    {
        SelectedSubject = null;
        NameInput = string.Empty;
        ColorInput = "#3498DB";
    }
}