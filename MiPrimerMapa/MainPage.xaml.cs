using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
namespace MiPrimerMapa
{
    public partial class MainPage : ContentPage
    {

    private readonly Location puntoUTH = new Location(14.0723, -87.1921);

        public MainPage()
        {
            InitializeComponent();
            // creamos el pin con su titulo y su posicion
            var pin = new Pin
            {
                Label="UTH", //Titulo que aparece al tocar el pin
                Address= "Juticalpa", //texto secundario
                Location = puntoUTH, //donde se dibuja
                Type = PinType.Place //Tipo de icono
            };
            mapa.Pins.Add(pin);
            MirarPunto(5);
        }
        private void MirarPunto(double Kilometros)
        {
           mapa.MoveToRegion(MapSpan.FromCenterAndRadius(puntoUTH, Distance.FromKilometers(Kilometros)));
        }

        private void OnAcercarClicked(object? sender, EventArgs e) => MirarPunto(1);

        private void OnAlejarsClicked(object? sender, EventArgs e) => MirarPunto(5);
    }
}
