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
            
        }
        
        private async void OnOpenNewPageClicked2(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new NewPage2());

        }


    }
}
