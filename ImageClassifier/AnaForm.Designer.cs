namespace ImageClassifier
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblDurum = new Label();
            btnGorselSec = new Button();
            btnKlasor = new Button();
            btnKaydet = new Button();
            prbToplu = new ProgressBar();
            pbGoruntu = new PictureBox();
            grpSonuc = new GroupBox();
            lblTahmin = new Label();
            lblGuven = new Label();
            lvSkorlar = new ListView();
            colKategori = new ColumnHeader();
            colOlasilik = new ColumnHeader();
            colCubuk = new ColumnHeader();
            lblToplu = new Label();
            dgvToplu = new DataGridView();
            colDosya = new DataGridViewTextBoxColumn();
            colTahmin = new DataGridViewTextBoxColumn();
            colGuven = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)pbGoruntu).BeginInit();
            grpSonuc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvToplu).BeginInit();
            SuspendLayout();
            //
            // lblDurum
            //
            lblDurum.Dock = DockStyle.Top;
            lblDurum.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDurum.ForeColor = Color.White;
            lblDurum.Location = new Point(0, 0);
            lblDurum.Name = "lblDurum";
            lblDurum.Padding = new Padding(10, 0, 0, 0);
            lblDurum.Size = new Size(1000, 34);
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnGorselSec
            //
            btnGorselSec.Location = new Point(12, 44);
            btnGorselSec.Name = "btnGorselSec";
            btnGorselSec.Size = new Size(170, 36);
            btnGorselSec.TabIndex = 0;
            btnGorselSec.Text = "Görüntü Seç...";
            btnGorselSec.UseVisualStyleBackColor = true;
            btnGorselSec.Click += btnGorselSec_Click;
            //
            // btnKlasor
            //
            btnKlasor.Location = new Point(188, 44);
            btnKlasor.Name = "btnKlasor";
            btnKlasor.Size = new Size(220, 36);
            btnKlasor.TabIndex = 1;
            btnKlasor.Text = "Klasörü Toplu Tahmin Et...";
            btnKlasor.UseVisualStyleBackColor = true;
            btnKlasor.Click += btnKlasor_Click;
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(414, 44);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(200, 36);
            btnKaydet.TabIndex = 2;
            btnKaydet.Text = "Sonuçları CSV Kaydet...";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            //
            // prbToplu
            //
            prbToplu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            prbToplu.Location = new Point(626, 50);
            prbToplu.Name = "prbToplu";
            prbToplu.Size = new Size(362, 24);
            prbToplu.Visible = false;
            //
            // pbGoruntu
            //
            pbGoruntu.BackColor = Color.FromArgb(40, 40, 40);
            pbGoruntu.Location = new Point(12, 90);
            pbGoruntu.Name = "pbGoruntu";
            pbGoruntu.Size = new Size(520, 380);
            pbGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
            pbGoruntu.TabStop = false;
            //
            // grpSonuc
            //
            grpSonuc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpSonuc.Controls.Add(lblTahmin);
            grpSonuc.Controls.Add(lblGuven);
            grpSonuc.Controls.Add(lvSkorlar);
            grpSonuc.Location = new Point(544, 84);
            grpSonuc.Name = "grpSonuc";
            grpSonuc.Size = new Size(444, 386);
            grpSonuc.TabIndex = 3;
            grpSonuc.TabStop = false;
            grpSonuc.Text = "Tahmin";
            //
            // lblTahmin
            //
            lblTahmin.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTahmin.Location = new Point(12, 28);
            lblTahmin.Name = "lblTahmin";
            lblTahmin.Size = new Size(420, 50);
            lblTahmin.Text = "-";
            //
            // lblGuven
            //
            lblGuven.Font = new Font("Segoe UI", 11F);
            lblGuven.ForeColor = Color.DimGray;
            lblGuven.Location = new Point(14, 80);
            lblGuven.Name = "lblGuven";
            lblGuven.Size = new Size(418, 28);
            lblGuven.Text = "Bir görüntü seçin.";
            //
            // lvSkorlar
            //
            lvSkorlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvSkorlar.Columns.AddRange(new ColumnHeader[] { colKategori, colOlasilik, colCubuk });
            lvSkorlar.FullRowSelect = true;
            lvSkorlar.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvSkorlar.Location = new Point(12, 116);
            lvSkorlar.Name = "lvSkorlar";
            lvSkorlar.Size = new Size(420, 258);
            lvSkorlar.TabIndex = 0;
            lvSkorlar.View = View.Details;
            //
            // colKategori
            //
            colKategori.Text = "Kategori";
            colKategori.Width = 120;
            //
            // colOlasilik
            //
            colOlasilik.Text = "Olasılık";
            colOlasilik.TextAlign = HorizontalAlignment.Right;
            colOlasilik.Width = 80;
            //
            // colCubuk
            //
            colCubuk.Text = "";
            colCubuk.Width = 215;
            //
            // lblToplu
            //
            lblToplu.AutoSize = true;
            lblToplu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblToplu.Location = new Point(12, 480);
            lblToplu.Name = "lblToplu";
            lblToplu.Text = "Tahmin geçmişi (satıra tıklayınca görüntü açılır)";
            //
            // dgvToplu
            //
            dgvToplu.AllowUserToAddRows = false;
            dgvToplu.AllowUserToDeleteRows = false;
            dgvToplu.AllowUserToResizeRows = false;
            dgvToplu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvToplu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvToplu.BackgroundColor = SystemColors.Window;
            dgvToplu.Columns.AddRange(new DataGridViewColumn[] { colDosya, colTahmin, colGuven });
            dgvToplu.Location = new Point(12, 504);
            dgvToplu.MultiSelect = false;
            dgvToplu.Name = "dgvToplu";
            dgvToplu.ReadOnly = true;
            dgvToplu.RowHeadersVisible = false;
            dgvToplu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvToplu.Size = new Size(976, 184);
            dgvToplu.TabIndex = 4;
            dgvToplu.SelectionChanged += dgvToplu_SelectionChanged;
            //
            // colDosya
            //
            colDosya.FillWeight = 60F;
            colDosya.HeaderText = "Dosya";
            colDosya.Name = "colDosya";
            //
            // colTahmin
            //
            colTahmin.FillWeight = 25F;
            colTahmin.HeaderText = "Tahmin";
            colTahmin.Name = "colTahmin";
            //
            // colGuven
            //
            colGuven.FillWeight = 15F;
            colGuven.HeaderText = "Güven";
            colGuven.Name = "colGuven";
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 700);
            Controls.Add(dgvToplu);
            Controls.Add(lblToplu);
            Controls.Add(grpSonuc);
            Controls.Add(pbGoruntu);
            Controls.Add(prbToplu);
            Controls.Add(btnKaydet);
            Controls.Add(btnKlasor);
            Controls.Add(btnGorselSec);
            Controls.Add(lblDurum);
            MinimumSize = new Size(1018, 640);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Görüntü Sınıflandırma (ML.NET)";
            FormClosing += AnaForm_FormClosing;
            Load += AnaForm_Load;
            ((System.ComponentModel.ISupportInitialize)pbGoruntu).EndInit();
            grpSonuc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvToplu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblDurum = null!;
        private Button btnGorselSec = null!;
        private Button btnKlasor = null!;
        private Button btnKaydet = null!;
        private ProgressBar prbToplu = null!;
        private PictureBox pbGoruntu = null!;
        private GroupBox grpSonuc = null!;
        private Label lblTahmin = null!;
        private Label lblGuven = null!;
        private ListView lvSkorlar = null!;
        private ColumnHeader colKategori = null!;
        private ColumnHeader colOlasilik = null!;
        private ColumnHeader colCubuk = null!;
        private Label lblToplu = null!;
        private DataGridView dgvToplu = null!;
        private DataGridViewTextBoxColumn colDosya = null!;
        private DataGridViewTextBoxColumn colTahmin = null!;
        private DataGridViewTextBoxColumn colGuven = null!;
    }
}
