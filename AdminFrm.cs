using System;
using System.Windows.Forms;
using Group19_Lab2_Winforms_Oosu.Models;
using Group19_Lab2_Winforms_Oosu.Services;

namespace Group19_Lab2_Winforms_Oosu
{
    public partial class AdminFrm : Form
    {
        private SystemController _controller;

        public AdminFrm(SystemController controller)
        {
            InitializeComponent();
            _controller = controller;
            UppdateraListor();
        }

        private void UppdateraListor()
        {
            listBoxKurser.Items.Clear();
            foreach (Kurs k in _controller.HämtaKurser())
            {
                listBoxKurser.Items.Add(k);
            }

            listBoxAnnonser.Items.Clear();
            foreach (Annons a in _controller.HämtaAllaAnnonser())
            {
                listBoxAnnonser.Items.Add(a);
            }
        }

        // Fyller i textfälten när man klickar på en kurs
        private void listBoxKurser_SelectedIndexChanged(object sender, EventArgs e)
        {
            Kurs vald = listBoxKurser.SelectedItem as Kurs;
            if (vald != null)
            {
                txtKursId.Text = vald.KursId;
                txtKursNamn.Text = vald.KursNamn;
            }
        }

        private void btnLäggTillKurs_Click(object sender, EventArgs e)
        {
            bool ok = _controller.LäggTillKurs(txtKursId.Text, txtKursNamn.Text, out string svar);
            MessageBox.Show(svar);
            if (ok)
            {
                txtKursId.Clear();
                txtKursNamn.Clear();
                UppdateraListor();
            }
        }

        private void btnUppdateraKurs_Click(object sender, EventArgs e)
        {
            Kurs vald = listBoxKurser.SelectedItem as Kurs;
            bool ok = _controller.UppdateraKurs(vald, txtKursNamn.Text, out string svar);
            MessageBox.Show(svar);
            if (ok) UppdateraListor();
        }

        private void btnTaBortKurs_Click(object sender, EventArgs e)
        {
            Kurs vald = listBoxKurser.SelectedItem as Kurs;
            bool ok = _controller.TaBortKurs(vald, out string svar);
            MessageBox.Show(svar);
            if (ok)
            {
                txtKursId.Clear();
                txtKursNamn.Clear();
                UppdateraListor();
            }
        }

        private void btnTaBortAnnons_Click(object sender, EventArgs e)
        {
            Annons vald = listBoxAnnonser.SelectedItem as Annons;
            if (vald == null)
            {
                MessageBox.Show("Markera en annons i listan att ta bort.");
                return;
            }

            _controller.TaBortAnnons(vald);
            MessageBox.Show("Annonsen har tagits bort (modererad).");
            UppdateraListor();
        }

        private void btnLoggaUt_Click(object sender, EventArgs e)
        {
            Meny startMeny = new Meny(_controller);
            startMeny.Show();
            this.Close();
        }
    }
}