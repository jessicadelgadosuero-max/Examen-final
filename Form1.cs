using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Reservas_de_hotel
{
    public partial class fmrReservas : Form
    {
        // Tarifas por noche
        const decimal tarifaSencilla = 2000m;
        const decimal tarifaDoble = 3200m;
        const decimal tarifaSuite = 5500m;

        // Contador y acumulador global
        int contadorReservas = 0;
        decimal acumuladorIngresos = 0m;

        public fmrReservas()
        {
            InitializeComponent();

            // Configurar valores iniciales
            cboTipo.Items.Clear();
            cboTipo.Items.AddRange(new object[] { "Sencilla", "Doble", "Suite" });
            cboTipo.SelectedIndex = -1;

            // Configurar rangos de NumericUpDown para evitar errores al escribir
            txtHabitacion.Minimum = 0;
            txtHabitacion.Maximum = 9999;
            txtHabitacion.Value = 0;

            txtNoches.Minimum = 0;
            txtNoches.Maximum = 9999;
            txtNoches.Value = 0;

            lblContador.Text = "0";
            lblAcumulado.Text = "RD$ 0.00";

            // Conectar eventos de botones
            btnRegistrar.Click += btnRegistrar_Click;
            btnSalir.Click += btnSalir_Click;
        }

        // Registrar y calcular la reserva
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool hayError = false;

            // Validar huésped (no vacío, sin números ni símbolos)
            string huesped = txtHuesped.Text.Trim();
            if (string.IsNullOrEmpty(huesped) || !Regex.IsMatch(huesped, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
            {
                errorProvider1.SetError(txtHuesped, "Ingrese un nombre válido sin números ni símbolos.");
                hayError = true;
            }

            // Validar teléfono (10 dígitos, permite guiones)
            string soloDigitos = txtTelefono.Text.Replace("-", "").Trim();
            if (!Regex.IsMatch(soloDigitos, @"^\d{10}$"))
            {
                errorProvider1.SetError(txtTelefono, "Debe tener 10 dígitos (se permiten guiones).");
                hayError = true;
            }

            // Validar habitación (101 a 120)
            int habitacion = (int)txtHabitacion.Value;
            if (habitacion < 101 || habitacion > 120)
            {
                errorProvider1.SetError(txtHabitacion, "La habitación debe estar entre 101 y 120.");
                hayError = true;
            }

            // Validar tipo de habitación
            if (cboTipo.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboTipo, "Seleccione un tipo de habitación.");
                hayError = true;
            }

            // Validar noches (entero entre 1 y 30)
            int noches = (int)txtNoches.Value;
            if (noches < 1 || noches > 30)
            {
                errorProvider1.SetError(txtNoches, "Las noches deben ser un entero entre 1 y 30.");
                hayError = true;
            }

            if (hayError)
            {
                MessageBox.Show("Hay campos inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Advertencia si pasa de 15 noches
            if (noches > 15)
            {
                DialogResult gerencia = MessageBox.Show(
                    "Estadía de más de 15 noches, que requiere confirmación de gerencia. ¿Desea continuar?",
                    "Advertencia",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (gerencia == DialogResult.No)
                {
                    return;
                }
            }

            // Calcular tarifa, descuento (10% desde 5 noches), ITBIS (18%) y total
            decimal tarifa = cboTipo.SelectedItem.ToString() == "Sencilla" ? tarifaSencilla :
                             cboTipo.SelectedItem.ToString() == "Doble" ? tarifaDoble : tarifaSuite;

            decimal importe = tarifa * noches;
            if (noches >= 5)
            {
                importe -= importe * 0.10m;
            }

            decimal itbis = importe * 0.18m;
            decimal total = importe + itbis;

            // Actualizar contador y acumulador
            contadorReservas++;
            acumuladorIngresos += total;

            lblContador.Text = contadorReservas.ToString();
            lblAcumulado.Text = "RD$ " + acumuladorIngresos.ToString("N2");

            // Mostrar importe, ITBIS y total en el mensaje
            MessageBox.Show(
                $"Habitación: {habitacion}\nImporte: RD$ {importe:N2}\nITBIS: RD$ {itbis:N2}\nTotal: RD$ {total:N2}",
                "Información - Reserva registrada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            btnRegistrar.Enabled = false;
        }

        // Limpiar campos para nueva reserva sin borrar acumulados (conectado a tu Designer)
        private void button2_Click(object sender, EventArgs e)
        {
            txtHuesped.Clear();
            txtTelefono.Clear();
            txtHabitacion.Value = 0;
            cboTipo.SelectedIndex = -1;
            txtNoches.Value = 0;

            errorProvider1.Clear();
            btnRegistrar.Enabled = true;
            txtHuesped.Focus();
        }

        // Confirmar y salir
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea confirmar la reserva y salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void fmrReservas_Load(object sender, EventArgs e)
        {

        }
    }
}