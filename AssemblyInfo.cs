#pragma warning disable IDE1006, IDE0044, IDE0017, CS0169
namespace Agenda360.Forms
{
    partial class FormConfiguracion
    {
        private System.ComponentModel.IContainer components = null;

        // Clínica
        private System.Windows.Forms.Label   lblNombreClinica;
        private System.Windows.Forms.TextBox txtNombreClinica;

        // Email / SMTP
        private System.Windows.Forms.GroupBox grpEmail;
        private System.Windows.Forms.Label   lblSmtpHost;
        private System.Windows.Forms.TextBox txtSmtpHost;
        private System.Windows.Forms.Label   lblSmtpPort;
        private System.Windows.Forms.NumericUpDown nudSmtpPort;
        private System.Windows.Forms.Label   lblSmtpUser;
        private System.Windows.Forms.TextBox txtSmtpUser;
        private System.Windows.Forms.Label   lblSmtpPassword;
        private System.Windows.Forms.TextBox txtSmtpPassword;
        private System.Windows.Forms.CheckBox chkSmtpSsl;
        private System.Windows.Forms.Label   lblEmailRemitente;
        private System.Windows.Forms.TextBox txtEmailRemitente;
        private System.Windows.Forms.Button  btnProbarEmail;

        // Twilio / WhatsApp
        private System.Windows.Forms.GroupBox grpWhatsApp;
        private System.Windows.Forms.Label   lblTwilioSid;
        private System.Windows.Forms.TextBox txtTwilioSid;
        private System.Windows.Forms.Label   lblTwilioToken;
        private System.Windows.Forms.TextBox txtTwilioToken;
        private System.Windows.Forms.Label   lblTwilioFrom;
        private System.Windows.Forms.TextBox txtTwilioFrom;

        // Botones
        private System.Windows.Forms.Panel  panelBotones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;

        // Top
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTituloForm;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            var cPrimario = System.Drawing.Color.FromArgb(76, 110, 155);
            var cSecund   = System.Drawing.Color.FromArgb(110, 155, 130);
            var cPeligro  = System.Drawing.Color.FromArgb(192, 90, 80);
            var cFondo    = System.Drawing.Color.FromArgb(245, 242, 238);
            var cPanel    = System.Drawing.Color.FromArgb(235, 230, 224);
            var cTexto    = System.Drawing.Color.FromArgb(60, 55, 50);
            var cBlanco   = System.Drawing.Color.White;

            var fNormal = new System.Drawing.Font("Segoe UI", 9f);
            var fLabel  = new System.Drawing.Font("Segoe UI", 9f,  System.Drawing.FontStyle.Bold);
            var fTitulo = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
            var fBoton  = new System.Drawing.Font("Segoe UI", 9.5f,System.Drawing.FontStyle.Bold);
            var fGrp    = new System.Drawing.Font("Segoe UI", 9f,  System.Drawing.FontStyle.Bold);

            this.Text            = "Configuración de Notificaciones";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.BackColor       = cFondo;
            this.Font            = fNormal;

            // ── Panel top ──
            panelTop           = new System.Windows.Forms.Panel();
            panelTop.Dock      = System.Windows.Forms.DockStyle.Top;
            panelTop.Height    = 52;
            panelTop.BackColor = cPrimario;

            lblTituloForm          = new System.Windows.Forms.Label();
            lblTituloForm.Text     = "⚙️  Configuración — Email y WhatsApp";
            lblTituloForm.Font     = fTitulo;
            lblTituloForm.ForeColor= cBlanco;
            lblTituloForm.AutoSize = true;
            lblTituloForm.Location = new System.Drawing.Point(14, 14);
            panelTop.Controls.Add(lblTituloForm);

            // ── Nombre clínica ──
            lblNombreClinica = Lbl("Clínica:", fLabel, cTexto, new System.Drawing.Point(20, 66));
            txtNombreClinica = Txt(new System.Drawing.Point(120, 63),
                                   new System.Drawing.Size(300, 26), fNormal);

            // ── GroupBox Email ──
            grpEmail           = new System.Windows.Forms.GroupBox();
            grpEmail.Text      = "Correo Electrónico (SMTP)";
            grpEmail.Font      = fGrp;
            grpEmail.Location  = new System.Drawing.Point(12, 102);
            grpEmail.Size      = new System.Drawing.Size(430, 240);
            grpEmail.BackColor = cFondo;

            int lx2 = 12, cx2 = 130, w2 = 272;
            int gy = 24;

            lblSmtpHost   = Lbl("Servidor SMTP:", fLabel, cTexto, new System.Drawing.Point(lx2, gy + 3));
            txtSmtpHost   = Txt(new System.Drawing.Point(cx2, gy), new System.Drawing.Size(w2, 24), fNormal);
            gy += 38;

            lblSmtpPort   = Lbl("Puerto:", fLabel, cTexto, new System.Drawing.Point(lx2, gy + 3));
            nudSmtpPort   = new System.Windows.Forms.NumericUpDown
            { Location = new System.Drawing.Point(cx2, gy), Size = new System.Drawing.Size(80, 24),
              Minimum = 1, Maximum = 65535, Value = 587, Font = fNormal };
            chkSmtpSsl    = new System.Windows.Forms.CheckBox
            { Text = "SSL/TLS", Location = new System.Drawing.Point(cx2 + 90, gy + 2),
              AutoSize = true, Font = fNormal, ForeColor = cTexto, Checked = true };
            gy += 38;

            lblSmtpUser   = Lbl("Usuario:", fLabel, cTexto, new System.Drawing.Point(lx2, gy + 3));
            txtSmtpUser   = Txt(new System.Drawing.Point(cx2, gy), new System.Drawing.Size(w2, 24), fNormal);
            gy += 38;

