using ArtesJhomar_Ex.Data;
using ArtesJhomar_Ex.Models;

namespace ArtesJhomar_Ex;

public partial class ListaCajas : ContentPage
{
    FincaDatabase db;
    Caja cajaSeleccionada;
    public ListaCajas()
    {
        InitializeComponent();

        db = new FincaDatabase();

        TipoCajaPicker.ItemsSource = new List<string>
        {
            "QB",
            "HB"
        };

        CargarCajas();
    }

    // CARGAR CAJAS
    private void CargarCajas()
    {
        CajasCollectionView.ItemsSource = db.LeerCajas();
    }

    // CREAR CAJA
    private async void cmdCrear_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(ClienteEntry.Text) ||
                TipoCajaPicker.SelectedItem == null ||
                string.IsNullOrWhiteSpace(CodigoEtiquetaEntry.Text))
            {
                await DisplayAlertAsync("Información",
                    "Complete todos los campos", "OK");
                return;
            }

            Caja caja = new Caja
            {
                Cliente = ClienteEntry.Text.Trim(),
                TipoCaja = TipoCajaPicker.SelectedItem.ToString(),
                CodigoEtiqueta = CodigoEtiquetaEntry.Text.Trim(),
                Estado = "Armando",
                FechaCierre = null
            };

            int id = db.InsertarCaja(caja);

            await DisplayAlertAsync("Éxito",
                "Caja creada correctamente. ID: " + id, "OK");

            cmdLimpiar_Clicked(sender, e);
            CargarCajas();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error",
                "Error al crear la caja: " + ex.Message, "OK");
        }
    }

    // LEER CAJAS
    private async void cmdLeer_Clicked(object sender, EventArgs e)
    {
        try
        {
            CargarCajas();

            await DisplayAlertAsync("Información",
                "Listado de cajas actualizado", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    // SELECCIONAR CAJA
    private void CajasCollectionView_SelectionChanged(
    object sender, SelectionChangedEventArgs e)
    {
        Caja seleccionada =
            e.CurrentSelection.FirstOrDefault() as Caja;

        if (seleccionada != null)
        {
            cajaSeleccionada = seleccionada;

            IdEntry.Text = seleccionada.Id.ToString();
            ClienteEntry.Text = seleccionada.Cliente;
            TipoCajaPicker.SelectedItem = seleccionada.TipoCaja;
            CodigoEtiquetaEntry.Text = seleccionada.CodigoEtiqueta;

            CajasCollectionView.SelectedItem = null;
        }
    }

    private async void cmdDetalle_Clicked(object sender, EventArgs e)
    {
        if (cajaSeleccionada == null)
        {
            await DisplayAlertAsync("Información",
                "Seleccione una caja primero", "OK");

            return;
        }

        await Navigation.PushAsync(
            new DetalleCaja(cajaSeleccionada)
        );
    }


    // ACTUALIZAR CAJA
    private async void cmdActualizar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdEntry.Text, out int id) ||
                string.IsNullOrWhiteSpace(ClienteEntry.Text) ||
                TipoCajaPicker.SelectedItem == null ||
                string.IsNullOrWhiteSpace(CodigoEtiquetaEntry.Text))
            {
                await DisplayAlertAsync("Información",
                    "Seleccione una caja y complete los campos", "OK");
                return;
            }

            Caja caja = new Caja
            {
                Id = id,
                Cliente = ClienteEntry.Text.Trim(),
                TipoCaja = TipoCajaPicker.SelectedItem.ToString(),
                CodigoEtiqueta = CodigoEtiquetaEntry.Text.Trim()
            };

            bool actualizado = db.ActualizarCaja(caja);

            if (actualizado)
            {
                await DisplayAlertAsync("Éxito",
                    "Caja actualizada correctamente", "OK");

                cmdLimpiar_Clicked(sender, e);
                CargarCajas();
            }
            else
            {
                await DisplayAlertAsync("Información",
                    "No se pudo actualizar. Compruebe que la caja esté en estado Armando.",
                    "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error",
                "Error al actualizar: " + ex.Message, "OK");
        }
    }

    // ELIMINAR CAJA
    private async void cmdBorrar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdEntry.Text, out int id))
            {
                await DisplayAlertAsync("Información",
                    "Seleccione una caja para eliminar", "OK");
                return;
            }

            bool confirmar = await DisplayAlertAsync("Confirmar",
                "¿Desea eliminar esta caja?", "Sí", "No");

            if (!confirmar)
                return;

            bool eliminado = db.EliminarCaja(id);

            if (eliminado)
            {
                await DisplayAlertAsync("Éxito",
                    "Caja eliminada correctamente", "OK");

                cmdLimpiar_Clicked(sender, e);
                CargarCajas();
            }
            else
            {
                await DisplayAlertAsync("Información",
                    "No se pudo eliminar. La caja puede tener bonches asociados o estar cerrada.",
                    "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error",
                "Error al eliminar: " + ex.Message, "OK");
        }
    }

    // LIMPIAR CAMPOS
    private void cmdLimpiar_Clicked(object sender, EventArgs e)
    {
        IdEntry.Text = string.Empty;
        ClienteEntry.Text = string.Empty;
        TipoCajaPicker.SelectedItem = null;
        CodigoEtiquetaEntry.Text = string.Empty;
    }

    private async void cmdReporte_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ReporteRechazos());
    }

}