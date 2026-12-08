using ArtesJhomar_Ex.Data;

namespace ArtesJhomar_Ex;

public partial class ReporteRechazos : ContentPage
{
    FincaDatabase db;

    public ReporteRechazos()
    {
        InitializeComponent();

        db = new FincaDatabase();

        CargarReporte();
    }

    private void CargarReporte()
    {
        var rechazos = db.LeerReporteRechazos();

        RechazosCollectionView.ItemsSource = rechazos;

        TotalRechazosLabel.Text = rechazos.Count.ToString();
    }

    private void cmdActualizar_Clicked(object sender, EventArgs e)
    {
        CargarReporte();
    }
}