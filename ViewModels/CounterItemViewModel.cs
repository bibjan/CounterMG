using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using counter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace counter.ViewModels
{
    public class CounterItemViewModel : ObservableObject
    {
        private Counter _counter;
        public int CounterNumber = 0;
        private static int _nextCounterNumber = 1;

        public int Value
        {
            get => _counter.Value;
            set
            {
                if (_counter.Value != value)
                {
                    _counter.Value = value;
                    OnPropertyChanged();
                }
            }
        }
        public string? Name
        {
            get => _counter.Name;
            set
            {
                if (_counter.Name != value)
                {
                    _counter.Name = value;
                    OnPropertyChanged();
                }
            }
        }

        public IRelayCommand AddCommand { get; }
        public IRelayCommand SubtractCommand { get; }
        public IRelayCommand SaveRelayCommand { get; private set; }

        public CounterItemViewModel(Counter counter)
        {
            _counter = counter;
            CounterNumber = _nextCounterNumber++;
            if (string.IsNullOrWhiteSpace(_counter.Name))
            {
                Name = "Licznik " + CounterNumber;
            }
            else
            {
                OnPropertyChanged(nameof(Name));
            }
                
            SaveRelayCommand = new AsyncRelayCommand(Save);
            AddCommand = new RelayCommand(() =>
            {
                _counter.Add();
                OnPropertyChanged(nameof(Value));
            });
            SubtractCommand = new RelayCommand(() =>
            {
                _counter.Subtract();
                OnPropertyChanged(nameof(Value));
            });
        }

        async Task Save()
        {
            _counter.Save();
            await Shell.Current.GoToAsync($"..?saved={_counter.FileName}");
        }
    }
}
