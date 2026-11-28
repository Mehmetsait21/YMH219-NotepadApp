namespace NotepadApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            dosyaMenu = new ToolStripMenuItem();
            yeniMenu = new ToolStripMenuItem();
            kaydetMenu = new ToolStripMenuItem();
            disaAktarMenu = new ToolStripMenuItem();
            ayiriciMenu = new ToolStripSeparator();
            cikisMenu = new ToolStripMenuItem();
            lblArama = new Label();
            txtArama = new TextBox();
            lstNotlar = new ListBox();
            lblBaslik = new Label();
            txtBaslik = new TextBox();
            lblIcerik = new Label();
            rtbIcerik = new RichTextBox();
            lblTarih = new Label();
            btnYeni = new Button();
            btnKaydet = new Button();
            btnSil = new Button();
            btnDisaAktar = new Button();
            statusStrip1 = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { dosyaMenu });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(900, 24);
            menuStrip1.TabIndex = 0;
            // 
            // dosyaMenu
            // 
            dosyaMenu.DropDownItems.AddRange(new ToolStripItem[] { yeniMenu, kaydetMenu, disaAktarMenu, ayiriciMenu, cikisMenu });
            dosyaMenu.Name = "dosyaMenu";
            dosyaMenu.Text = "Dosya";
            // 
            // yeniMenu
            // 
            yeniMenu.Name = "yeniMenu";
            yeniMenu.ShortcutKeys = Keys.Control | Keys.N;
            yeniMenu.Text = "Yeni Not";
            // 
            // kaydetMenu
            // 
            kaydetMenu.Name = "kaydetMenu";
            kaydetMenu.ShortcutKeys = Keys.Control | Keys.S;
            kaydetMenu.Text = "Kaydet";
            // 
            // disaAktarMenu
            // 
            disaAktarMenu.Name = "disaAktarMenu";
            disaAktarMenu.ShortcutKeys = Keys.Control | Keys.E;
            disaAktarMenu.Text = "TXT Olarak Dışa Aktar";
            // 
            // ayiriciMenu
            // 
            ayiriciMenu.Name = "ayiriciMenu";
            // 
            // cikisMenu
            // 
            cikisMenu.Name = "cikisMenu";
            cikisMenu.Text = "Çıkış";
            // 
            // lblArama
            // 
            lblArama.AutoSize = true;
            lblArama.Location = new Point(12, 40);
            lblArama.Name = "lblArama";
            lblArama.Text = "Ara:";
            // 
            // txtArama
            // 
            txtArama.Location = new Point(50, 37);
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(222, 23);
            txtArama.TabIndex = 1;
            // 
            // lstNotlar
            // 
            lstNotlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lstNotlar.IntegralHeight = false;
            lstNotlar.ItemHeight = 15;
            lstNotlar.Location = new Point(12, 70);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(260, 480);
            lstNotlar.TabIndex = 2;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(290, 40);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Başlık:";
            // 
            // txtBaslik
            // 
            txtBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBaslik.Location = new Point(290, 60);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(598, 23);
            txtBaslik.TabIndex = 3;
            // 
            // lblIcerik
            // 
            lblIcerik.AutoSize = true;
            lblIcerik.Location = new Point(290, 92);
            lblIcerik.Name = "lblIcerik";
            lblIcerik.Text = "İçerik:";
            // 
            // rtbIcerik
            // 
            rtbIcerik.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbIcerik.Location = new Point(290, 112);
            rtbIcerik.Name = "rtbIcerik";
            rtbIcerik.Size = new Size(598, 380);
            rtbIcerik.TabIndex = 4;
            rtbIcerik.Text = "";
            // 
            // lblTarih
            // 
            lblTarih.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTarih.AutoSize = true;
            lblTarih.ForeColor = SystemColors.GrayText;
            lblTarih.Location = new Point(290, 498);
            lblTarih.Name = "lblTarih";
            lblTarih.Text = "Yeni not";
            // 
            // btnYeni
            // 
            btnYeni.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnYeni.Location = new Point(290, 520);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(110, 30);
            btnYeni.TabIndex = 5;
            btnYeni.Text = "Yeni Not";
            btnYeni.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnKaydet.Location = new Point(410, 520);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(110, 30);
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            // 
            // btnSil
            // 
            btnSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSil.Location = new Point(530, 520);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(110, 30);
            btnSil.TabIndex = 7;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            // 
            // btnDisaAktar
            // 
            btnDisaAktar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDisaAktar.Location = new Point(650, 520);
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new Size(170, 30);
            btnDisaAktar.TabIndex = 8;
            btnDisaAktar.Text = "TXT Olarak Dışa Aktar";
            btnDisaAktar.UseVisualStyleBackColor = true;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
            statusStrip1.Location = new Point(0, 578);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(900, 22);
            statusStrip1.TabIndex = 9;
            // 
            // lblDurum
            // 
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "Hazır";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(lblArama);
            Controls.Add(txtArama);
            Controls.Add(lstNotlar);
            Controls.Add(lblBaslik);
            Controls.Add(txtBaslik);
            Controls.Add(lblIcerik);
            Controls.Add(rtbIcerik);
            Controls.Add(lblTarih);
            Controls.Add(btnYeni);
            Controls.Add(btnKaydet);
            Controls.Add(btnSil);
            Controls.Add(btnDisaAktar);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(700, 450);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Not Defteri";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem dosyaMenu;
        private ToolStripMenuItem yeniMenu;
        private ToolStripMenuItem kaydetMenu;
        private ToolStripMenuItem disaAktarMenu;
        private ToolStripSeparator ayiriciMenu;
        private ToolStripMenuItem cikisMenu;
        private Label lblArama;
        private TextBox txtArama;
        private ListBox lstNotlar;
        private Label lblBaslik;
        private TextBox txtBaslik;
        private Label lblIcerik;
        private RichTextBox rtbIcerik;
        private Label lblTarih;
        private Button btnYeni;
        private Button btnKaydet;
        private Button btnSil;
        private Button btnDisaAktar;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblDurum;
    }
}