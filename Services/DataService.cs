using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using FITFINAL.Models;

namespace FITFINAL.Services
{
    public class DataService
    {
        // Singleton
        private static DataService? _instance;
        public static DataService Instance => _instance ??= new DataService();

        // Evento global para actualizar todas las Views
        public event Action? DataChanged;

        private readonly string transactionsPath;
        private readonly string goalsPath;
        private readonly string budgetPath;

        private List<Transaction> _transactions = new();
        private List<Goal> _goals = new();

        private decimal _monthlyBudget = 0;

        private int _transactionId = 1;
        private int _goalId = 1;

        // Constructor privado (solo se crea una instancia)
        private DataService()
        {
            transactionsPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "transactions.json");

            goalsPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "goals.json");

            budgetPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "budget.json");

            LoadData();
        }

        private void NotifyChange() => DataChanged?.Invoke();

        // ============================================================
        // CARGAR JSON
        // ============================================================

        private void LoadData()
        {
            // CARGAR TRANSACCIONES
            if (File.Exists(transactionsPath))
            {
                var json = File.ReadAllText(transactionsPath);

                _transactions =
                    JsonConvert.DeserializeObject<List<Transaction>>(json)
                    ?? new();

                if (_transactions.Any())
                    _transactionId = _transactions.Max(t => t.Id) + 1;
            }

            // CARGAR METAS
            if (File.Exists(goalsPath))
            {
                var json = File.ReadAllText(goalsPath);

                _goals =
                    JsonConvert.DeserializeObject<List<Goal>>(json)
                    ?? new();

                if (_goals.Any())
                    _goalId = _goals.Max(g => g.Id) + 1;
            }

            // CARGAR PRESUPUESTO
            if (File.Exists(budgetPath))
            {
                var json = File.ReadAllText(budgetPath);

                _monthlyBudget =
                    JsonConvert.DeserializeObject<decimal>(json);
            }
        }

        // ============================================================
        // GUARDAR JSON
        // ============================================================

        private void SaveData()
        {
            // GUARDAR TRANSACCIONES
            File.WriteAllText(
                transactionsPath,
                JsonConvert.SerializeObject(
                    _transactions,
                    Formatting.Indented));

            // GUARDAR METAS
            File.WriteAllText(
                goalsPath,
                JsonConvert.SerializeObject(
                    _goals,
                    Formatting.Indented));
        }

        // GUARDAR PRESUPUESTO
        private void SaveBudget()
        {
            File.WriteAllText(
                budgetPath,
                JsonConvert.SerializeObject(
                    _monthlyBudget,
                    Formatting.Indented));
        }

        // ============================================================
        // TRANSACCIONES
        // ============================================================

        public void AddTransaction(
            string description,
            decimal amount,
            string type,
            string? category = null)
        {
            _transactions.Add(new Transaction
            {
                Id = _transactionId++,
                Description = description,
                Amount = amount,
                Type = type,
                Category = category,
                Date = DateTime.Now
            });

            SaveData();
            NotifyChange();
        }

        public List<Transaction> GetAllTransactions() =>
            _transactions
                .OrderByDescending(t => t.Date)
                .ToList();

        public decimal GetTotalIncomes() =>
            _transactions
                .Where(t => t.Type == "Ingreso")
                .Sum(t => t.Amount);

        public decimal GetTotalExpenses() =>
            _transactions
                .Where(t => t.Type == "Gasto")
                .Sum(t => t.Amount);

        public decimal GetBalance() =>
            GetTotalIncomes() - GetTotalExpenses();

        // ============================================================
        // PRESUPUESTO MENSUAL
        // ============================================================

        // OBTENER PRESUPUESTO MENSUAL
        public decimal GetMonthlyBudget() =>
            _monthlyBudget;

        // ESTABLECER O MODIFICAR PRESUPUESTO
        public void SetMonthlyBudget(decimal amount)
        {
            if (amount < 0)
                return;

            _monthlyBudget = amount;

            SaveBudget();
            NotifyChange();
        }

        // OBTENER GASTOS DEL MES
        public decimal GetMonthlyExpenses(DateTime? date = null)
        {
            DateTime referenceDate = date ?? DateTime.Now;

            return _transactions
                .Where(t =>
                    t.Type == "Gasto" &&
                    t.Date.Month == referenceDate.Month &&
                    t.Date.Year == referenceDate.Year)
                .Sum(t => t.Amount);
        }

        // OBTENER DINERO RESTANTE DEL PRESUPUESTO
        public decimal GetBudgetRemaining()
        {
            return _monthlyBudget - GetMonthlyExpenses();
        }

        // OBTENER PORCENTAJE DEL PRESUPUESTO UTILIZADO
        public double GetBudgetPercentage()
        {
            if (_monthlyBudget <= 0)
                return 0;

            return (double)(
                GetMonthlyExpenses() / _monthlyBudget
            );
        }

        // ============================================================
        // METAS
        // ============================================================

        public List<Goal> GetGoals() =>
            _goals.ToList();

        // AGREGAR META
        public void AddGoal(string name, decimal target)
        {
            _goals.Add(new Goal
            {
                Id = _goalId++,
                Name = name,
                Target = target,
                Progress = 0
            });

            SaveData();
            NotifyChange();
        }

        // EDITAR META
        public void UpdateGoal(
            int goalId,
            string name,
            decimal target)
        {
            var goal = _goals.FirstOrDefault(
                g => g.Id == goalId);

            if (goal == null)
                return;

            if (string.IsNullOrWhiteSpace(name) ||
                target <= 0 ||
                target < goal.Progress)
                return;

            goal.Name = name;
            goal.Target = target;

            SaveData();
            NotifyChange();
        }

        // ELIMINAR META
        public void DeleteGoal(int goalId)
        {
            var goal = _goals.FirstOrDefault(
                g => g.Id == goalId);

            if (goal == null)
                return;

            _goals.Remove(goal);

            SaveData();
            NotifyChange();
        }

        // APORTAR A META
        public void AddAmountToGoal(
            int goalId,
            decimal amount)
        {
            var goal = _goals.FirstOrDefault(
                g => g.Id == goalId);

            if (goal == null)
                return;

            if (amount <= 0 || amount > GetBalance())
                return;

            goal.Progress += amount;

            // Registrar como gasto
            AddTransaction(
                $"Aporte a meta: {goal.Name}",
                amount,
                "Gasto",
                "Metas");

            SaveData();
            NotifyChange();
        }

        // ============================================================
        // REPORTES: GASTOS POR CATEGORÍA
        // ============================================================

        public Dictionary<string, decimal> GetExpensesByCategory()
        {
            return _transactions
                .Where(t =>
                    t.Type == "Gasto" &&
                    !string.IsNullOrWhiteSpace(t.Category))
                .GroupBy(t => t.Category!)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(t => t.Amount));
        }
    }
}