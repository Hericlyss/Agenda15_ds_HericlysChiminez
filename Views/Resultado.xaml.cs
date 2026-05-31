using Agenda15_ds_HericlysChiminez.Models;
using Microsoft.Maui.Controls;

namespace Agenda15_ds_HericlysChiminez.Views
{
    public partial class Resultado : ContentPage
    {
        public Resultado(Evento evento)
        {
            InitializeComponent();

            BindingContext = evento;
        }

        private async void OnVoltarClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}