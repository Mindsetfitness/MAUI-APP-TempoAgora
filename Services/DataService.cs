using MauiAppTempoAgora.Models;
using Newtonsoft.Json.Linq;
using System.Net;

namespace MauiAppTempoAgora.Services
{
    public class DataService
    {
        public static async Task<ResultadoTempo> GetPrevisao(string cidade)
        {
            string chave = "6135072afe7f6cec1537d5cb08a5a1a2";

            string url = $"https://api.openweathermap.org/data/2.5/weather?" +
              $"q={cidade}&units=metric&lang=pt_br&appid={chave}";

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage resp = await client.GetAsync(url);

                if (resp.StatusCode == HttpStatusCode.NotFound)
                {
                    return new ResultadoTempo
                    {
                        MensagemErro = "Cidade não encontrada. Verifique o nome digitado.",
                        StatusCode = resp.StatusCode
                    };
                }

                if (!resp.IsSuccessStatusCode)
                {
                    return new ResultadoTempo
                    {
                        MensagemErro = "Não foi possível consultar a previsão do tempo.",
                        StatusCode = resp.StatusCode
                    };
                }

                string json = await resp.Content.ReadAsStringAsync();

                var rascunho = JObject.Parse(json);

                DateTime time = new();
                DateTime sunrise = time.AddSeconds((double)rascunho["sys"]["sunrise"]).ToLocalTime();
                DateTime sunset = time.AddSeconds((double)rascunho["sys"]["sunset"]).ToLocalTime();

                Tempo t = new()
                {
                    lat = (double)rascunho["coord"]["lat"],
                    lon = (double)rascunho["coord"]["lon"],
                    description = (string)rascunho["weather"][0]["description"],
                    main = (string)rascunho["weather"][0]["main"],
                    temp_min = (double)rascunho["main"]["temp_min"],
                    temp_max = (double)rascunho["main"]["temp_max"],
                    speed = (double)rascunho["wind"]["speed"],
                    visibility = (int)rascunho["visibility"],
                    sunrise = sunrise.ToString("HH:mm:ss"),
                    sunset = sunset.ToString("HH:mm:ss"),
                };

                return new ResultadoTempo
                {
                    Tempo = t,
                    StatusCode = resp.StatusCode
                };
            }
        }
    }
}