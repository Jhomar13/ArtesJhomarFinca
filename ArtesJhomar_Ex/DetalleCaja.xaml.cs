using ArtesJhomar_Ex.Data;
using ArtesJhomar_Ex.Models;

namespace ArtesJhomar_Ex;

public partial class DetalleCaja : ContentPage
{
    FincaDatabase db;
    Caja cajaActual;
    Bonche boncheSeleccionado;

    public DetalleCaja(Caja caja)
    {
        InitializeComponent();

        db = new FincaDatabase();
        cajaActual = caja;
    }

    // ACTUALIZAR INFORMACION DE LA CAJA
    protected override void OnAppearing()
    {
        base.OnAppearing();

        CargarDetalle();
    }

    // CARGAR DETALLE DE CAJA
    private void CargarDetalle()
    {
        CodigoLabel.Text = "Etiqueta: " + cajaActual.CodigoEtiqueta;
        ClienteLabel.Text = "Cliente: " + cajaActual.Cliente;
        TipoCajaLabel.Text = "Tipo de caja: " + cajaActual.TipoCaja;
        EstadoLabel.Text = "Estado: " + cajaActual.Estado;

        List<Bonche> listaBonches =
            db.LeerBonchesPorCaja(cajaActual.Id);

        BonchesCollectionView.ItemsSource = listaBonches;

        // BONCHES ACEPTADOS
        var aceptados = listaBonches
            .Where(b => !b.Rechazado)
            .ToList();

        // NUMERO DE BONCHES
        BonchesLabel.Text = aceptados.Count.ToString();

        // TOTAL DE TALLOS
        TallosLabel.Text =
            aceptados.Sum(b => b.Tallos).ToString();

        // VARIEDADES DISTINTAS
        VariedadesLabel.Text = aceptados
            .Select(b => b.VariedadId)
            .Distinct()
            .Count()
            .ToString();

        // BONCHES RECHAZADOS
        RechazadosLabel.Text =
            "Bonches rechazados: " +
            listaBonches.Count(b => b.Rechazado);
    }

    // SELECCIONAR BONCHE

    private void BonchesCollectionView_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        boncheSeleccionado =
            e.CurrentSelection.FirstOrDefault() as Bonche;
    }

    // NUEVO BONCHE
    private async void cmdNuevoBonche_Clicked(
        object sender, EventArgs e)
    {
        await Navigation.PushAsync(
            new RegistroBonche(cajaActual)
        );
    }

    // EDITAR BONCHE
    private async void cmdEditarBonche_Clicked(
        object sender, EventArgs e)
    {
        if (boncheSeleccionado == null)
        {
            await DisplayAlertAsync("Información",
                "Seleccione un bonche primero", "OK");
            return;
        }

        if (cajaActual.Estado != "Armando")
        {
            await DisplayAlertAsync("Información",
                "No se puede editar una caja cerrada", "OK");
            return;
        }

        await Navigation.PushAsync(
            new RegistroBonche(cajaActual, boncheSeleccionado)
        );
    }

    // ELIMINAR BONCHE
    private async void cmdEliminarBonche_Clicked(
        object sender, EventArgs e)
    {
        if (boncheSeleccionado == null)
        {
            await DisplayAlertAsync("Información",
                "Seleccione un bonche primero", "OK");
            return;
        }

        if (cajaActual.Estado != "Armando")
        {
            await DisplayAlertAsync("Información",
                "No se puede eliminar un bonche de una caja cerrada",
                "OK");
            return;
        }

        bool confirmar = await DisplayAlertAsync(
            "Confirmar",
            "¿Desea eliminar este bonche?",
            "Sí",
            "No"
        );

        if (!confirmar)
            return;

        bool eliminado = db.EliminarBonche(boncheSeleccionado.Id);

        if (eliminado)
        {
            boncheSeleccionado = null;

            await DisplayAlertAsync("Éxito",
                "Bonche eliminado correctamente", "OK");

            CargarDetalle();
        }
        else
        {
            await DisplayAlertAsync("Información",
                "No se pudo eliminar el bonche", "OK");
        }
    }

    private async void cmdCerrarCaja_Clicked(object sender, EventArgs e)
    {
        if (cajaActual.Estado == "Cerrada")
        {
            await DisplayAlertAsync("Aviso", "Esta caja ya está cerrada.", "Aceptar");
            return;
        }

        List<Bonche> bonches = db.LeerBonchesPorCaja(cajaActual.Id);

        int aceptados = bonches.Count(b => !b.Rechazado);

        if (aceptados == 0)
        {
            await DisplayAlertAsync(
                "No se puede cerrar",
                "La caja debe tener al menos un bonche aceptado.",
                "Aceptar");
            return;
        }

        bool confirmar = await DisplayAlertAsync(
            "Cerrar caja",
            "¿Está seguro de que desea cerrar esta caja?",
            "Sí",
            "No");

        if (!confirmar)
            return;

        cajaActual.Estado = "Cerrada";
        cajaActual.FechaCierre = DateTime.Now;

        db.ActualizarCaja(cajaActual);

        CargarDetalle();

        await DisplayAlertAsync(
            "Éxito",
            "La caja se cerró correctamente.",
            "Aceptar");
    }

    private async void cmdReabrirCaja_Clicked(object sender, EventArgs e)
    {
        if (cajaActual.Estado != "Cerrada")
        {
            await DisplayAlertAsync(
                "Aviso",
                "La caja no está cerrada.",
                "Aceptar");
            return;
        }

        string motivo = await DisplayPromptAsync(
            "Reabrir caja",
            "Ingrese el motivo de la reapertura:",
            "Aceptar",
            "Cancelar",
            "Motivo",
            maxLength: 200);

        if (string.IsNullOrWhiteSpace(motivo))
        {
            await DisplayAlertAsync(
                "Validación",
                "Debe ingresar un motivo para reabrir la caja.",
                "Aceptar");
            return;
        }


        db.InsertarHistorialReapertura(cajaActual.Id, motivo.Trim());

        cajaActual.Estado = "Armando";
        cajaActual.FechaCierre = null;

        db.ActualizarCaja(cajaActual);

        CargarDetalle();

        await DisplayAlertAsync(
            "Éxito",
            "La caja se reabrió correctamente.",
            "Aceptar");
    }


}