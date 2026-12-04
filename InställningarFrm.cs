using Group19_Lab2_Winforms_Oosu.Models;
using Group19_Lab2_Winforms_Oosu.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Group19_Lab2_Winforms_Oosu
{
    public partial class InställningarFrm : Form
    {
        private SystemController _controller;
        private Student _inloggadStudent;

        public InställningarFrm(SystemController controller, Student inloggadStudent)
        {
            InitializeComponent();
            _controller = controller;
            _inloggadStudent = inloggadStudent;

            FyllUppgifter();
            UppdateraReservationsLista();
        }

        private void FyllUppgifter()
        {
            lblStudentId.Text = $"Student-ID: {_inloggadStudent.Id}";
            txtNamn.Text = _inloggadStudent.Namn;
            txtKontakt.Text = _inloggadStudent.KontaktInfo;
        }

        private void UppdateraReservationsLista()
        {
            listBoxReservationer.Items.Clear();
            foreach (Affär affär in _controller.HämtaMinaReservationer(_inloggadStudent))
            {
                listBoxReservationer.Items.Add(affär);
            }
        }

        // Spara ändrat namn / kontaktinfo
        private void btnSpara_Click(object sender, EventArgs e)
        {
            bool lyckades = _controller.UppdateraStudentUppgifter(_inloggadStudent, txtNamn.Text, txtKontakt.Text, out string svar);
            MessageBox.Show(svar);
        }

        // Avboka reservation
        private void btnAvboka_Click(object sender, EventArgs e)
        {
            Affär valdAffär = listBoxReservationer.SelectedItem as Affär;
            bool lyckades = _controller.AvbokaReservation(valdAffär, out string svar);
            MessageBox.Show(svar);

            if (lyckades)
            {
                UppdateraReservationsLista();
            }
        }

        // Tillbaka till huvudmenyn
        private void btnTillbaka_Click(object sender, EventArgs e)
        {
            MenuFrm meny = new MenuFrm(_controller, _inloggadStudent);
            meny.Show();
            this.Close();
        }
    }
}
