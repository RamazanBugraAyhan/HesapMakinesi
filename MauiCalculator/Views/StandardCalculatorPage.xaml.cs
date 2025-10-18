using MauiCalculator.ViewModels;

namespace MauiCalculator.Views;

public partial class StandardCalculatorPage : ContentPage
{
    public StandardCalculatorPage(CalculatorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}