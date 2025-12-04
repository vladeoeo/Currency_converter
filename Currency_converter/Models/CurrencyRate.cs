namespace Currency_converter.Models;

public class CurrencyRate
{
    public string CharCode { get; set; } //код валюты
    public string Name { get; set; } //название валюты
    public int Nominal { get; set; } //номинал
    public decimal Value { get; set; } //стоимость
}
