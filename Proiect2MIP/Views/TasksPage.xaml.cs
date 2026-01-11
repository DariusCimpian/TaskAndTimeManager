using Proiect2MIP.ViewModels;

namespace Proiect2MIP.Views;

public partial class TasksPage : ContentPage
{
    // Constructorul prime?te ViewModel-ul prin "Dependency Injection"
    public TasksPage(TasksViewModel vm)
    {
        InitializeComponent(); // Aceast? metod? leag? codul C# de designul XAML
        BindingContext = vm;   // Aici set?m sursa de date pentru pagina
    }

    // Aceast? metod? se execut? automat când pagina devine vizibil? pe ecran
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Verific?m dac? BindingContext-ul este corect setat
        if (BindingContext is TasksViewModel vm)
        {
            // Apel?m comanda 'Initialize' din ViewModel.
            // Aceasta va înc?rca materiile în Picker ?i Task-urile din baza de date.
            // Not?: Dac? în ViewModel metoda e 'InitializeAsync', comanda generat? e 'InitializeCommand'.
            await vm.InitializeCommand.ExecuteAsync(null);
        }
    }
}