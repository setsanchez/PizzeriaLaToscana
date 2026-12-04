namespace pedidos_Pizzeria_La_Toscana
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlEncabezado = new Panel();
            label2 = new Label();
            label1 = new Label();
            grpCliente = new GroupBox();
            nudCantidad = new NumericUpDown();
            txtTelefono = new TextBox();
            txtNombre = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            grpTamano = new GroupBox();
            rdbFamiliar = new RadioButton();
            rdbMediana = new RadioButton();
            rdbPersonal = new RadioButton();
            grpExtras = new GroupBox();
            chkVegetales = new CheckBox();
            chkPepperoni = new CheckBox();
            chkQueso = new CheckBox();
            grpEntrega = new GroupBox();
            rdbLocal = new RadioButton();
            rdbDomicilio = new RadioButton();
            rdbLlevar = new RadioButton();
            pnlResumen = new Panel();
            lblSubtotal = new Label();
            lblDescuento = new Label();
            lblRecargo = new Label();
            lblTotal = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            pnlBotones = new Panel();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnCalcular = new Button();
            pnlEncabezado.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            grpTamano.SuspendLayout();
            grpExtras.SuspendLayout();
            grpEntrega.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.Transparent;
            pnlEncabezado.Controls.Add(label2);
            pnlEncabezado.Controls.Add(label1);
            pnlEncabezado.ForeColor = Color.White;
            pnlEncabezado.Location = new Point(12, 12);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(761, 79);
            pnlEncabezado.TabIndex = 0;
            pnlEncabezado.Paint += pnlEncabezado_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(306, 42);
            label2.Name = "label2";
            label2.Size = new Size(143, 20);
            label2.TabIndex = 1;
            label2.Text = "Registro de pedidos";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(253, 11);
            label1.Name = "label1";
            label1.Size = new Size(260, 31);
            label1.TabIndex = 0;
            label1.Text = "PIZZERIA LA TOSCANA";
            // 
            // grpCliente
            // 
            grpCliente.Controls.Add(nudCantidad);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(label5);
            grpCliente.Controls.Add(label4);
            grpCliente.Controls.Add(label3);
            grpCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpCliente.ForeColor = Color.DarkGreen;
            grpCliente.Location = new Point(12, 114);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(761, 120);
            grpCliente.TabIndex = 1;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del pedido";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(507, 73);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(112, 27);
            nudCantidad.TabIndex = 7;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(159, 73);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(197, 27);
            txtTelefono.TabIndex = 6;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(159, 30);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(572, 27);
            txtNombre.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(412, 76);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 4;
            label5.Text = "Cantidad:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(18, 76);
            label4.Name = "label4";
            label4.Size = new Size(70, 20);
            label4.TabIndex = 3;
            label4.Text = "Teléfono:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(18, 33);
            label3.Name = "label3";
            label3.Size = new Size(135, 20);
            label3.TabIndex = 2;
            label3.Text = "Nombre completo:";
            // 
            // grpTamano
            // 
            grpTamano.Controls.Add(rdbFamiliar);
            grpTamano.Controls.Add(rdbMediana);
            grpTamano.Controls.Add(rdbPersonal);
            grpTamano.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpTamano.ForeColor = Color.DarkGreen;
            grpTamano.Location = new Point(12, 240);
            grpTamano.Name = "grpTamano";
            grpTamano.Size = new Size(241, 134);
            grpTamano.TabIndex = 2;
            grpTamano.TabStop = false;
            grpTamano.Text = "Tamaño";
            // 
            // rdbFamiliar
            // 
            rdbFamiliar.AutoSize = true;
            rdbFamiliar.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbFamiliar.ForeColor = Color.Black;
            rdbFamiliar.Location = new Point(18, 97);
            rdbFamiliar.Name = "rdbFamiliar";
            rdbFamiliar.Size = new Size(82, 24);
            rdbFamiliar.TabIndex = 2;
            rdbFamiliar.TabStop = true;
            rdbFamiliar.Text = "Familiar";
            rdbFamiliar.UseVisualStyleBackColor = true;
            // 
            // rdbMediana
            // 
            rdbMediana.AutoSize = true;
            rdbMediana.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbMediana.ForeColor = Color.Black;
            rdbMediana.Location = new Point(18, 67);
            rdbMediana.Name = "rdbMediana";
            rdbMediana.Size = new Size(88, 24);
            rdbMediana.TabIndex = 1;
            rdbMediana.TabStop = true;
            rdbMediana.Text = "Mediana";
            rdbMediana.UseVisualStyleBackColor = true;
            // 
            // rdbPersonal
            // 
            rdbPersonal.AutoSize = true;
            rdbPersonal.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbPersonal.ForeColor = Color.Black;
            rdbPersonal.Location = new Point(18, 37);
            rdbPersonal.Name = "rdbPersonal";
            rdbPersonal.Size = new Size(85, 24);
            rdbPersonal.TabIndex = 0;
            rdbPersonal.TabStop = true;
            rdbPersonal.Text = "Personal";
            rdbPersonal.UseVisualStyleBackColor = true;
            // 
            // grpExtras
            // 
            grpExtras.Controls.Add(chkVegetales);
            grpExtras.Controls.Add(chkPepperoni);
            grpExtras.Controls.Add(chkQueso);
            grpExtras.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpExtras.ForeColor = Color.DarkGreen;
            grpExtras.Location = new Point(274, 240);
            grpExtras.Name = "grpExtras";
            grpExtras.Size = new Size(241, 134);
            grpExtras.TabIndex = 3;
            grpExtras.TabStop = false;
            grpExtras.Text = "Extras";
            // 
            // chkVegetales
            // 
            chkVegetales.AutoSize = true;
            chkVegetales.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkVegetales.ForeColor = Color.Black;
            chkVegetales.Location = new Point(20, 98);
            chkVegetales.Name = "chkVegetales";
            chkVegetales.Size = new Size(95, 24);
            chkVegetales.TabIndex = 2;
            chkVegetales.Text = "Vegetales";
            chkVegetales.UseVisualStyleBackColor = true;
            // 
            // chkPepperoni
            // 
            chkPepperoni.AutoSize = true;
            chkPepperoni.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkPepperoni.ForeColor = Color.Black;
            chkPepperoni.Location = new Point(20, 68);
            chkPepperoni.Name = "chkPepperoni";
            chkPepperoni.Size = new Size(98, 24);
            chkPepperoni.TabIndex = 1;
            chkPepperoni.Text = "Pepperoni";
            chkPepperoni.UseVisualStyleBackColor = true;
            // 
            // chkQueso
            // 
            chkQueso.AutoSize = true;
            chkQueso.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkQueso.ForeColor = Color.Black;
            chkQueso.Location = new Point(20, 37);
            chkQueso.Name = "chkQueso";
            chkQueso.Size = new Size(110, 24);
            chkQueso.TabIndex = 0;
            chkQueso.Text = "Queso extra";
            chkQueso.UseVisualStyleBackColor = true;
            // 
            // grpEntrega
            // 
            grpEntrega.Controls.Add(rdbLocal);
            grpEntrega.Controls.Add(rdbDomicilio);
            grpEntrega.Controls.Add(rdbLlevar);
            grpEntrega.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpEntrega.ForeColor = Color.DarkGreen;
            grpEntrega.Location = new Point(532, 240);
            grpEntrega.Name = "grpEntrega";
            grpEntrega.Size = new Size(241, 134);
            grpEntrega.TabIndex = 4;
            grpEntrega.TabStop = false;
            grpEntrega.Text = "Entrega";
            // 
            // rdbLocal
            // 
            rdbLocal.AutoSize = true;
            rdbLocal.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbLocal.ForeColor = Color.Black;
            rdbLocal.Location = new Point(26, 97);
            rdbLocal.Name = "rdbLocal";
            rdbLocal.Size = new Size(98, 24);
            rdbLocal.TabIndex = 4;
            rdbLocal.TabStop = true;
            rdbLocal.Text = "En el local";
            rdbLocal.UseVisualStyleBackColor = true;
            // 
            // rdbDomicilio
            // 
            rdbDomicilio.AutoSize = true;
            rdbDomicilio.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbDomicilio.ForeColor = Color.Black;
            rdbDomicilio.Location = new Point(26, 68);
            rdbDomicilio.Name = "rdbDomicilio";
            rdbDomicilio.Size = new Size(107, 24);
            rdbDomicilio.TabIndex = 3;
            rdbDomicilio.TabStop = true;
            rdbDomicilio.Text = "A domicilio";
            rdbDomicilio.UseVisualStyleBackColor = true;
            // 
            // rdbLlevar
            // 
            rdbLlevar.AutoSize = true;
            rdbLlevar.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbLlevar.ForeColor = Color.Black;
            rdbLlevar.Location = new Point(26, 37);
            rdbLlevar.Name = "rdbLlevar";
            rdbLlevar.Size = new Size(98, 24);
            rdbLlevar.TabIndex = 2;
            rdbLlevar.TabStop = true;
            rdbLlevar.Text = "Para llevar";
            rdbLlevar.UseVisualStyleBackColor = true;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.MistyRose;
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(label9);
            pnlResumen.Controls.Add(label8);
            pnlResumen.Controls.Add(label7);
            pnlResumen.Controls.Add(label6);
            pnlResumen.Location = new Point(12, 393);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(761, 164);
            pnlResumen.TabIndex = 5;
            pnlResumen.Paint += pnlResumen_Paint;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(159, 18);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(0, 20);
            lblSubtotal.TabIndex = 9;
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(159, 50);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(0, 20);
            lblDescuento.TabIndex = 8;
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Location = new Point(159, 80);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(0, 20);
            lblRecargo.TabIndex = 7;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.DarkGreen;
            lblTotal.Location = new Point(209, 123);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(0, 31);
            lblTotal.TabIndex = 6;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.DarkGreen;
            label9.Location = new Point(18, 123);
            label9.Name = "label9";
            label9.Size = new Size(191, 31);
            label9.TabIndex = 5;
            label9.Text = "TOTAL A PAGAR:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(18, 80);
            label8.Name = "label8";
            label8.Size = new Size(67, 20);
            label8.TabIndex = 4;
            label8.Text = "Recargo:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(18, 50);
            label7.Name = "label7";
            label7.Size = new Size(82, 20);
            label7.TabIndex = 3;
            label7.Text = "Descuento:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(18, 18);
            label6.Name = "label6";
            label6.Size = new Size(68, 20);
            label6.TabIndex = 2;
            label6.Text = "Subtotal:";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.MistyRose;
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Location = new Point(12, 563);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(761, 61);
            pnlBotones.TabIndex = 6;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(486, 8);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(157, 44);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(292, 8);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(157, 44);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(84, 8);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(157, 44);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(785, 636);
            Controls.Add(pnlBotones);
            Controls.Add(pnlResumen);
            Controls.Add(grpEntrega);
            Controls.Add(grpExtras);
            Controls.Add(grpTamano);
            Controls.Add(grpCliente);
            Controls.Add(pnlEncabezado);
            Name = "Form1";
            Text = "La Toscana - Pedidos";
            Load += Form1_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            grpTamano.ResumeLayout(false);
            grpTamano.PerformLayout();
            grpExtras.ResumeLayout(false);
            grpExtras.PerformLayout();
            grpEntrega.ResumeLayout(false);
            grpEntrega.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private GroupBox grpCliente;
        private GroupBox grpTamano;
        private GroupBox grpExtras;
        private GroupBox grpEntrega;
        private Panel pnlResumen;
        private Panel pnlBotones;
        private Button btnSalir;
        private Button btnLimpiar;
        private Button btnCalcular;
        private Label label1;
        private Label label2;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txtTelefono;
        private TextBox txtNombre;
        private NumericUpDown nudCantidad;
        private RadioButton rdbFamiliar;
        private RadioButton rdbMediana;
        private RadioButton rdbPersonal;
        private CheckBox chkQueso;
        private CheckBox chkVegetales;
        private CheckBox chkPepperoni;
        private RadioButton rdbLocal;
        private RadioButton rdbDomicilio;
        private RadioButton rdbLlevar;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label lblTotal;
        private Label lblSubtotal;
        private Label lblDescuento;
        private Label lblRecargo;
    }
}
