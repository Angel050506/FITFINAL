namespace FITFINAL
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(
                new FITFINAL.Views.LoginPage());
        }
    }
}