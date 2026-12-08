using ArtesJhomar_Ex.Data;
using ArtesJhomar_Ex.Models;

namespace ArtesJhomar_Ex;

public partial class RegistroBonche : ContentPage
{
    FincaDatabase db;
    Caja cajaActual;
    Bonche boncheActual;

    public RegistroBonche(Caja caja, Bonche bonche = null)
    {
        InitializeComponent();

        db = new FincaDatabase();
        cajaActual = caja;
        boncheActual = bonche;

        CargarVariedades();

        if (boncheActual != null)
        {
            // MODO EDICION
            IdEntry.Text = boncheActual.Id.ToString();
            VariedadPicker.SelectedItem =
                ((List<Variedad>)VariedadPicker.ItemsSource)
                .FirstOrDefault(v => v.Id == boncheActual.VariedadId);

            BloqueEntry.Text = boncheActual.Bloque;
            CosechadorEntry.Text = boncheActual.Cosechador;
            LongitudEntry.Text = boncheActual.LongitudCm.ToString();
            TallosEntry.Text = boncheActual.Tallos.ToString();
            RechazadoSwitch.IsToggled = boncheActual.Rechazado;
            CausaRechazoEntry.Text = boncheActual.CausaRechazo;
        }
    }

    // CARGAR VARIEDADES
    private void CargarVariedades()
    {
        VariedadPicker.ItemsSource = db.LeerVariedades();
        VariedadPicker.ItemDisplayBinding =
            new Binding("Nombre");
    }

    // CALCULAR TALLOS AUTOMATICAMENTE
    private void LongitudEntry_TextChanged(
        object sender, TextChangedEventArgs e)
    {
        if (double.TryParse(LongitudEntry.Text, out double longitud)
            && longitud > 0)
        {
            TallosEntry.Text = longitud >= 80 ? "20" : "25";
        }
        else
        {
            TallosEntry.Text = string.Empty;
        }
    }

    // GUARDAR BONCHE
    private async void cmdGuardar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (cajaActual.Estado != "Armando")
            {
                await DisplayAlertAsync("Información",
                    "No se puede modificar una caja cerrada", "OK");
                return;
            }

            if (VariedadPicker.SelectedItem == null ||
                string.IsNullOrWhiteSpace(BloqueEntry.Text) ||
                string.IsNullOrWhiteSpace(CosechadorEntry.Text) ||
                !double.TryParse(LongitudEntry.Text, out double longitud))
            {
                await DisplayAlertAsync("Información",
                    "Complete todos los campos correctamente", "OK");
                return;
            }

            Variedad variedadSeleccionada =
                (Variedad)VariedadPicker.SelectedItem;

            // VALIDAR LONGITUD
            if (longitud < variedadSeleccionada.LongitudMinCm ||
                longitud > variedadSeleccionada.LongitudMaxCm)
            {
                await DisplayAlertAsync("Validación",
                    "La longitud debe estar entre " +
                    variedadSeleccionada.LongitudMinCm + " y " +
                    variedadSeleccionada.LongitudMaxCm + " cm",
                    "OK");
                return;
            }

            // VALIDAR CAUSA DE RECHAZO
            if (RechazadoSwitch.IsToggled &&
                string.IsNullOrWhiteSpace(CausaRechazoEntry.Text))
            {
                await DisplayAlertAsync("Validación",
                    "Debe ingresar la causa del rechazo", "OK");
                return;
            }

            // VALIDAR LIMITE QB / HB
            if (!RechazadoSwitch.IsToggled)
            {
                int limite = cajaActual.TipoCaja == "QB" ? 4 : 8;

                int cantidadActual = db.ContarBonchesAceptados(
                    cajaActual.Id,
                    boncheActual?.Id
                );

                if (cantidadActual >= limite)
                {
                    await DisplayAlertAsync("Límite alcanzado",
                        "La caja " + cajaActual.TipoCaja +
                        " admite máximo " + limite +
                        " bonches aceptados", "OK");
                    return;
                }
            }

            // CALCULAR TALLOS
            int tallos = longitud >= 80 ? 20 : 25;

            Bonche bonche = new Bonche
            {
                CajaId = cajaActual.Id,
                VariedadId = variedadSeleccionada.Id,
                Bloque = BloqueEntry.Text.Trim(),
                Cosechador = CosechadorEntry.Text.Trim(),
                Tallos = tallos,
                LongitudCm = longitud,
                Rechazado = RechazadoSwitch.IsToggled,
                CausaRechazo = RechazadoSwitch.IsToggled
                    ? CausaRechazoEntry.Text.Trim()
                    : null
            };

            if (boncheActual == null)
            {
                // CREAR
                db.InsertarBonche(bonche);

                await DisplayAlertAsync("Éxito",
                    "Bonche registrado correctamente", "OK");
            }
            else
            {
                // ACTUALIZAR
                bonche.Id = boncheActual.Id;

                bool actualizado = db.ActualizarBonche(bonche);

                if (!actualizado)
                {
                    await DisplayAlertAsync("Información",
                        "No se pudo actualizar el bonche", "OK");
                    return;
                }

                await DisplayAlertAsync("Éxito",
                    "Bonche actualizado correctamente", "OK");
            }

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error",
                "Error al guardar el bonche: " + ex.Message, "OK");
        }
    }

    // CANCELAR
    private async void cmdCancelar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}