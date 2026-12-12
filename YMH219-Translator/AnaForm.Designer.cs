namespace YMH219_Translator
{
    partial class AnaForm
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
            lblKaynakDil = new Label();
            cmbKaynakDil = new ComboBox();
            lblHedefDil = new Label();
            cmbHedefDil = new ComboBox();
            lblKaynakMetin = new Label();
            txtKaynakMetin = new TextBox();
            lblKarakterSayisi = new Label();
            btnCevir = new Button();
            lblSonuc = new Label();
            txtSonuc = new TextBox();
            durumCubugu = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            prgIstek = new ToolStripProgressBar();
            durumCubugu.SuspendLayout();
            SuspendLayout();
            //
            // lblKaynakDil
            //
            lblKaynakDil.AutoSize = true;
            lblKaynakDil.Location = new Point(12, 9);
            lblKaynakDil.Name = "lblKaynakDil";
            lblKaynakDil.Size = new Size(66, 15);
            lblKaynakDil.TabIndex = 0;
            lblKaynakDil.Text = "Kaynak dil:";
            //
            // cmbKaynakDil
            //
            cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynakDil.FormattingEnabled = true;
            cmbKaynakDil.Location = new Point(12, 27);
            cmbKaynakDil.Name = "cmbKaynakDil";
            cmbKaynakDil.Size = new Size(200, 23);
            cmbKaynakDil.TabIndex = 1;
            //
            // lblHedefDil
            //
            lblHedefDil.AutoSize = true;
            lblHedefDil.Location = new Point(230, 9);
            lblHedefDil.Name = "lblHedefDil";
            lblHedefDil.Size = new Size(60, 15);
            lblHedefDil.TabIndex = 2;
            lblHedefDil.Text = "Hedef dil:";
            //
            // cmbHedefDil
            //
            cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedefDil.FormattingEnabled = true;
            cmbHedefDil.Location = new Point(230, 27);
            cmbHedefDil.Name = "cmbHedefDil";
            cmbHedefDil.Size = new Size(200, 23);
            cmbHedefDil.TabIndex = 3;
            //
            // lblKaynakMetin
            //
            lblKaynakMetin.AutoSize = true;
            lblKaynakMetin.Location = new Point(12, 62);
            lblKaynakMetin.Name = "lblKaynakMetin";
            lblKaynakMetin.Size = new Size(101, 15);
            lblKaynakMetin.TabIndex = 4;
            lblKaynakMetin.Text = "Çevrilecek metin:";
            //
            // txtKaynakMetin
            //
            txtKaynakMetin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKaynakMetin.Location = new Point(12, 80);
            txtKaynakMetin.Multiline = true;
            txtKaynakMetin.Name = "txtKaynakMetin";
            txtKaynakMetin.ScrollBars = ScrollBars.Vertical;
            txtKaynakMetin.Size = new Size(600, 110);
            txtKaynakMetin.TabIndex = 5;
            txtKaynakMetin.TextChanged += txtKaynakMetin_TextChanged;
            //
            // lblKarakterSayisi
            //
            lblKarakterSayisi.AutoSize = true;
            lblKarakterSayisi.ForeColor = SystemColors.GrayText;
            lblKarakterSayisi.Location = new Point(12, 205);
            lblKarakterSayisi.Name = "lblKarakterSayisi";
            lblKarakterSayisi.Size = new Size(94, 15);
            lblKarakterSayisi.TabIndex = 6;
            lblKarakterSayisi.Text = "0 / 500 karakter";
            //
            // btnCevir
            //
            btnCevir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCevir.Location = new Point(492, 198);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(120, 30);
            btnCevir.TabIndex = 7;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = true;
            btnCevir.Click += btnCevir_Click;
            //
            // lblSonuc
            //
            lblSonuc.AutoSize = true;
            lblSonuc.Location = new Point(12, 238);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(84, 15);
            lblSonuc.TabIndex = 8;
            lblSonuc.Text = "Çeviri sonucu:";
            //
            // txtSonuc
            //
            txtSonuc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtSonuc.BackColor = SystemColors.Window;
            txtSonuc.Location = new Point(12, 256);
            txtSonuc.Multiline = true;
            txtSonuc.Name = "txtSonuc";
            txtSonuc.ReadOnly = true;
            txtSonuc.ScrollBars = ScrollBars.Vertical;
            txtSonuc.Size = new Size(600, 110);
            txtSonuc.TabIndex = 9;
            //
            // durumCubugu
            //
            durumCubugu.Items.AddRange(new ToolStripItem[] { lblDurum, prgIstek });
            durumCubugu.Location = new Point(0, 378);
            durumCubugu.Name = "durumCubugu";
            durumCubugu.Size = new Size(624, 22);
            durumCubugu.TabIndex = 10;
            durumCubugu.Text = "durumCubugu";
            //
            // lblDurum
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(507, 17);
            lblDurum.Spring = true;
            lblDurum.Text = "Hazır.";
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            //
            // prgIstek
            //
            prgIstek.MarqueeAnimationSpeed = 30;
            prgIstek.Name = "prgIstek";
            prgIstek.Size = new Size(100, 16);
            prgIstek.Style = ProgressBarStyle.Marquee;
            prgIstek.Visible = false;
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(624, 400);
            Controls.Add(durumCubugu);
            Controls.Add(txtSonuc);
            Controls.Add(lblSonuc);
            Controls.Add(btnCevir);
            Controls.Add(lblKarakterSayisi);
            Controls.Add(txtKaynakMetin);
            Controls.Add(lblKaynakMetin);
            Controls.Add(cmbHedefDil);
            Controls.Add(lblHedefDil);
            Controls.Add(cmbKaynakDil);
            Controls.Add(lblKaynakDil);
            MinimumSize = new Size(640, 439);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Çok Dilli Sözlük ve Çeviri";
            Load += AnaForm_Load;
            durumCubugu.ResumeLayout(false);
            durumCubugu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKaynakDil;
        private ComboBox cmbKaynakDil;
        private Label lblHedefDil;
        private ComboBox cmbHedefDil;
        private Label lblKaynakMetin;
        private TextBox txtKaynakMetin;
        private Label lblKarakterSayisi;
        private Button btnCevir;
        private Label lblSonuc;
        private TextBox txtSonuc;
        private StatusStrip durumCubugu;
        private ToolStripStatusLabel lblDurum;
        private ToolStripProgressBar prgIstek;
    }
}
