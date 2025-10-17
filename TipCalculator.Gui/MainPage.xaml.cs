namespace TipCalculator.Gui
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            LimpiarInformacion();
        }

       private void OnCalcularButton_Clicked(object sender, EventArgs e)
        {
            decimal ImporteConsumo = Convert.ToDecimal(ConsumoEntry.Text);
            decimal NumPersonas = Convert.ToDecimal(PersonasEntry.Text);
            decimal Propina = Convert.ToDecimal(PropinaEntry.Text);

            decimal PropinaTotal = CalcularImporteDePropinaTotal(ImporteConsumo, Propina);
            decimal PropinaPorPersona = CalcularPropinaPorPersona(PropinaTotal, NumPersonas);
            decimal ImporteTotal = CalcularImporteTotal(ImporteConsumo, PropinaTotal);
            decimal ImporteTotalPorPersona = CalcularImporteTotalPorPersona(ImporteTotal, NumPersonas);

            ImportePropinaLabel.Text = PropinaTotal.ToString("c2");
            PropinaPorPersonaLabel.Text = PropinaPorPersona.ToString("c2");
            ImporteTotalLabel.Text = ImporteTotal.ToString("C2");
            TotalPorPersonaLabel.Text = ImporteTotalPorPersona.ToString("C2");

        }
        decimal CalcularImporteDePropinaTotal(decimal ImporteConsumo, decimal Propina)
        {
            return (Propina / 100) * ImporteConsumo;
        }

        decimal CalcularPropinaPorPersona(decimal PropinaTotal, decimal NumPersonas)
        {
            return PropinaTotal / NumPersonas;
        }

        decimal CalcularImporteTotal(decimal ImporteConsumo, decimal PropinaTotal)
        {
            return ImporteConsumo + PropinaTotal;
        }

        decimal CalcularImporteTotalPorPersona(decimal ImporteTotal, decimal NumPersonas)
        {
            return ImporteTotal / NumPersonas;
        }
        private void LimpiarInformacion()
        {
            ConsumoEntry.Text = string.Empty;
            PersonasEntry.Text = string.Empty;
            PropinaEntry.Text = string.Empty;
            ImportePropinaLabel.Text = string.Empty;
            PropinaPorPersonaLabel.Text = string.Empty;
            ImporteTotalLabel.Text = string.Empty;
            TotalPorPersonaLabel.Text = string.Empty;
        }
        private void OnLimpiarInformacionButtonCliked(object sender, EventArgs e)
        {
            LimpiarInformacion();
        }
    }
}
