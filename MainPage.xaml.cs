using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;
using System;
using System.Diagnostics;
using System.Net;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked_Previsao(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txt_cidade.Text))
                {
                    lbl_res.Text = "Preencha a cidade.";
                    return;
                }

                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                {
                    await DisplayAlert("Sem internet", "Você está sem conexão com a internet.", "OK");
                    return;
                }

                ResultadoTempo resultado = await DataService.GetPrevisao(txt_cidade.Text);

                if (!resultado.Sucesso)
                {
                    if (resultado.StatusCode == HttpStatusCode.NotFound)
                    {
                        await DisplayAlert("Cidade não encontrada", resultado.MensagemErro, "OK");
                    }
                    else
                    {
                        await DisplayAlert("Erro", resultado.MensagemErro ?? "Erro ao buscar a previsão.", "OK");
                    }

                    lbl_res.Text = "Sem dados de previsão.";
                    return;
                }

                Tempo t = resultado.Tempo!;

                string dados_previsao = $"Latitude: {t.lat} \n" +
                                        $"Longitude: {t.lon} \n" +
                                        $"Descrição: {t.description} \n" +
                                        $"Velocidade do vento: {t.speed} m/s \n" +
                                        $"Visibilidade: {t.visibility} metros \n" +
                                        $"Nascer do Sol: {t.sunrise} \n" +
                                        $"Por do Sol: {t.sunset} \n" +
                                        $"Temp Máx: {t.temp_max} \n" +
                                        $"Temp Min: {t.temp_min} \n";

                lbl_res.Text = dados_previsao;

                string mapa = $"https://embed.windy.com/embed.html?" +
                              $"type=map&location=coordinates&metricRain=mm&metricTemp=°C" +
                              $"&metricWind=km/h&zoom=5&overlay=wind&product=ecmwf&level=surface" +
                              $"&lat={t.lat.ToString().Replace(",", ".")}&lon={t.lon.ToString().Replace(",", ".")}";

                wv_mapa.Source = mapa;

                Debug.WriteLine(mapa);
            }
            catch (HttpRequestException)
            {
                await DisplayAlert("Erro de conexão", "Não foi possível acessar o serviço de clima.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops", ex.Message, "OK");
            }
        }

        private async void Button_Clicked_Localizacao(object sender, EventArgs e)
        {
            try
            {
                GeolocationRequest request = new GeolocationRequest(
                    GeolocationAccuracy.Medium,
                    TimeSpan.FromSeconds(10)
                );

                Location? local = await Geolocation.Default.GetLocationAsync(request);

                if (local != null)
                {
                    string local_disp = $"Latitude: {local.Latitude} \n" +
                                        $"Longitude: {local.Longitude}";

                    lbl_coords.Text = local_disp;

                    GetCidade(local.Latitude, local.Longitude);
                }
                else
                {
                    lbl_coords.Text = "Nenhuma localização";
                }
            }
            catch (FeatureNotSupportedException fnsEx)
            {
                await DisplayAlert("Erro: Dispositivo não Suporta", fnsEx.Message, "OK");
            }
            catch (FeatureNotEnabledException fneEx)
            {
                await DisplayAlert("Erro: Localização Desabilitada", fneEx.Message, "OK");
            }
            catch (PermissionException pEx)
            {
                await DisplayAlert("Erro: Permissão da Localização", pEx.Message, "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", ex.Message, "OK");
            }
        }

        private async void GetCidade(double lat, double lon)
        {
            try
            {
                IEnumerable<Placemark> places = await Geocoding.Default.GetPlacemarksAsync(lat, lon);

                Placemark? place = places.FirstOrDefault();

                if (place != null)
                {
                    txt_cidade.Text = place.Locality;
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro: Obtenção do nome da Cidade", ex.Message, "OK");
            }
        }
    }
}