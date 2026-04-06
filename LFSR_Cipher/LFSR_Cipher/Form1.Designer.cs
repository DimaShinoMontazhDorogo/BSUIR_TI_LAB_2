namespace LFSR_Cipher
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

        private void InitializeComponent()
        {
            txtInitialState = new TextBox();
            btnSelectFile = new Button();
            btnEncrypt = new Button();
            btnDecrypt = new Button();
            txtKeyStream = new TextBox();
            txtOriginalBinary = new TextBox();
            txtEncryptedBinary = new TextBox();
            lblStatus = new Label();
            lblFileName = new Label();
            lblFileSize = new Label();
            openFileDialog = new OpenFileDialog();
            saveFileDialog = new SaveFileDialog();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblInitialState = new Label();
            lblKeyStream = new Label();
            lblOriginal = new Label();
            lblEncrypted = new Label();
            headerPanel = new Panel();
            headerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // txtInitialState
            // 
            txtInitialState.BackColor = Color.White;
            txtInitialState.BorderStyle = BorderStyle.FixedSingle;
            txtInitialState.Font = new Font("Consolas", 16F, FontStyle.Bold);
            txtInitialState.Location = new Point(20, 155);
            txtInitialState.MaxLength = 24;
            txtInitialState.Name = "txtInitialState";
            txtInitialState.Size = new Size(450, 39);
            txtInitialState.TabIndex = 2;
            txtInitialState.TextAlign = HorizontalAlignment.Center;
            txtInitialState.TextChanged += txtInitialState_TextChanged;
            txtInitialState.KeyPress += txtInitialState_KeyPress;
            // 
            // btnSelectFile
            // 
            btnSelectFile.BackColor = Color.FromArgb(52, 152, 219);
            btnSelectFile.Cursor = Cursors.Hand;
            btnSelectFile.FlatAppearance.BorderSize = 0;
            btnSelectFile.FlatStyle = FlatStyle.Flat;
            btnSelectFile.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSelectFile.ForeColor = Color.White;
            btnSelectFile.Location = new Point(20, 215);
            btnSelectFile.Name = "btnSelectFile";
            btnSelectFile.Size = new Size(140, 45);
            btnSelectFile.TabIndex = 3;
            btnSelectFile.Text = "📂 Выбрать файл";
            btnSelectFile.UseVisualStyleBackColor = false;
            btnSelectFile.Click += btnSelectFile_Click;
            // 
            // btnEncrypt
            // 
            btnEncrypt.BackColor = Color.FromArgb(46, 204, 113);
            btnEncrypt.Cursor = Cursors.Hand;
            btnEncrypt.FlatAppearance.BorderSize = 0;
            btnEncrypt.FlatStyle = FlatStyle.Flat;
            btnEncrypt.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnEncrypt.ForeColor = Color.White;
            btnEncrypt.Location = new Point(170, 215);
            btnEncrypt.Name = "btnEncrypt";
            btnEncrypt.Size = new Size(140, 45);
            btnEncrypt.TabIndex = 4;
            btnEncrypt.Text = "🔒 Зашифровать";
            btnEncrypt.UseVisualStyleBackColor = false;
            btnEncrypt.Click += btnEncrypt_Click;
            // 
            // btnDecrypt
            // 
            btnDecrypt.BackColor = Color.FromArgb(241, 196, 15);
            btnDecrypt.Cursor = Cursors.Hand;
            btnDecrypt.FlatAppearance.BorderSize = 0;
            btnDecrypt.FlatStyle = FlatStyle.Flat;
            btnDecrypt.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDecrypt.ForeColor = Color.White;
            btnDecrypt.Location = new Point(320, 215);
            btnDecrypt.Name = "btnDecrypt";
            btnDecrypt.Size = new Size(140, 45);
            btnDecrypt.TabIndex = 5;
            btnDecrypt.Text = "🔓 Расшифровать";
            btnDecrypt.UseVisualStyleBackColor = false;
            btnDecrypt.Click += btnDecrypt_Click;
            // 
            // txtKeyStream
            // 
            txtKeyStream.BackColor = Color.White;
            txtKeyStream.BorderStyle = BorderStyle.FixedSingle;
            txtKeyStream.Font = new Font("Consolas", 10F);
            txtKeyStream.Location = new Point(20, 385);
            txtKeyStream.Multiline = true;
            txtKeyStream.Name = "txtKeyStream";
            txtKeyStream.ReadOnly = true;
            txtKeyStream.ScrollBars = ScrollBars.Vertical;
            txtKeyStream.Size = new Size(900, 110);
            txtKeyStream.TabIndex = 9;
            // 
            // txtOriginalBinary
            // 
            txtOriginalBinary.BackColor = Color.White;
            txtOriginalBinary.BorderStyle = BorderStyle.FixedSingle;
            txtOriginalBinary.Font = new Font("Consolas", 10F);
            txtOriginalBinary.Location = new Point(20, 550);
            txtOriginalBinary.Multiline = true;
            txtOriginalBinary.Name = "txtOriginalBinary";
            txtOriginalBinary.ReadOnly = true;
            txtOriginalBinary.ScrollBars = ScrollBars.Vertical;
            txtOriginalBinary.Size = new Size(900, 110);
            txtOriginalBinary.TabIndex = 11;
            // 
            // txtEncryptedBinary
            // 
            txtEncryptedBinary.BackColor = Color.White;
            txtEncryptedBinary.BorderStyle = BorderStyle.FixedSingle;
            txtEncryptedBinary.Font = new Font("Consolas", 10F);
            txtEncryptedBinary.Location = new Point(20, 715);
            txtEncryptedBinary.Multiline = true;
            txtEncryptedBinary.Name = "txtEncryptedBinary";
            txtEncryptedBinary.ReadOnly = true;
            txtEncryptedBinary.ScrollBars = ScrollBars.Vertical;
            txtEncryptedBinary.Size = new Size(900, 110);
            txtEncryptedBinary.TabIndex = 13;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(46, 204, 113);
            lblStatus.Location = new Point(20, 845);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(162, 23);
            lblStatus.TabIndex = 14;
            lblStatus.Text = "✅ Готов к работе";
            // 
            // lblFileName
            // 
            lblFileName.AutoSize = true;
            lblFileName.Font = new Font("Segoe UI", 10F);
            lblFileName.ForeColor = Color.FromArgb(80, 80, 80);
            lblFileName.Location = new Point(20, 275);
            lblFileName.Name = "lblFileName";
            lblFileName.Size = new Size(0, 23);
            lblFileName.TabIndex = 6;
            // 
            // lblFileSize
            // 
            lblFileSize.AutoSize = true;
            lblFileSize.Font = new Font("Segoe UI", 10F);
            lblFileSize.ForeColor = Color.FromArgb(80, 80, 80);
            lblFileSize.Location = new Point(20, 305);
            lblFileSize.Name = "lblFileSize";
            lblFileSize.Size = new Size(0, 23);
            lblFileSize.TabIndex = 7;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(540, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🔐 LFSR Потоковый Шифратор";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(200, 255, 255, 255);
            lblSubtitle.Location = new Point(20, 60);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(322, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Многочлен: P(x) = x²⁴ + x⁴ + x³ + x + 1  ";
            // 
            // lblInitialState
            // 
            lblInitialState.AutoSize = true;
            lblInitialState.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblInitialState.ForeColor = Color.FromArgb(52, 73, 94);
            lblInitialState.Location = new Point(20, 120);
            lblInitialState.Name = "lblInitialState";
            lblInitialState.Size = new Size(423, 25);
            lblInitialState.TabIndex = 1;
            lblInitialState.Text = "📝 Начальное состояние регистра (24 бита):";
            // 
            // lblKeyStream
            // 
            lblKeyStream.AutoSize = true;
            lblKeyStream.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblKeyStream.ForeColor = Color.FromArgb(52, 73, 94);
            lblKeyStream.Location = new Point(20, 350);
            lblKeyStream.Name = "lblKeyStream";
            lblKeyStream.Size = new Size(203, 25);
            lblKeyStream.TabIndex = 8;
            lblKeyStream.Text = "🔑 Ключевой поток:";
            // 
            // lblOriginal
            // 
            lblOriginal.AutoSize = true;
            lblOriginal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblOriginal.ForeColor = Color.FromArgb(52, 73, 94);
            lblOriginal.Location = new Point(20, 515);
            lblOriginal.Name = "lblOriginal";
            lblOriginal.Size = new Size(195, 25);
            lblOriginal.TabIndex = 10;
            lblOriginal.Text = "📄 Исходный файл:";
            // 
            // lblEncrypted
            // 
            lblEncrypted.AutoSize = true;
            lblEncrypted.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblEncrypted.ForeColor = Color.FromArgb(52, 73, 94);
            lblEncrypted.Location = new Point(20, 680);
            lblEncrypted.Name = "lblEncrypted";
            lblEncrypted.Size = new Size(257, 25);
            lblEncrypted.TabIndex = 12;
            lblEncrypted.Text = "🔒 Зашифрованный файл:";
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(52, 73, 94);
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblSubtitle);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(950, 100);
            headerPanel.TabIndex = 0;
            // 
            // Form1
            // 
            BackColor = Color.FromArgb(245, 245, 250);
            ClientSize = new Size(950, 903);
            Controls.Add(headerPanel);
            Controls.Add(lblInitialState);
            Controls.Add(txtInitialState);
            Controls.Add(btnSelectFile);
            Controls.Add(btnEncrypt);
            Controls.Add(btnDecrypt);
            Controls.Add(lblFileName);
            Controls.Add(lblFileSize);
            Controls.Add(lblKeyStream);
            Controls.Add(txtKeyStream);
            Controls.Add(lblOriginal);
            Controls.Add(txtOriginalBinary);
            Controls.Add(lblEncrypted);
            Controls.Add(txtEncryptedBinary);
            Controls.Add(lblStatus);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LFSR Потоковое Шифрование";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox txtInitialState;
        private Button btnSelectFile;
        private Button btnEncrypt;
        private Button btnDecrypt;
        private TextBox txtKeyStream;
        private TextBox txtOriginalBinary;
        private TextBox txtEncryptedBinary;
        private Label lblStatus;
        private Label lblFileName;
        private Label lblFileSize;
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblInitialState;
        private Label lblKeyStream;
        private Label lblOriginal;
        private Label lblEncrypted;
        private Panel headerPanel;
    }
}