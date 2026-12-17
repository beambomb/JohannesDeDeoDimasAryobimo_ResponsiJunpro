namespace junpro_responsi1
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
            DevBallRun = new Label();
            subjudul = new Label();
            judul1_datadev = new Label();
            namaDev = new Label();
            pilihProyek = new Label();
            statusKontrak = new Label();
            dataKinerja = new Label();
            fiturSelesai = new Label();
            jumlahBug = new Label();
            dataPerform = new Label();
            label14 = new Label();
            tbNama = new TextBox();
            cbProyek = new ComboBox();
            cbStatus = new ComboBox();
            tbFitur = new TextBox();
            tbBug = new TextBox();
            dgvData = new DataGridView();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // DevBallRun
            // 
            DevBallRun.AutoSize = true;
            DevBallRun.Font = new Font("Segoe UI", 14F);
            DevBallRun.Location = new Point(304, 9);
            DevBallRun.Name = "DevBallRun";
            DevBallRun.Size = new Size(108, 25);
            DevBallRun.TabIndex = 0;
            DevBallRun.Text = "DevBallRun";
            // 
            // subjudul
            // 
            subjudul.AutoSize = true;
            subjudul.Location = new Point(254, 34);
            subjudul.Name = "subjudul";
            subjudul.Size = new Size(204, 15);
            subjudul.TabIndex = 1;
            subjudul.Text = "Developer Team Performance Tracker";
            // 
            // judul1_datadev
            // 
            judul1_datadev.AutoSize = true;
            judul1_datadev.Location = new Point(34, 64);
            judul1_datadev.Name = "judul1_datadev";
            judul1_datadev.Size = new Size(101, 15);
            judul1_datadev.TabIndex = 2;
            judul1_datadev.Text = "DATA DEVELOPER";
            // 
            // namaDev
            // 
            namaDev.AutoSize = true;
            namaDev.Location = new Point(34, 93);
            namaDev.Name = "namaDev";
            namaDev.Size = new Size(104, 15);
            namaDev.TabIndex = 3;
            namaDev.Text = "Nama Developer : ";
            // 
            // pilihProyek
            // 
            pilihProyek.AutoSize = true;
            pilihProyek.Location = new Point(34, 124);
            pilihProyek.Name = "pilihProyek";
            pilihProyek.Size = new Size(78, 15);
            pilihProyek.TabIndex = 4;
            pilihProyek.Text = "Pilih Proyek : ";
            // 
            // statusKontrak
            // 
            statusKontrak.AutoSize = true;
            statusKontrak.Location = new Point(34, 150);
            statusKontrak.Name = "statusKontrak";
            statusKontrak.Size = new Size(92, 15);
            statusKontrak.TabIndex = 5;
            statusKontrak.Text = "Status Kontrak : ";
            // 
            // dataKinerja
            // 
            dataKinerja.AutoSize = true;
            dataKinerja.Location = new Point(34, 198);
            dataKinerja.Name = "dataKinerja";
            dataKinerja.Size = new Size(83, 15);
            dataKinerja.TabIndex = 6;
            dataKinerja.Text = "DATA KINERJA";
            // 
            // fiturSelesai
            // 
            fiturSelesai.AutoSize = true;
            fiturSelesai.Location = new Point(34, 219);
            fiturSelesai.Name = "fiturSelesai";
            fiturSelesai.Size = new Size(78, 15);
            fiturSelesai.TabIndex = 7;
            fiturSelesai.Text = "Fitur Selesai : ";
            // 
            // jumlahBug
            // 
            jumlahBug.AutoSize = true;
            jumlahBug.Location = new Point(34, 243);
            jumlahBug.Name = "jumlahBug";
            jumlahBug.Size = new Size(75, 15);
            jumlahBug.TabIndex = 8;
            jumlahBug.Text = "Jumlah Bug :";
            // 
            // dataPerform
            // 
            dataPerform.AutoSize = true;
            dataPerform.Location = new Point(34, 322);
            dataPerform.Name = "dataPerform";
            dataPerform.Size = new Size(124, 15);
            dataPerform.TabIndex = 9;
            dataPerform.Text = "DATA PERFORMA TIM";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(110, 173);
            label14.Name = "label14";
            label14.Size = new Size(0, 15);
            label14.TabIndex = 13;
            // 
            // tbNama
            // 
            tbNama.Location = new Point(135, 90);
            tbNama.Name = "tbNama";
            tbNama.Size = new Size(154, 23);
            tbNama.TabIndex = 14;
            tbNama.Click += form1_load;
            // 
            // cbProyek
            // 
            cbProyek.FormattingEnabled = true;
            cbProyek.Location = new Point(110, 119);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(121, 23);
            cbProyek.TabIndex = 15;
            cbProyek.Click += form1_load;
            // 
            // cbStatus
            // 
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(123, 148);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(121, 23);
            cbStatus.TabIndex = 16;
            cbStatus.Click += form1_load;
            // 
            // tbFitur
            // 
            tbFitur.Location = new Point(110, 216);
            tbFitur.Name = "tbFitur";
            tbFitur.Size = new Size(54, 23);
            tbFitur.TabIndex = 17;
            tbFitur.Click += form1_load;
            // 
            // tbBug
            // 
            tbBug.Location = new Point(110, 245);
            tbBug.Name = "tbBug";
            tbBug.Size = new Size(54, 23);
            tbBug.TabIndex = 18;
            tbBug.Click += form1_load;
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(34, 348);
            dgvData.Name = "dgvData";
            dgvData.Size = new Size(607, 90);
            dgvData.TabIndex = 19;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(34, 274);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(87, 33);
            btnInsert.TabIndex = 20;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(175, 274);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(87, 33);
            btnUpdate.TabIndex = 21;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(304, 274);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(87, 33);
            btnDelete.TabIndex = 22;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(681, 450);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(dgvData);
            Controls.Add(tbBug);
            Controls.Add(tbFitur);
            Controls.Add(cbStatus);
            Controls.Add(cbProyek);
            Controls.Add(tbNama);
            Controls.Add(label14);
            Controls.Add(dataPerform);
            Controls.Add(jumlahBug);
            Controls.Add(fiturSelesai);
            Controls.Add(dataKinerja);
            Controls.Add(statusKontrak);
            Controls.Add(pilihProyek);
            Controls.Add(namaDev);
            Controls.Add(judul1_datadev);
            Controls.Add(subjudul);
            Controls.Add(DevBallRun);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label DevBallRun;
        private Label subjudul;
        private Label judul1_datadev;
        private Label namaDev;
        private Label pilihProyek;
        private Label statusKontrak;
        private Label dataKinerja;
        private Label fiturSelesai;
        private Label jumlahBug;
        private Label dataPerform;
        private Label label14;
        private TextBox tbNama;
        private ComboBox cbProyek;
        private ComboBox cbStatus;
        private TextBox tbFitur;
        private TextBox tbBug;
        private DataGridView dgvData;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
    }
}
