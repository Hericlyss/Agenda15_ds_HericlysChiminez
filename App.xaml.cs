namespace Agenda15_ds_HericlysChiminez
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Agenda15_ds_HericlysChiminez.Views.CadastroPage());
        }
    }
}