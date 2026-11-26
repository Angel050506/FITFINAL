
using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using FITFINAL.Services;

namespace FITFINAL.ViewModels
{
    public class WeeklyExpense
    {
        public string Day { get; set; } = "";
        public decimal Amount { get; set; }
        public double BarWidth { get; set; }
    }

    public partial class ReportsViewModel : ObservableObject
    {
        private readonly DataService _data;

        [ObservableProperty]
        ObservableCollection<KeyValuePair<string, decimal>> expensesByCategory = new();

        [ObservableProperty]
        ObservableCollection<WeeklyExpense> weeklyExpenses = new();

        [ObservableProperty]
        double goalsProgress;

        [ObservableProperty]
        decimal totalGoalsProgress;

        [ObservableProperty]
        decimal totalGoalsTarget;

        [ObservableProperty]
        string goalsProgressText = "0%";

        public ReportsViewModel(DataService data)
        {
            _data = data;

            _data.DataChanged += Load;

            Load();
        }

        private void Load()
        {
            LoadCategories();
            LoadWeeklyExpenses();
            LoadGoalsProgress();
        }

        private void LoadCategories()
        {
            ExpensesByCategory.Clear();

            foreach (var item in _data.GetExpensesByCategory())
                ExpensesByCategory.Add(item);
        }

        private void LoadWeeklyExpenses()
        {
            WeeklyExpenses.Clear();

            DateTime today = DateTime.Today;

            int difference = ((int)today.DayOfWeek + 6) % 7;
            DateTime monday = today.AddDays(-difference);

            var transactions = _data.GetAllTransactions()
                .Where(t => t.Type == "Gasto" &&
                            t.Date.Date >= monday &&
                            t.Date.Date <= monday.AddDays(6))
                .ToList();

            decimal[] totals = new decimal[7];

            for (int i = 0; i < 7; i++)
            {
                DateTime day = monday.AddDays(i);

                totals[i] = transactions
                    .Where(t => t.Date.Date == day.Date)
                    .Sum(t => t.Amount);
            }

            decimal maxAmount = totals.Max();

            string[] days =
            {
                "Lun", "Mar", "Mié", "Jue",
                "Vie", "Sáb", "Dom"
            };

            for (int i = 0; i < 7; i++)
            {
                double width = maxAmount > 0
                    ? (double)(totals[i] / maxAmount) * 200
                    : 0;

                WeeklyExpenses.Add(new WeeklyExpense
                {
                    Day = days[i],
                    Amount = totals[i],
                    BarWidth = width
                });
            }
        }

        private void LoadGoalsProgress()
        {
            var goals = _data.GetGoals();

            TotalGoalsProgress = goals.Sum(g => g.Progress);
            TotalGoalsTarget = goals.Sum(g => g.Target);

            GoalsProgress = TotalGoalsTarget > 0
                ? (double)(TotalGoalsProgress / TotalGoalsTarget)
                : 0;

            GoalsProgressText = $"{GoalsProgress:P0}";
        }
    }
}
