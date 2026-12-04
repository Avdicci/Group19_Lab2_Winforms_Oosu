namespace Group19_Lab2_Winforms_Oosu
{
    partial class AdminFrm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBoxKurser = new ListBox();
            txtKursNamn = new TextBox();
            txtKursId = new TextBox();
            btnLäggTillKurs = new Button();
            btnTaBortKurs = new Button();
            btnUppdateraKurs = new Button();
            listBoxAnnonser = new ListBox();
            btnTaBortAnnons = new Button();
            btnLoggaUt = new Button();
            SuspendLayout();
            // 
            // listBoxKurser
            // 
            listBoxKurser.FormattingEnabled = true;
            listBoxKurser.ItemHeight = 15;
            listBoxKurser.Location = new Point(12, 31);
            listBoxKurser.Name = "listBoxKurser";
            listBoxKurser.Size = new Size(389, 199);
            listBoxKurser.TabIndex = 0;
            // 
            // txtKursNamn
            // 
            txtKursNamn.Location = new Point(128, 239);
            txtKursNamn.Name = "txtKursNamn";
            txtKursNamn.PlaceholderText = "Kurs Namn";
            txtKursNamn.Size = new Size(273, 23);
            txtKursNamn.TabIndex = 1;
            // 
            // txtKursId
            // 
            txtKursId.Location = new Point(12, 239);
            txtKursId.Name = "txtKursId";
            txtKursId.PlaceholderText = "Kurs ID";
            txtKursId.Size = new Size(110, 23);
            txtKursId.TabIndex = 2;
            // 
            // btnLäggTillKurs
            // 
            btnLäggTillKurs.Location = new Point(244, 323);
            btnLäggTillKurs.Name = "btnLäggTillKurs";
            btnLäggTillKurs.Size = new Size(110, 52);
            btnLäggTillKurs.TabIndex = 3;
            btnLäggTillKurs.Text = "Lägg Till";
            btnLäggTillKurs.UseVisualStyleBackColor = true;
            btnLäggTillKurs.Click += btnLäggTillKurs_Click;
            // 
            // btnTaBortKurs
            // 
            btnTaBortKurs.Location = new Point(12, 325);
            btnTaBortKurs.Name = "btnTaBortKurs";
            btnTaBortKurs.Size = new Size(110, 49);
            btnTaBortKurs.TabIndex = 4;
            btnTaBortKurs.Text = "Ta Bort";
            btnTaBortKurs.UseVisualStyleBackColor = true;
            btnTaBortKurs.Click += btnTaBortKurs_Click;
            // 
            // btnUppdateraKurs
            // 
            btnUppdateraKurs.Location = new Point(128, 323);
            btnUppdateraKurs.Name = "btnUppdateraKurs";
            btnUppdateraKurs.Size = new Size(110, 52);
            btnUppdateraKurs.TabIndex = 5;
            btnUppdateraKurs.Text = "Uppdatera";
            btnUppdateraKurs.UseVisualStyleBackColor = true;
            btnUppdateraKurs.Click += btnUppdateraKurs_Click;
            // 
            // listBoxAnnonser
            // 
            listBoxAnnonser.FormattingEnabled = true;
            listBoxAnnonser.ItemHeight = 15;
            listBoxAnnonser.Location = new Point(407, 31);
            listBoxAnnonser.Name = "listBoxAnnonser";
            listBoxAnnonser.Size = new Size(381, 199);
            listBoxAnnonser.TabIndex = 6;
            // 
            // btnTaBortAnnons
            // 
            btnTaBortAnnons.Location = new Point(407, 239);
            btnTaBortAnnons.Name = "btnTaBortAnnons";
            btnTaBortAnnons.Size = new Size(381, 135);
            btnTaBortAnnons.TabIndex = 7;
            btnTaBortAnnons.Text = "Ta Bort Annons";
            btnTaBortAnnons.UseVisualStyleBackColor = true;
            btnTaBortAnnons.Click += btnTaBortAnnons_Click;
            // 
            // btnLoggaUt
            // 
            btnLoggaUt.Location = new Point(12, 380);
            btnLoggaUt.Name = "btnLoggaUt";
            btnLoggaUt.Size = new Size(776, 58);
            btnLoggaUt.TabIndex = 8;
            btnLoggaUt.Text = "Logga Ut";
            btnLoggaUt.UseVisualStyleBackColor = true;
            btnLoggaUt.Click += btnLoggaUt_Click;
            // 
            // AdminFrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLoggaUt);
            Controls.Add(btnTaBortAnnons);
            Controls.Add(listBoxAnnonser);
            Controls.Add(btnUppdateraKurs);
            Controls.Add(btnTaBortKurs);
            Controls.Add(btnLäggTillKurs);
            Controls.Add(txtKursId);
            Controls.Add(txtKursNamn);
            Controls.Add(listBoxKurser);
            Name = "AdminFrm";
            Text = "AdminFrm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxKurser;
        private TextBox txtKursNamn;
        private TextBox txtKursId;
        private Button btnLäggTillKurs;
        private Button btnTaBortKurs;
        private Button btnUppdateraKurs;
        private ListBox listBoxAnnonser;
        private Button btnTaBortAnnons;
        private Button btnLoggaUt;
    }
}