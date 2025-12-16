namespace AtrakcjeZamoscia
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnLikeButtonClicked(object? sender, EventArgs e)
        {
            count++;

            Polubienia.Text = $"Polubień: {count}";

        }
        private void OnDislikeButtonClicked(object? sender, EventArgs e)
        {
            if (count > 0)
            {
                count--;
            }

            Polubienia.Text = $"Polubień: {count}";

        }
    }
}
