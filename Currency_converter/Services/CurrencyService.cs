using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Currency_converter.Models;

namespace Currency_converter.Services;

public class CurrencyService
{
    private readonly HttpClient _http = new(); //создали HTTP клиент чтобы делать запросы

    public async Task<(DailyRates Rates, DateTime ActualDate)?> TryGetRatesForDateAsync(DateTime date, Action<string> urlCallback) //метод делает запросы пока не получит json, возвращает курсы валют и дату
    {
        date = date.Date; //получаем дату без времени

        for (int i = 0; i < 30; i++) // проверяем до 30 дней назад
        {
            string url;
            if (date == DateTime.Today)
            {
                url = "daily_json.js"; //если дата совпадает с сегодняшней, то делаем запрос на сегодняшнюю дату
            }
            else
            {
                // иначе формируем архивный запрос
                string year = date.Year.ToString("D4");
                string month = date.Month.ToString("D2");
                string day = date.Day.ToString("D2");

                url = $"archive/{year}/{month}/{day}/daily_json.js";
            }

            urlCallback?.Invoke("https://www.cbr-xml-daily.ru/" + url); //вызывает метод, только если объект не равен null, иначе пропустит

            try
            {
                var response = await _http.GetAsync("https://www.cbr-xml-daily.ru/" + url); //скачиваем данные
                if (response.IsSuccessStatusCode) //проверяем что все ок
                {
                    var json = await response.Content.ReadAsStringAsync(); //Загружаем JSON
                    var rates = JsonSerializer.Deserialize<DailyRates>(json, new JsonSerializerOptions //Парсим в объект DailyRates
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (rates != null) //если все хорошо, то возвращаем кортеж валют и даты
                        return (rates, rates.Date);
                }
               
                    // Если не удалось загрузить, переходим к предыдущему дню
                    date = date.AddDays(-1);
            }
            catch
            {
                date = date.AddDays(-1);
            }
        }

        return null; // если ни один день не найден
    }

}
