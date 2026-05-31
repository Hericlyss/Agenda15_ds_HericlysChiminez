using Agenda15_ds_HericlysChiminez.Models;
using Microsoft.Maui.Controls;
using System;

namespace Agenda15_ds_HericlysChiminez.Views
{
    public partial class CadastroPage : ContentPage
    {
        Entry txtNome = new Entry { Placeholder = "Digite o nome do evento" };
        DatePicker dtInicio = new DatePicker { Format = "dd/MM/yyyy" };
        DatePicker dtTermino = new DatePicker { Format = "dd/MM/yyyy" };
        Entry txtParticipantes = new Entry { Keyboard = Keyboard.Numeric, Placeholder = "0" };
        Entry txtLocal = new Entry { Placeholder = "Digite o local" };
        Entry txtCusto = new Entry { Keyboard = Keyboard.Numeric, Placeholder = "0.00" };

        public CadastroPage()
        {
            Title = "Cadastro de Eventos";
            BindingContext = new Evento();

            txtNome.SetBinding(Entry.TextProperty, "Nome");
            dtInicio.SetBinding(DatePicker.DateProperty, "DataInício");
            dtTermino.SetBinding(DatePicker.DateProperty, "DataTérmino");
            txtParticipantes.SetBinding(Entry.TextProperty, "NumeroParticipantes");
            txtLocal.SetBinding(Entry.TextProperty, "Local");
            txtCusto.SetBinding(Entry.TextProperty, "CustoPorParticipante");

            Button btnCadastrar = new Button
            {
                Text = "Cadastrar Evento",
                BackgroundColor = Color.FromArgb("#512BD4"),
                TextColor = Colors.White,
                Margin = new Thickness(0, 20, 0, 0)
            };
            btnCadastrar.Clicked += OnCadastrarClicked;

            Content = new ScrollView
            {
                Padding = new Thickness(20),
                Content = new VerticalStackLayout
                {
                    Spacing = 15,
                    Children =
                    {
                        new Label { Text = "Nome do Evento:", FontSize = 16 }, txtNome,
                        new Label { Text = "Data de Início:", FontSize = 16 }, dtInicio,
                        new Label { Text = "Data de Término:", FontSize = 16 }, dtTermino,
                        new Label { Text = "Número de Participantes:", FontSize = 16 }, txtParticipantes,
                        new Label { Text = "Local do Evento:", FontSize = 16 }, txtLocal,
                        new Label { Text = "Custo por Participante (R$):", FontSize = 16 }, txtCusto,
                        btnCadastrar
                    }
                }
            };
        }

        private async void OnCadastrarClicked(object sender, EventArgs e)
        {
            var eventoCadastrado = (Evento)BindingContext;

            if (eventoCadastrado.DataTermino < eventoCadastrado.DataInicio)
            {
                await DisplayAlert("Erro", "A data de término não pode ser anterior à data de início.", "OK");
                return;
            }

            await Navigation.PushAsync(new Resultado(eventoCadastrado));
        }
    }
}