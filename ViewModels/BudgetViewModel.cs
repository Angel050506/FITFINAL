using System;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FITFINAL.Services;

namespace FITFINAL.ViewModels
{
    public partial class BudgetViewModel : ObservableObject
    {
        private readonly DataService _dataService;

        // ============================================================
        // PROPIEDADES
        // ============================================================

        [ObservableProperty]
        private string budgetInput = string.Empty;

        [ObservableProperty]
        private decimal monthlyBudget;

        [ObservableProperty]
        private decimal monthlyExpenses;

        [ObservableProperty]
        private decimal remainingBudget;

        [ObservableProperty]
        private double budgetPercentage;

        [ObservableProperty]
        private double progressValue;

        [ObservableProperty]
        private string percentageText = "0%";

        [ObservableProperty]
        private string statusMessage = "Establece tu presupuesto mensual.";

        [ObservableProperty]
        private string statusColor = "#57B879";

        [ObservableProperty]
        private string budgetStatus = "Sin presupuesto";

        [ObservableProperty]
        private string expensesText = "$0.00";

        [ObservableProperty]
        private string remainingText = "$0.00";

        [ObservableProperty]
        private string budgetText = "$0.00";

        // ============================================================
        // CONSTRUCTOR
        // ============================================================

        public BudgetViewModel(DataService dataService)
        {
            _dataService = dataService;

            _dataService.DataChanged += OnDataChanged;

            LoadData();
        }

        // ============================================================
        // CARGAR Y ACTUALIZAR INFORMACIÓN
        // ============================================================

        private void OnDataChanged()
        {
            MainThread.BeginInvokeOnMainThread(LoadData);
        }

        public void LoadData()
        {
            MonthlyBudget = _dataService.GetMonthlyBudget();
            MonthlyExpenses = _dataService.GetMonthlyExpenses();
            RemainingBudget = _dataService.GetBudgetRemaining();

            BudgetInput = MonthlyBudget.ToString(
                "0.00",
                CultureInfo.CurrentCulture);

            BudgetText = MonthlyBudget.ToString("C2");
            ExpensesText = MonthlyExpenses.ToString("C2");
            RemainingText = RemainingBudget.ToString("C2");

            if (MonthlyBudget <= 0)
            {
                BudgetPercentage = 0;
                ProgressValue = 0;
                PercentageText = "0%";
                BudgetStatus = "Sin presupuesto";
                StatusMessage = "Establece tu presupuesto mensual.";
                StatusColor = "#57B879";
                return;
            }

            // PORCENTAJE REAL UTILIZADO
            BudgetPercentage =
                (double)(MonthlyExpenses / MonthlyBudget) * 100;

            PercentageText =
                BudgetPercentage.ToString("0.#") + "%";

            // BARRA VISUAL: máximo 100%
            ProgressValue = Math.Clamp(
                BudgetPercentage / 100,
                0,
                1);

            // ========================================================
            // ESTADOS DEL PRESUPUESTO
            // ========================================================

            if (BudgetPercentage >= 100)
            {
                BudgetStatus = "Presupuesto excedido";
                StatusMessage =
                    "¡Has superado tu presupuesto mensual!";
                StatusColor = "#E57373";
            }
            else if (BudgetPercentage >= 80)
            {
                BudgetStatus = "Presupuesto casi agotado";
                StatusMessage =
                    "¡Atención! Ya utilizaste el 80% o más de tu presupuesto.";
                StatusColor = "#FF9800";
            }
            else
            {
                BudgetStatus = "Dentro del presupuesto";
                StatusMessage =
                    "Vas bien. Mantén controlados tus gastos.";
                StatusColor = "#57B879";
            }
        }

        // ============================================================
        // GUARDAR PRESUPUESTO
        // ============================================================

        [RelayCommand]
        private async void SaveBudget()
        {
            if (!decimal.TryParse(
                    BudgetInput,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal amount))
            {
                await Shell.Current.DisplayAlert(
                    "Cantidad inválida",
                    "Ingresa una cantidad numérica válida.",
                    "Aceptar");

                return;
            }

            if (amount <= 0)
            {
                await Shell.Current.DisplayAlert(
                    "Presupuesto inválido",
                    "El presupuesto debe ser mayor a cero.",
                    "Aceptar");

                return;
            }

            _dataService.SetMonthlyBudget(amount);

            LoadData();

            await Shell.Current.DisplayAlert(
                "Presupuesto guardado",
                "Tu presupuesto mensual se guardó correctamente.",
                "Aceptar");
        }

        // ============================================================
        // RECARGAR DATOS
        // ============================================================

        [RelayCommand]
        private void RefreshBudget()
        {
            LoadData();
        }
    }
}
