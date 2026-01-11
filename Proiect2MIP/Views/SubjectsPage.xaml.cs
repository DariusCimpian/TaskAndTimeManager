using Proiect2MIP.ViewModels;

namespace Proiect2MIP.Views;

public partial class SubjectsPage : ContentPage
{
    public SubjectsPage(SubjectsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SubjectsViewModel vm)
        {
           
            await vm.LoadSubjectsCommand.ExecuteAsync(null);
        }
    }
}