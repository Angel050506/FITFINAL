
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using FITFINAL.Models;
using FITFINAL.Services;

namespace FITFINAL.ViewModels
{
    public partial class HomeViewModel : ObservableObject
    {
        private readonly DataService _data;

        // =====================================================
        // DATOS FINANCIEROS
        // =====================================================

        [ObservableProperty]
        private decimal totalIncomes;

        [ObservableProperty]
        private decimal totalExpenses;

        [ObservableProperty]
        private decimal balance;

        [ObservableProperty]
        private ObservableCollection<Transaction> transactions = new();

        // =====================================================
        // PRESUPUESTO MENSUAL
        // =====================================================

        [ObservableProperty]
        private double budgetProgress;

        [ObservableProperty]
        private string budgetPercentageText = "0%";

        [ObservableProperty]
        private string monthlyExpensesText = "$0.00";

        [ObservableProperty]
        private string budgetRemainingText = "$0.00";

        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        public HomeViewModel(DataService data)
        {
            _data = data;

            _data.DataChanged += Refresh;

            Refresh();
        }

        // =====================================================
        // ACTUALIZAR INFORMACIÓN
        // =====================================================

        public void Refresh()
        {
            // INGRESOS, GASTOS Y BALANCE
            TotalIncomes = _data.GetTotalIncomes();
            TotalExpenses = _data.GetTotalExpenses();
            Balance = _data.GetBalance();

            // HISTORIAL DE MOVIMIENTOS
            Transactions = new ObservableCollection<Transaction>(
                _data.GetAllTransactions());

            // PRESUPUESTO MENSUAL
            decimal budget = _data.GetMonthlyBudget();
            decimal expenses = _data.GetMonthlyExpenses();
            decimal remaining = _data.GetBudgetRemaining();

            MonthlyExpensesText = expenses.ToString("C2");
            BudgetRemainingText = remaining.ToString("C2");

            if (budget <= 0)
            {
                BudgetProgress = 0;
                BudgetPercentageText = "Sin presupuesto";
                return;
            }

            // CALCULAR PORCENTAJE
            double percentage = (double)(expenses / budget) * 100;

            BudgetPercentageText = percentage.ToString("0.#") + "%";

            // LA BARRA NO SUPERA EL 100%
            BudgetProgress = Math.Clamp(percentage / 100, 0, 1);
        }
    }
}
