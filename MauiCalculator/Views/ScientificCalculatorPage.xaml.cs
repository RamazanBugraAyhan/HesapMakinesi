using MauiCalculator.ViewModels;

namespace MauiCalculator.Views;

public partial class ScientificCalculatorPage : ContentPage
{
    public ScientificCalculatorPage(CalculatorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}