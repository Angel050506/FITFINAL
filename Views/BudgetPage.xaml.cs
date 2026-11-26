using FITFINAL.Services;
using FITFINAL.ViewModels;

namespace FITFINAL.Views;

public partial class BudgetPage : ContentPage
{
    public BudgetPage()
    {
        InitializeComponent();

        BindingContext = new BudgetViewModel(DataService.Instance);
    }
}