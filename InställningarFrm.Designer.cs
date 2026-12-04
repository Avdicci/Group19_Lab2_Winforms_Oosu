namespace Group19_Lab2_Winforms_Oosu
{
    partial class InställningarFrm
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
            lblStudentId = new Label();
            lblNamn = new Label();
            txtNamn = new TextBox();
            lblKontakt = new Label();
            txtKontakt = new TextBox();
            listBoxReservationer = new ListBox();
            btnSpara = new Button();
            btnAvboka = new Button();
            btnTillbaka = new Button();
            groupBoxProfil = new GroupBox();
            groupBoxReservationer = new GroupBox();
            lblRubrik = new Label();
            groupBoxProfil.SuspendLayout();
            groupBoxReservationer.SuspendLayout();
            SuspendLayout();
            // 
            // lblStudentId
            // 
            lblStudentId.AutoSize = true;
            lblStudentId.Location = new Point(20, 35);
            lblStudentId.Name = "lblStudentId";
            lblStudentId.Size = new Size(75, 15);
            lblStudentId.TabIndex = 0;
            lblStudentId.Text = "Student-ID:";
            // 
            // lblNamn
            // 
            lblNamn.AutoSize = true;
            lblNamn.Location = new Point(20, 70);
            lblNamn.Name = "lblNamn";
            lblNamn.Size = new Size(40, 15);
            lblNamn.TabIndex = 1;
            lblNamn.Text = "Namn:";
            // 
            // txtNamn
            // 
            txtNamn.Location = new Point(118, 67);
            txtNamn.Name = "txtNamn";
            txtNamn.Size = new Size(220, 23);
            txtNamn.TabIndex = 2;
            // 
            // lblKontakt
            // 
            lblKontakt.AutoSize = true;
            lblKontakt.Location = new Point(20, 105);
            lblKontakt.Name = "lblKontakt";
            lblKontakt.Size = new Size(59, 15);
            lblKontakt.TabIndex = 3;
            lblKontakt.Text = "Kontakt:";
            // 
            // txtKontakt
            // 
            txtKontakt.Location = new Point(118, 102);
            txtKontakt.Name = "txtKontakt";
            txtKontakt.Size = new Size(220, 23);
            txtKontakt.TabIndex = 4;
            // 
            // listBoxReservationer
            // 
            listBoxReservationer.FormattingEnabled = true;
            listBoxReservationer.ItemHeight = 15;
            listBoxReservationer.Location = new Point(20, 55);
            listBoxReservationer.Name = "listBoxReservationer";
            listBoxReservationer.Size = new Size(365, 194);
            listBoxReservationer.TabIndex = 5;
            // 
            // btnSpara
            // 
            btnSpara.Location = new Point(20, 145);
            btnSpara.Name = "btnSpara";
            btnSpara.Size = new Size(100, 30);
            btnSpara.TabIndex = 6;
            btnSpara.Text = "Spara";
            btnSpara.UseVisualStyleBackColor = true;
            btnSpara.Click += btnSpara_Click;
            // 
            // btnAvboka
            // 
            btnAvboka.Location = new Point(20, 335);
            btnAvboka.Name = "btnAvboka";
            btnAvboka.Size = new Size(130, 30);
            btnAvboka.TabIndex = 7;
            btnAvboka.Text = "Avboka reservation";
            btnAvboka.UseVisualStyleBackColor = true;
            btnAvboka.Click += btnAvboka_Click;
            // 
            // btnTillbaka
            // 
            btnTillbaka.Location = new Point(670, 335);
            btnTillbaka.Name = "btnTillbaka";
            btnTillbaka.Size = new Size(100, 30);
            btnTillbaka.TabIndex = 8;
            btnTillbaka.Text = "Tillbaka";
            btnTillbaka.UseVisualStyleBackColor = true;
            btnTillbaka.Click += btnTillbaka_Click;
            // 
            // groupBoxProfil
            // 
            groupBoxProfil.Controls.Add(btnSpara);
            groupBoxProfil.Controls.Add(lblStudentId);
            groupBoxProfil.Controls.Add(lblNamn);
            groupBoxProfil.Controls.Add(txtNamn);
            groupBoxProfil.Controls.Add(lblKontakt);
            groupBoxProfil.Controls.Add(txtKontakt);
            groupBoxProfil.Location = new Point(12, 55);
            groupBoxProfil.Name = "groupBoxProfil";
            groupBoxProfil.Size = new Size(340, 210);
            groupBoxProfil.TabIndex = 9;
            groupBoxProfil.TabStop = false;
            groupBoxProfil.Text = "Mina uppgifter";
            // 
            // groupBoxReservationer
            // 
            groupBoxReservationer.Controls.Add(listBoxReservationer);
            groupBoxReservationer.Location = new Point(365, 55);
            groupBoxReservationer.Name = "groupBoxReservationer";
            groupBoxReservationer.Size = new Size(405, 265);
            groupBoxReservationer.TabIndex = 10;
            groupBoxReservationer.TabStop = false;
            groupBoxReservationer.Text = "Mina reservationer";
            // 
            // lblRubrik
            // 
            lblRubrik.AutoSize = true;
            lblRubrik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblRubrik.Location = new Point(12, 12);
            lblRubrik.Name = "lblRubrik";
            lblRubrik.Size = new Size(150, 25);
            lblRubrik.TabIndex = 11;
            lblRubrik.Text = "Inställningar";
            // 
            // InställningarFrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 385);
            Controls.Add(btnTillbaka);
            Controls.Add(btnAvboka);
            Controls.Add(btnSpara);
            Controls.Add(groupBoxReservationer);
            Controls.Add(groupBoxProfil);
            Controls.Add(lblRubrik);
            Name = "InställningarFrm";
            Text = "Inställningar";
            groupBoxProfil.ResumeLayout(false);
            groupBoxProfil.PerformLayout();
            groupBoxReservationer.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStudentId;
        private Label lblNamn;
        private TextBox txtNamn;
        private Label lblKontakt;
        private TextBox txtKontakt;
        private ListBox listBoxReservationer;
        private Button btnSpara;
        private Button btnAvboka;
        private Button btnTillbaka;
        private GroupBox groupBoxProfil;
        private GroupBox groupBoxReservationer;
        private Label lblRubrik;
    }
}