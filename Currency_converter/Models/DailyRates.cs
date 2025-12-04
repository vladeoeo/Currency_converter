using System;
using System.Collections.Generic;

namespace Currency_converter.Models;

public class DailyRates
{
    public DateTime Date { get; set; } //дата курса
    public Dictionary<string, CurrencyRate> Valute { get; set; } //словарь из всех валют на выбранную дату
}
