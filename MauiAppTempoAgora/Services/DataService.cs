using MauiAppTempoAgora.Models;
using Newtonsoft.Json.Linq;


namespace MauiAppTempoAgora.Services
{
    public class DataService
    {
        public static async Task<Tempo?> GetPrevisao(string cidade)
        {
            try
            {

                Tempo? t = null;

                string chave = "360077b2dcaaea3eb9bfb1779916b51c";
                string url = $"https://api.openweathermap.org/data/2.5/weather?" +
                    $"q={cidade}&units=metric&appid={chave}";

                using (HttpClient client = new HttpClient())

                {
                    HttpResponseMessage resp = await client.GetAsync(url);
                    if (resp.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        throw new Exception("Cidade não encontrada.");
                    }


                    if (resp.IsSuccessStatusCode)

                    {
                        string json = await resp.Content.ReadAsStringAsync();

                        var rascunho = JObject.Parse(json);

                        DateTime time = new();
                        DateTime sunrise = time.AddSeconds((double)rascunho["sys"]["sunrise"]).ToLocalTime();
                        DateTime sunset = time.AddSeconds((double)rascunho["sys"]["sunset"]).ToLocalTime();



                        t = new()
                        {

                            lat = (double)rascunho["coord"]["lat"],
                            lon = (double)rascunho["coord"]["lon"],
                            description = (string)rascunho["weather"][0]["description"],
                            main = (string)rascunho["weather"][0]["main"],
                            temp_min = (double)rascunho["main"]["temp_min"],
                            temp_max = (double)rascunho["main"]["temp_max"],
                            speed = (double)rascunho["wind"]["speed"],
                            visibility = (int)rascunho["visibility"],
                            sunrise = sunrise.ToString(),
                            sunset = sunset.ToString(),
                        };


                    }




                    return t;
                }
            }



            catch (HttpRequestException)
            {
                throw new Exception("Sem conexão com a internet.");
            }
        }
    }
}
    

