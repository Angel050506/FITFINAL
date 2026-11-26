
using System.Collections.ObjectModel;
using System.Globalization;
using FITFINAL.Models;
using FITFINAL.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace FITFINAL.ViewModels
{
    public partial class GoalsViewModel : ObservableObject
    {
        private readonly DataService _data;

        [ObservableProperty] ObservableCollection<Goal> goals = new();
        [ObservableProperty] string newGoalName = string.Empty;
        [ObservableProperty] decimal newGoalTarget;
        [ObservableProperty] decimal contributionAmount;
        [ObservableProperty] Goal? selectedGoal;

        public GoalsViewModel(DataService data)
        {
            _data = data;

            _data.DataChanged += Load;

            Load();
        }

        void Load()
        {
            Goals = new ObservableCollection<Goal>(_data.GetGoals());
        }

        // AGREGAR META
        [RelayCommand]
        void AddGoal()
        {
            if (string.IsNullOrWhiteSpace(NewGoalName) || NewGoalTarget <= 0)
                return;

            _data.AddGoal(NewGoalName, NewGoalTarget);

            NewGoalName = string.Empty;
            NewGoalTarget = 0;
        }

        // APORTAR A META
        [RelayCommand]
        void Contribute()
        {
            if (SelectedGoal is null || ContributionAmount <= 0)
                return;

            _data.AddAmountToGoal(SelectedGoal.Id, ContributionAmount);

            ContributionAmount = 0;
        }

        // EDITAR META
        [RelayCommand]
        async Task EditGoal(Goal goal)
        {
            if (goal is null)
                return;

            // Editar nombre
            string? newName = await Shell.Current.DisplayPromptAsync(
                "Editar meta",
                "Escribe el nuevo nombre:",
                "Guardar",
                "Cancelar",
                initialValue: goal.Name);

            if (newName is null)
                return;

            if (string.IsNullOrWhiteSpace(newName))
            {
                await Shell.Current.DisplayAlert(
                    "Error",
                    "El nombre no puede estar vacío.",
                    "Aceptar");
                return;
            }

            // Editar cantidad objetivo
            string? targetText = await Shell.Current.DisplayPromptAsync(
                "Editar cantidad",
                "Escribe la nueva cantidad objetivo:",
                "Guardar",
                "Cancelar",
                keyboard: Keyboard.Numeric,
                initialValue: goal.Target.ToString(CultureInfo.CurrentCulture));

            if (targetText is null)
                return;

            bool validTarget =
                decimal.TryParse(targetText, NumberStyles.Number,
                    CultureInfo.CurrentCulture, out decimal newTarget)
                ||
                decimal.TryParse(targetText, NumberStyles.Number,
                    CultureInfo.InvariantCulture, out newTarget);

            if (!validTarget || newTarget <= 0)
            {
                await Shell.Current.DisplayAlert(
                    "Error",
                    "Ingresa una cantidad válida mayor a cero.",
                    "Aceptar");
                return;
            }

            if (newTarget < goal.Progress)
            {
                await Shell.Current.DisplayAlert(
                    "Cantidad no válida",
                    "La cantidad objetivo no puede ser menor al ahorro que ya llevas.",
                    "Aceptar");
                return;
            }

            _data.UpdateGoal(goal.Id, newName, newTarget);

            await Shell.Current.DisplayAlert(
                "Éxito",
                "La meta se actualizó correctamente.",
                "Aceptar");
        }

        // ELIMINAR META
        [RelayCommand]
        async Task DeleteGoal(Goal goal)
        {
            if (goal is null)
                return;

            bool confirm = await Shell.Current.DisplayAlert(
                "Eliminar meta",
                $"¿Seguro que deseas eliminar la meta \"{goal.Name}\"?",
                "Eliminar",
                "Cancelar");

            if (!confirm)
                return;

            _data.DeleteGoal(goal.Id);

            if (SelectedGoal?.Id == goal.Id)
                SelectedGoal = null;

            await Shell.Current.DisplayAlert(
                "Éxito",
                "La meta se eliminó correctamente.",
                "Aceptar");
        }
    }
}