            lblSmtpPassword = Lbl("Contraseña:", fLabel, cTexto, new System.Drawing.Point(lx2, gy + 3));
            txtSmtpPassword = Txt(new System.Drawing.Point(cx2, gy), new System.Drawing.Size(w2, 24), fNormal);
            txtSmtpPassword.PasswordChar = '●';
            gy += 38;

            lblEmailRemitente = Lbl("Remitente:", fLabel, cTexto, new System.Drawing.Point(lx2, gy + 3));
            txtEmailRemitente = Txt(new System.Drawing.Point(cx2, gy), new System.Drawing.Size(w2 - 90, 24), fNormal);

            btnProbarEmail = BtnFlat("Probar", cSecund, cBlanco, fBoton,
                new System.Drawing.Point(cx2 + w2 - 80, gy - 1),
                new System.Drawing.Size(82, 26));
            btnProbarEmail.Click += btnProbarEmail_Click;

            grpEmail.Controls.Add(lblSmtpHost);   grpEmail.Controls.Add(txtSmtpHost);
            grpEmail.Controls.Add(lblSmtpPort);   grpEmail.Controls.Add(nudSmtpPort);
            grpEmail.Controls.Add(chkSmtpSsl);
            grpEmail.Controls.Add(lblSmtpUser);   grpEmail.Controls.Add(txtSmtpUser);
            grpEmail.Controls.Add(lblSmtpPassword);grpEmail.Controls.Add(txtSmtpPassword);
            grpEmail.Controls.Add(lblEmailRemitente);grpEmail.Controls.Add(txtEmailRemitente);
            grpEmail.Controls.Add(btnProbarEmail);

            // ── GroupBox WhatsApp ──
            grpWhatsApp          = new System.Windows.Forms.GroupBox();
            grpWhatsApp.Text     = "WhatsApp — Twilio REST API";
            grpWhatsApp.Font     = fGrp;
            grpWhatsApp.Location = new System.Drawing.Point(12, 352);
            grpWhatsApp.Size     = new System.Drawing.Size(430, 148);
            grpWhatsApp.BackColor= cFondo;

            int wy = 24;
            lblTwilioSid   = Lbl("Account SID:", fLabel, cTexto, new System.Drawing.Point(lx2, wy + 3));
            txtTwilioSid   = Txt(new System.Drawing.Point(cx2, wy), new System.Drawing.Size(w2, 24), fNormal);
            wy += 38;

            lblTwilioToken = Lbl("Auth Token:", fLabel, cTexto, new System.Drawing.Point(lx2, wy + 3));
            txtTwilioToken = Txt(new System.Drawing.Point(cx2, wy), new System.Drawing.Size(w2, 24), fNormal);
            txtTwilioToken.PasswordChar = '●';
            wy += 38;

            lblTwilioFrom  = Lbl("From:", fLabel, cTexto, new System.Drawing.Point(lx2, wy + 3));
            txtTwilioFrom  = Txt(new System.Drawing.Point(cx2, wy), new System.Drawing.Size(w2, 24), fNormal);

            grpWhatsApp.Controls.Add(lblTwilioSid);   grpWhatsApp.Controls.Add(txtTwilioSid);
            grpWhatsApp.Controls.Add(lblTwilioToken); grpWhatsApp.Controls.Add(txtTwilioToken);
            grpWhatsApp.Controls.Add(lblTwilioFrom);  grpWhatsApp.Controls.Add(txtTwilioFrom);

            // ── Panel botones ──
            panelBotones           = new System.Windows.Forms.Panel();
            panelBotones.Location  = new System.Drawing.Point(0, 510);
            panelBotones.Size      = new System.Drawing.Size(456, 54);
            panelBotones.BackColor = cPanel;

            btnGuardar  = BtnFlat("Guardar", cPrimario, cBlanco, fBoton,
                new System.Drawing.Point(160, 9), new System.Drawing.Size(130, 36));
            btnGuardar.Click  += btnGuardar_Click;

            btnCancelar = BtnFlat("Cancelar", cPeligro, cBlanco, fBoton,
                new System.Drawing.Point(302, 9), new System.Drawing.Size(110, 36));
            btnCancelar.Click += btnCancelar_Click;

            panelBotones.Controls.Add(btnGuardar);
            panelBotones.Controls.Add(btnCancelar);

            this.Controls.Add(panelTop);
            this.Controls.Add(lblNombreClinica);
            this.Controls.Add(txtNombreClinica);
            this.Controls.Add(grpEmail);
            this.Controls.Add(grpWhatsApp);
            this.Controls.Add(panelBotones);

            this.ClientSize = new System.Drawing.Size(454, 564);
        }

        private System.Windows.Forms.Label Lbl(string t, System.Drawing.Font f,
            System.Drawing.Color c, System.Drawing.Point p)
            => new System.Windows.Forms.Label
               { Text = t, Font = f, ForeColor = c, Location = p, AutoSize = true };

        private System.Windows.Forms.TextBox Txt(System.Drawing.Point p,
            System.Drawing.Size s, System.Drawing.Font f)
            => new System.Windows.Forms.TextBox
               { Location = p, Size = s, Font = f,
                 BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle };

        private System.Windows.Forms.Button BtnFlat(string t,
            System.Drawing.Color bg, System.Drawing.Color fg,
            System.Drawing.Font f, System.Drawing.Point p, System.Drawing.Size s)
        {
            var b = new System.Windows.Forms.Button
            { Text = t, Location = p, Size = s, BackColor = bg, ForeColor = fg, Font = f,
              FlatStyle = System.Windows.Forms.FlatStyle.Flat,
              Cursor    = System.Windows.Forms.Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }
    }
}
