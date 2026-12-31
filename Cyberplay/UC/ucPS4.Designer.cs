namespace Cyberplay
{
    partial class ucPS4
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucPS4));
            this.pnlTarifas = new System.Windows.Forms.Panel();
            this.rb2M = new System.Windows.Forms.RadioButton();
            this.rb3M = new System.Windows.Forms.RadioButton();
            this.rb4M = new System.Windows.Forms.RadioButton();
            this.pnlPrincipal = new System.Windows.Forms.Panel();
            this.cmsSesion = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiVenderProducto = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAgregarNota = new System.Windows.Forms.ToolStripMenuItem();
            this.pbMoney = new System.Windows.Forms.PictureBox();
            this.pbPlay = new System.Windows.Forms.PictureBox();
            this.pbCarrito = new System.Windows.Forms.PictureBox();
            this.pbNota = new System.Windows.Forms.PictureBox();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblTiempoJugado = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblTiempoLimite = new System.Windows.Forms.Label();
            this.rbLimitado = new System.Windows.Forms.RadioButton();
            this.rbLibre = new System.Windows.Forms.RadioButton();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblCronometro = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip2 = new System.Windows.Forms.ToolTip(this.components);
            this.tsmIniciar = new System.Windows.Forms.ToolStripMenuItem();
            this.minutosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.minutosToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.minutosToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.horaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmAumentar = new System.Windows.Forms.ToolStripMenuItem();
            this.horaToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.minutosToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.minutosToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.minutosToolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlTarifas.SuspendLayout();
            this.pnlPrincipal.SuspendLayout();
            this.cmsSesion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbMoney)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPlay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCarrito)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbNota)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTarifas
            // 
            this.pnlTarifas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.pnlTarifas.Controls.Add(this.rb2M);
            this.pnlTarifas.Controls.Add(this.rb3M);
            this.pnlTarifas.Controls.Add(this.rb4M);
            this.pnlTarifas.Location = new System.Drawing.Point(53, -7);
            this.pnlTarifas.Name = "pnlTarifas";
            this.pnlTarifas.Size = new System.Drawing.Size(131, 34);
            this.pnlTarifas.TabIndex = 6;
            // 
            // rb2M
            // 
            this.rb2M.AutoSize = true;
            this.rb2M.Checked = true;
            this.rb2M.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rb2M.Location = new System.Drawing.Point(14, 11);
            this.rb2M.Name = "rb2M";
            this.rb2M.Size = new System.Drawing.Size(40, 17);
            this.rb2M.TabIndex = 2;
            this.rb2M.TabStop = true;
            this.rb2M.Text = "2M";
            this.rb2M.UseVisualStyleBackColor = true;
            this.rb2M.CheckedChanged += new System.EventHandler(this.rb2M_CheckedChanged);
            // 
            // rb3M
            // 
            this.rb3M.AutoSize = true;
            this.rb3M.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rb3M.Location = new System.Drawing.Point(54, 11);
            this.rb3M.Name = "rb3M";
            this.rb3M.Size = new System.Drawing.Size(40, 17);
            this.rb3M.TabIndex = 1;
            this.rb3M.Text = "3M";
            this.rb3M.UseVisualStyleBackColor = true;
            this.rb3M.CheckedChanged += new System.EventHandler(this.rb3M_CheckedChanged);
            // 
            // rb4M
            // 
            this.rb4M.AutoSize = true;
            this.rb4M.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rb4M.Location = new System.Drawing.Point(94, 11);
            this.rb4M.Name = "rb4M";
            this.rb4M.Size = new System.Drawing.Size(40, 17);
            this.rb4M.TabIndex = 0;
            this.rb4M.Text = "4M";
            this.rb4M.UseVisualStyleBackColor = true;
            this.rb4M.CheckedChanged += new System.EventHandler(this.rb4M_CheckedChanged);
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.pnlPrincipal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPrincipal.ContextMenuStrip = this.cmsSesion;
            this.pnlPrincipal.Controls.Add(this.pbMoney);
            this.pnlPrincipal.Controls.Add(this.pbPlay);
            this.pnlPrincipal.Controls.Add(this.pbCarrito);
            this.pnlPrincipal.Controls.Add(this.pbNota);
            this.pnlPrincipal.Controls.Add(this.pnlTarifas);
            this.pnlPrincipal.Controls.Add(this.lblUsuario);
            this.pnlPrincipal.Controls.Add(this.lblTiempoJugado);
            this.pnlPrincipal.Controls.Add(this.groupBox1);
            this.pnlPrincipal.Controls.Add(this.lblTiempoLimite);
            this.pnlPrincipal.Controls.Add(this.rbLimitado);
            this.pnlPrincipal.Controls.Add(this.rbLibre);
            this.pnlPrincipal.Controls.Add(this.lblTotal);
            this.pnlPrincipal.Controls.Add(this.lblCronometro);
            this.pnlPrincipal.Controls.Add(this.lblNombre);
            this.pnlPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPrincipal.Location = new System.Drawing.Point(0, 0);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Size = new System.Drawing.Size(189, 198);
            this.pnlPrincipal.TabIndex = 5;
            this.pnlPrincipal.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlPrincipal_Paint);
            this.pnlPrincipal.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlPrincipal_MouseDown);
            // 
            // cmsSesion
            // 
            this.cmsSesion.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmIniciar,
            this.tsmAumentar,
            this.tsmiVenderProducto,
            this.mnuAgregarNota});
            this.cmsSesion.Name = "cmsSesion";
            this.cmsSesion.Size = new System.Drawing.Size(188, 114);
            // 
            // tsmiVenderProducto
            // 
            this.tsmiVenderProducto.Name = "tsmiVenderProducto";
            this.tsmiVenderProducto.Size = new System.Drawing.Size(187, 22);
            this.tsmiVenderProducto.Text = "Vender Producto";
            this.tsmiVenderProducto.Click += new System.EventHandler(this.venderProductoToolStripMenuItem_Click);
            // 
            // mnuAgregarNota
            // 
            this.mnuAgregarNota.Name = "mnuAgregarNota";
            this.mnuAgregarNota.Size = new System.Drawing.Size(187, 22);
            this.mnuAgregarNota.Text = "Agregar /  Editar nota";
            this.mnuAgregarNota.Click += new System.EventHandler(this.mnuAgregarNota_Click);
            // 
            // pbMoney
            // 
            this.pbMoney.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbMoney.Image = ((System.Drawing.Image)(resources.GetObject("pbMoney.Image")));
            this.pbMoney.InitialImage = ((System.Drawing.Image)(resources.GetObject("pbMoney.InitialImage")));
            this.pbMoney.Location = new System.Drawing.Point(96, 136);
            this.pbMoney.Name = "pbMoney";
            this.pbMoney.Size = new System.Drawing.Size(28, 28);
            this.pbMoney.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbMoney.TabIndex = 15;
            this.pbMoney.TabStop = false;
            this.pbMoney.Visible = false;
            this.pbMoney.Click += new System.EventHandler(this.pbMoney_Click);
            // 
            // pbPlay
            // 
            this.pbPlay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbPlay.Image = global::Cyberplay.Properties.Resources.imgPlay;
            this.pbPlay.InitialImage = ((System.Drawing.Image)(resources.GetObject("pbPlay.InitialImage")));
            this.pbPlay.Location = new System.Drawing.Point(61, 136);
            this.pbPlay.Name = "pbPlay";
            this.pbPlay.Size = new System.Drawing.Size(28, 28);
            this.pbPlay.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPlay.TabIndex = 14;
            this.pbPlay.TabStop = false;
            this.pbPlay.Click += new System.EventHandler(this.pbPlay_Click);
            // 
            // pbCarrito
            // 
            this.pbCarrito.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbCarrito.Image = ((System.Drawing.Image)(resources.GetObject("pbCarrito.Image")));
            this.pbCarrito.Location = new System.Drawing.Point(147, 43);
            this.pbCarrito.Name = "pbCarrito";
            this.pbCarrito.Size = new System.Drawing.Size(30, 30);
            this.pbCarrito.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbCarrito.TabIndex = 13;
            this.pbCarrito.TabStop = false;
            this.pbCarrito.Visible = false;
            this.pbCarrito.Click += new System.EventHandler(this.pbCarrito_Click);
            // 
            // pbNota
            // 
            this.pbNota.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbNota.Image = ((System.Drawing.Image)(resources.GetObject("pbNota.Image")));
            this.pbNota.Location = new System.Drawing.Point(7, 43);
            this.pbNota.Name = "pbNota";
            this.pbNota.Size = new System.Drawing.Size(30, 34);
            this.pbNota.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbNota.TabIndex = 12;
            this.pbNota.TabStop = false;
            this.pbNota.Visible = false;
            this.pbNota.Click += new System.EventHandler(this.pbNota_Click);
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.BackColor = System.Drawing.Color.Transparent;
            this.lblUsuario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuario.ForeColor = System.Drawing.Color.Blue;
            this.lblUsuario.Location = new System.Drawing.Point(61, 64);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(65, 17);
            this.lblUsuario.TabIndex = 10;
            this.lblUsuario.Text = "invitado";
            this.lblUsuario.Click += new System.EventHandler(this.lblUsuario_Click);
            // 
            // lblTiempoJugado
            // 
            this.lblTiempoJugado.AutoSize = true;
            this.lblTiempoJugado.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTiempoJugado.Location = new System.Drawing.Point(63, 47);
            this.lblTiempoJugado.Name = "lblTiempoJugado";
            this.lblTiempoJugado.Size = new System.Drawing.Size(72, 17);
            this.lblTiempoJugado.TabIndex = 9;
            this.lblTiempoJugado.Text = "00:00:00";
            this.lblTiempoJugado.Click += new System.EventHandler(this.lblTiempoJugado_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(-11, -31);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(148, 24);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // lblTiempoLimite
            // 
            this.lblTiempoLimite.AutoSize = true;
            this.lblTiempoLimite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblTiempoLimite.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTiempoLimite.ForeColor = System.Drawing.Color.Blue;
            this.lblTiempoLimite.Location = new System.Drawing.Point(52, 30);
            this.lblTiempoLimite.Name = "lblTiempoLimite";
            this.lblTiempoLimite.Size = new System.Drawing.Size(84, 17);
            this.lblTiempoLimite.TabIndex = 7;
            this.lblTiempoLimite.Text = "ILIMITADO";
            this.lblTiempoLimite.Click += new System.EventHandler(this.lblTiempoLimite_Click);
            // 
            // rbLimitado
            // 
            this.rbLimitado.AutoSize = true;
            this.rbLimitado.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbLimitado.Location = new System.Drawing.Point(96, 171);
            this.rbLimitado.Name = "rbLimitado";
            this.rbLimitado.Size = new System.Drawing.Size(64, 17);
            this.rbLimitado.TabIndex = 5;
            this.rbLimitado.Text = "Limitado";
            this.rbLimitado.UseVisualStyleBackColor = true;
            this.rbLimitado.CheckedChanged += new System.EventHandler(this.rbLimitado_CheckedChanged);
            this.rbLimitado.Click += new System.EventHandler(this.rbLimitado_Click);
            // 
            // rbLibre
            // 
            this.rbLibre.AutoSize = true;
            this.rbLibre.Checked = true;
            this.rbLibre.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbLibre.Location = new System.Drawing.Point(39, 171);
            this.rbLibre.Name = "rbLibre";
            this.rbLibre.Size = new System.Drawing.Size(48, 17);
            this.rbLibre.TabIndex = 4;
            this.rbLibre.TabStop = true;
            this.rbLibre.Text = "Libre";
            this.rbLibre.UseVisualStyleBackColor = true;
            this.rbLibre.CheckedChanged += new System.EventHandler(this.rbLibre_CheckedChanged);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(54, 106);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(79, 25);
            this.lblTotal.TabIndex = 2;
            this.lblTotal.Text = "Bs. 0,0";
            this.lblTotal.Click += new System.EventHandler(this.lblTotal_Click);
            // 
            // lblCronometro
            // 
            this.lblCronometro.AutoSize = true;
            this.lblCronometro.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCronometro.Location = new System.Drawing.Point(46, 83);
            this.lblCronometro.Name = "lblCronometro";
            this.lblCronometro.Size = new System.Drawing.Size(98, 25);
            this.lblCronometro.TabIndex = 1;
            this.lblCronometro.Text = "00:00:00";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.BackColor = System.Drawing.Color.White;
            this.lblNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(2, 2);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(32, 33);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "5";
            this.lblNombre.Click += new System.EventHandler(this.lblNombre_Click);
            this.lblNombre.DoubleClick += new System.EventHandler(this.lblNombre_DoubleClick);
            // 
            // timer
            // 
            this.timer.Interval = 1000;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // tsmIniciar
            // 
            this.tsmIniciar.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.horaToolStripMenuItem,
            this.minutosToolStripMenuItem2,
            this.minutosToolStripMenuItem1,
            this.minutosToolStripMenuItem});
            this.tsmIniciar.Name = "tsmIniciar";
            this.tsmIniciar.Size = new System.Drawing.Size(187, 22);
            this.tsmIniciar.Text = "Iniciar";
            // 
            // minutosToolStripMenuItem
            // 
            this.minutosToolStripMenuItem.Name = "minutosToolStripMenuItem";
            this.minutosToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.minutosToolStripMenuItem.Text = "15 minutos";
            this.minutosToolStripMenuItem.Click += new System.EventHandler(this.minutosToolStripMenuItem_Click);
            // 
            // minutosToolStripMenuItem1
            // 
            this.minutosToolStripMenuItem1.Name = "minutosToolStripMenuItem1";
            this.minutosToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.minutosToolStripMenuItem1.Text = "30 minutos";
            this.minutosToolStripMenuItem1.Click += new System.EventHandler(this.minutosToolStripMenuItem1_Click);
            // 
            // minutosToolStripMenuItem2
            // 
            this.minutosToolStripMenuItem2.Name = "minutosToolStripMenuItem2";
            this.minutosToolStripMenuItem2.Size = new System.Drawing.Size(180, 22);
            this.minutosToolStripMenuItem2.Text = "45 minutos";
            this.minutosToolStripMenuItem2.Click += new System.EventHandler(this.minutosToolStripMenuItem2_Click);
            // 
            // horaToolStripMenuItem
            // 
            this.horaToolStripMenuItem.Name = "horaToolStripMenuItem";
            this.horaToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.horaToolStripMenuItem.Text = "1 hora";
            this.horaToolStripMenuItem.Click += new System.EventHandler(this.horaToolStripMenuItem_Click);
            // 
            // tsmAumentar
            // 
            this.tsmAumentar.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.horaToolStripMenuItem1,
            this.minutosToolStripMenuItem3,
            this.minutosToolStripMenuItem4,
            this.minutosToolStripMenuItem5});
            this.tsmAumentar.Enabled = false;
            this.tsmAumentar.Name = "tsmAumentar";
            this.tsmAumentar.Size = new System.Drawing.Size(187, 22);
            this.tsmAumentar.Text = "Aumentar";
            // 
            // horaToolStripMenuItem1
            // 
            this.horaToolStripMenuItem1.Name = "horaToolStripMenuItem1";
            this.horaToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.horaToolStripMenuItem1.Text = "1 hora";
            this.horaToolStripMenuItem1.Click += new System.EventHandler(this.horaToolStripMenuItem1_Click);
            // 
            // minutosToolStripMenuItem3
            // 
            this.minutosToolStripMenuItem3.Name = "minutosToolStripMenuItem3";
            this.minutosToolStripMenuItem3.Size = new System.Drawing.Size(180, 22);
            this.minutosToolStripMenuItem3.Text = "45 minutos";
            this.minutosToolStripMenuItem3.Click += new System.EventHandler(this.minutosToolStripMenuItem3_Click);
            // 
            // minutosToolStripMenuItem4
            // 
            this.minutosToolStripMenuItem4.Name = "minutosToolStripMenuItem4";
            this.minutosToolStripMenuItem4.Size = new System.Drawing.Size(180, 22);
            this.minutosToolStripMenuItem4.Text = "30 minutos";
            this.minutosToolStripMenuItem4.Click += new System.EventHandler(this.minutosToolStripMenuItem4_Click);
            // 
            // minutosToolStripMenuItem5
            // 
            this.minutosToolStripMenuItem5.Name = "minutosToolStripMenuItem5";
            this.minutosToolStripMenuItem5.Size = new System.Drawing.Size(180, 22);
            this.minutosToolStripMenuItem5.Text = "15 minutos";
            this.minutosToolStripMenuItem5.Click += new System.EventHandler(this.minutosToolStripMenuItem5_Click);
            // 
            // ucPS4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlPrincipal);
            this.Name = "ucPS4";
            this.Size = new System.Drawing.Size(189, 198);
            this.Load += new System.EventHandler(this.ucPS4_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucPS4_MouseDown);
            this.pnlTarifas.ResumeLayout(false);
            this.pnlTarifas.PerformLayout();
            this.pnlPrincipal.ResumeLayout(false);
            this.pnlPrincipal.PerformLayout();
            this.cmsSesion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbMoney)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPlay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCarrito)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbNota)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTarifas;
        private System.Windows.Forms.RadioButton rb2M;
        private System.Windows.Forms.RadioButton rb3M;
        private System.Windows.Forms.RadioButton rb4M;
        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblTiempoJugado;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblTiempoLimite;
        private System.Windows.Forms.RadioButton rbLimitado;
        private System.Windows.Forms.RadioButton rbLibre;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblCronometro;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.ContextMenuStrip cmsSesion;
        private System.Windows.Forms.ToolStripMenuItem tsmiVenderProducto;
        private System.Windows.Forms.PictureBox pbNota;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ToolStripMenuItem mnuAgregarNota;
        private System.Windows.Forms.ToolTip toolTip2;
        private System.Windows.Forms.PictureBox pbCarrito;
        private System.Windows.Forms.PictureBox pbPlay;
        private System.Windows.Forms.PictureBox pbMoney;
        private System.Windows.Forms.ToolStripMenuItem tsmIniciar;
        private System.Windows.Forms.ToolStripMenuItem minutosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem minutosToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem minutosToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem horaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmAumentar;
        private System.Windows.Forms.ToolStripMenuItem horaToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem minutosToolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem minutosToolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem minutosToolStripMenuItem5;
    }
}
