using ArtesJhomar_Ex.Data;
using ArtesJhomar_Ex.Models;

namespace ArtesJhomar_Ex;

public partial class ListaVariedades : ContentPage
{
    FincaDatabase db;
    public ListaVariedades()
	{
		InitializeComponent();
        db = new FincaDatabase();
        CargarVariedades();
    }
    // CARGAR VARIEDADES
    private void CargarVariedades()
    {
        VariedadesCollectionView.ItemsSource = db.LeerVariedades();
    }

    // CREAR VARIEDAD
    private async void cmdCrear_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(NombreEntry.Text) ||
                string.IsNullOrWhiteSpace(ColorEntry.Text) ||
                !double.TryParse(LongitudMinEntry.Text, out double min) ||
                !double.TryParse(LongitudMaxEntry.Text, out double max))
            {
                await DisplayAlertAsync("Información",
                    "Ingrese todos los datos correctamente", "OK");
                return;
            }

            if (min <= 0 || max < min)
            {
                await DisplayAlertAsync("Validación",
                    "Verifique las longitudes mínima y máxima", "OK");
                return;
            }

            Variedad variedad = new Variedad
            {
                Nombre = NombreEntry.Text.Trim(),
                Color = ColorEntry.Text.Trim(),
                LongitudMinCm = min,
                LongitudMaxCm = max
            };

            db.InsertarVariedad(variedad);

            await DisplayAlertAsync("Éxito",
                "Variedad creada correctamente", "OK");

            cmdLimpiar_Clicked(sender, e);
            CargarVariedades();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error",
                "Error al crear la variedad: " + ex.Message, "OK");
        }
    }

    // LEER VARIEDADES
    private async void cmdLeer_Clicked(object sender, EventArgs e)
    {
        try
        {
            CargarVariedades();

            await DisplayAlertAsync("Información",
                "Listado de variedades actualizado", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    // SELECCIONAR VARIEDAD
    private void VariedadesCollectionView_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        Variedad variedadSeleccionada =
            e.CurrentSelection.FirstOrDefault() as Variedad;

        if (variedadSeleccionada != null)
        {
            IdEntry.Text = variedadSeleccionada.Id.ToString();
            NombreEntry.Text = variedadSeleccionada.Nombre;
            ColorEntry.Text = variedadSeleccionada.Color;
            LongitudMinEntry.Text =
                variedadSeleccionada.LongitudMinCm.ToString();
            LongitudMaxEntry.Text =
                variedadSeleccionada.LongitudMaxCm.ToString();

            VariedadesCollectionView.SelectedItem = null;
        }
    }

    // ACTUALIZAR VARIEDAD
    private async void cmdActualizar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdEntry.Text, out int id) ||
                string.IsNullOrWhiteSpace(NombreEntry.Text) ||
                string.IsNullOrWhiteSpace(ColorEntry.Text) ||
                !double.TryParse(LongitudMinEntry.Text, out double min) ||
                !double.TryParse(LongitudMaxEntry.Text, out double max))
            {
                await DisplayAlertAsync("Información",
                    "Seleccione una variedad e ingrese los datos correctamente",
                    "OK");
                return;
            }

            if (min <= 0 || max < min)
            {
                await DisplayAlertAsync("Validación",
                    "Verifique las longitudes mínima y máxima", "OK");
                return;
            }

            Variedad variedad = new Variedad
            {
                Id = id,
                Nombre = NombreEntry.Text.Trim(),
                Color = ColorEntry.Text.Trim(),
                LongitudMinCm = min,
                LongitudMaxCm = max
            };

            bool actualizado = db.ActualizarVariedad(variedad);

            if (actualizado)
            {
                await DisplayAlertAsync("Éxito",
                    "Variedad actualizada correctamente", "OK");
                cmdLimpiar_Clicked(sender, e);
                CargarVariedades();
            }
            else
            {
                await DisplayAlertAsync("Información",
                    "No se encontró la variedad", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error",
                "Error al actualizar: " + ex.Message, "OK");
        }
    }

    // ELIMINAR VARIEDAD
    private async void cmdBorrar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdEntry.Text, out int id))
            {
                await DisplayAlertAsync("Información",
                    "Seleccione una variedad para eliminar", "OK");
                return;
            }

            bool confirmar = await DisplayAlertAsync("Confirmar",
                "¿Desea eliminar esta variedad?", "Sí", "No");

            if (!confirmar)
                return;

            bool eliminado = db.EliminarVariedad(id);

            if (eliminado)
            {
                await DisplayAlertAsync("Éxito",
                    "Variedad eliminada correctamente", "OK");
                cmdLimpiar_Clicked(sender, e);
                CargarVariedades();
            }
            else
            {
                await DisplayAlertAsync("Información",
                    "No se encontró la variedad", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error",
                "No se pudo eliminar. Puede estar asociada a un bonche. "
                + ex.Message, "OK");
        }
    }

    // LIMPIAR CAMPOS
    private void cmdLimpiar_Clicked(object sender, EventArgs e)
    {
        IdEntry.Text = string.Empty;
        NombreEntry.Text = string.Empty;
        ColorEntry.Text = string.Empty;
        LongitudMinEntry.Text = string.Empty;
        LongitudMaxEntry.Text = string.Empty;
    }

    private async void cmdVerCajas_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ListaCajas());
    }
}