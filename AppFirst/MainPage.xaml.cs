namespace AppFirst
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            double precoEta = Convert.ToDouble(Etanol.Text);
            double precoGas = Convert.ToDouble(Gasolina.Text);
            string msg = "";

            if (precoEta >( precoGas * 0.7))
            {
                msg = "Compensa Gasolina";
            }
            else
            {
                msg = "Compensa Etanol";
            }
            DisplayAlert("Resultado", msg, "OK");

        }
    }

}
