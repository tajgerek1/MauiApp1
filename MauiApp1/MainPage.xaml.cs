namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {


        public MainPage()
        {
            InitializeComponent();
        }
        private async void OnOpenNewPageClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new NewPage1());
            // cos
        }



    }
}
