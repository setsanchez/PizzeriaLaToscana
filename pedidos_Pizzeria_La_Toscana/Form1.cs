namespace pedidos_Pizzeria_La_Toscana

{
    using System.Drawing;
    using System.Drawing.Drawing2D;
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void pnlResumen_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, pnlResumen.ClientRectangle, Color.DarkGreen, ButtonBorderStyle.Solid);
        }

        private void pnlEncabezado_Paint(object sender, PaintEventArgs e)
        {
            Color colorNegroVerdoso = Color.FromArgb(18, 30, 22);
            Color colorVerdeElegante = Color.FromArgb(40, 100, 60);

            using (LinearGradientBrush brush = new LinearGradientBrush(
                pnlEncabezado.ClientRectangle,
                colorNegroVerdoso,
                colorVerdeElegante,
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, pnlEncabezado.ClientRectangle);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //vinculos de los groupBox
            rdbPersonal.CheckedChanged += Tamano_CheckedChanged; 
            rdbMediana.CheckedChanged += Tamano_CheckedChanged; 
            rdbFamiliar.CheckedChanged += Tamano_CheckedChanged;

            //limites de cantidad
            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 20;
            nudCantidad.Value = 1;

            //Estado inicial de contenedores
            grpExtras.Enabled = false;
            pnlResumen.Visible = false;

        }

        private void Tamano_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbPersonal.Checked || rdbMediana.Checked || rdbFamiliar.Checked)
            {
                grpExtras.Enabled = true;
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor, ingrese el nombre del cliente.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Por favor, ingrese el teléfono del cliente.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return;
            }

            if (!rdbPersonal.Checked && !rdbMediana.Checked && !rdbFamiliar.Checked)
            {
                MessageBox.Show("Debe seleccionar un tamaño de pizza.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rdbLlevar.Checked && !rdbDomicilio.Checked && !rdbLocal.Checked)
            {
                MessageBox.Show("Debe seleccionar un tipo de entrega.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Calculo del tamaño de la pizza
            double precioTamano = 0;
            if (rdbPersonal.Checked) precioTamano = 250;
            else if (rdbMediana.Checked) precioTamano = 450;
            else if (rdbFamiliar.Checked) precioTamano = 700;

            //Calculo de los extras
            double precioExtras = 0;
            if (chkQueso.Checked) precioExtras += 80;
            if (chkPepperoni.Checked) precioExtras += 100;
            if (chkVegetales.Checked) precioExtras += 60;

            //Subtotal y cantidad
            int cantidad = (int)nudCantidad.Value;
            double subtotal = (precioTamano + precioExtras) * cantidad;

            //Descuentos y racargos segun la entrega
            double descuento = 0;
            double recargo = 0;

            if (rdbLlevar.Checked)
            {
                descuento = subtotal * 0.05;
            }
            else if (rdbDomicilio.Checked)
            {
                recargo = 150.00;
            }

            //Total a pagar
            double total = subtotal - descuento + recargo;

            //Resutados
            lblSubtotal.Text = $"RD$ {subtotal:N2}";
            lblDescuento.Text = $"RD$ {descuento:N2}";
            lblRecargo.Text = $"RD$ {recargo:N2}";
            lblTotal.Text = $"RD$ {total:N2}";

            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudCantidad.Value = 1;

            rdbPersonal.Checked = false;
            rdbMediana.Checked = false;
            rdbFamiliar.Checked = false;

            chkQueso.Checked = false;
            chkPepperoni.Checked = false;
            chkVegetales.Checked = false;

            rdbLlevar.Checked = false;
            rdbDomicilio.Checked = false;
            rdbLocal.Checked = false;

            grpExtras.Enabled = false;
            pnlResumen.Visible = false;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}

