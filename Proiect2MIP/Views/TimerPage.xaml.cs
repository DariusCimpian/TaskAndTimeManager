using Proiect2MIP.ViewModels;

namespace Proiect2MIP.Views;

public partial class TimerPage : ContentPage
{
    public TimerPage(TimerViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    // Aceast? metod? se execut? de fiecare dat? când intri pe pagin?
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is TimerViewModel vm)
        {
            // Încarc? materiile din baza de date
            await vm.InitializeCommand.ExecuteAsync(null);
        }
    }
}