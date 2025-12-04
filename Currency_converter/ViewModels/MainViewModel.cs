using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Currency_converter.Models;
using Currency_converter.Services;
using Microsoft.Maui.Storage;

namespace Currency_converter.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly CurrencyService _service = new();
        private bool _isUpdating; // флаг для предотвращения рекурсии при двусторонней конвертации

        public ObservableCollection<CurrencyRate> Currencies { get; } = new();

        private CurrencyRate _fromCurrency;
        public CurrencyRate FromCurrency
        {
            get => _fromCurrency;
            set
            {
                if (_fromCurrency != value)
                {
                    _fromCurrency = value;
                    OnPropertyChanged(nameof(FromCurrency));
                    SavePreferences();
                    Convert(fromChanged: true);
                }
            }
        }

        private CurrencyRate _toCurrency;
        public CurrencyRate ToCurrency
        {
            get => _toCurrency;
            set
            {
                if (_toCurrency != value)
                {
                    _toCurrency = value;
                    OnPropertyChanged(nameof(ToCurrency));
                    SavePreferences();
                    Convert(fromChanged: true);
                }
            }
        }

        private decimal _fromValue = 1;
        public decimal FromValue
        {
            get => _fromValue;
            set
            {
                if (_fromValue != value)
                {
                    _fromValue = value;
                    OnPropertyChanged(nameof(FromValue));
                    if (!_isUpdating) Convert(fromChanged: true);
                }
            }
        }

        private decimal _toValue;
        public decimal ToValue
        {
            get => _toValue;
            set
            {
                if (_toValue != value)
                {
                    _toValue = value;
                    OnPropertyChanged(nameof(ToValue));
                    if (!_isUpdating) Convert(fromChanged: false);
                }
            }
        }

        private DateTime _selectedDate = DateTime.Today;
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                if (_selectedDate != value)
                {
                    _selectedDate = value;
                    OnPropertyChanged(nameof(SelectedDate));
                    _ = LoadRatesAsync();
                }
            }
        }

        private string _actualRateDate;
        public string ActualRateDate
        {
            get => _actualRateDate;
            set { _actualRateDate = value; OnPropertyChanged(nameof(ActualRateDate)); }
        }

        private string _lastRequestUrl;
        public string LastRequestUrl
        {
            get => _lastRequestUrl;
            set { _lastRequestUrl = value; OnPropertyChanged(nameof(LastRequestUrl)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public MainViewModel()
        {
            LoadPreferences();
            _ = LoadRatesAsync();
        }

        private async Task LoadRatesAsync()
        {
            var fromCode = FromCurrency?.CharCode ?? Preferences.Get("FromCurrency", "RUB");
            var toCode = ToCurrency?.CharCode ?? Preferences.Get("ToCurrency", "USD");

            var result = await _service.TryGetRatesForDateAsync(SelectedDate, url => LastRequestUrl = url);

            if (result != null)
            {
                var (rates, actualDate) = result.Value;

                ActualRateDate = $"Курс на {actualDate:dd MMMM yyyy}";

                Currencies.Clear();
                Currencies.Add(new CurrencyRate { CharCode = "RUB", Name = "Российский рубль", Nominal = 1, Value = 1 });
                foreach (var v in rates.Valute.Values)
                    Currencies.Add(v);

                FromCurrency = Currencies.FirstOrDefault(c => c.CharCode == fromCode) ?? Currencies[0];
                ToCurrency = Currencies.FirstOrDefault(c => c.CharCode == toCode) ?? Currencies[1];

                Convert(fromChanged: true);
            }
            else
            {
                ActualRateDate = "Не удалось загрузить курс";
            }
        }

        private void Convert(bool fromChanged)
        {
            if (FromCurrency == null || ToCurrency == null) return;

            _isUpdating = true;

            if (fromChanged)
            {
                ToValue = Math.Round(
                    FromValue * FromCurrency.Value / FromCurrency.Nominal
                    * ToCurrency.Nominal / ToCurrency.Value, 4);
            }
            else
            {
                FromValue = Math.Round(
                    ToValue * ToCurrency.Value / ToCurrency.Nominal
                    * FromCurrency.Nominal / FromCurrency.Value, 4);
            }

            _isUpdating = false;
        }

        private void SavePreferences()
        {
            if (FromCurrency != null) Preferences.Set("FromCurrency", FromCurrency.CharCode);
            if (ToCurrency != null) Preferences.Set("ToCurrency", ToCurrency.CharCode);
        }

        private void LoadPreferences()
        {
            var fromCode = Preferences.Get("FromCurrency", "RUB");
            var toCode = Preferences.Get("ToCurrency", "USD");

            FromCurrency = new CurrencyRate { CharCode = fromCode, Name = fromCode, Nominal = 1, Value = 1 };
            ToCurrency = new CurrencyRate { CharCode = toCode, Name = toCode, Nominal = 1, Value = 1 };
        }
    }
}
