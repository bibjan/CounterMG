using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using counter.Models;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml.Linq;

namespace counter.ViewModels
{
    public class CounterViewModel : ObservableObject
    {
        public ObservableCollection<CounterItemViewModel> Counters { get; } = new();

        public IAsyncRelayCommand NewCounterCommand { get; }

        public CounterViewModel()
        {
            NewCounterCommand = new AsyncRelayCommand(AddNewCounterAsync);
            LoadCounters();
        }

        private async Task AddNewCounterAsync()
        {
            var input = await Shell.Current.DisplayPromptAsync(
                "Nowy licznik",
                "Podaj wartość początkową:",
                "OK",
                "Anuluj",
                keyboard: Keyboard.Numeric);

            if (!int.TryParse(input, out var startValue))
            {
                await Shell.Current.DisplayAlert("Błąd", "Wpisz liczbę całkowitą.", "OK");
                return;
            }

            Counters.Add(new CounterItemViewModel(new Counter(startValue)));
        }

        private void LoadCounters()
        {
            Counters.Clear();

            var loaded = Counter.LoadAll().ToList();

            foreach (var counter in loaded)
            {
                Counters.Add(new CounterItemViewModel(counter));
            }
        }
    }
}
