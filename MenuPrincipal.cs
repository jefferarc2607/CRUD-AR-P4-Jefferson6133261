using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ARJeffersonCRUD6133261
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnParticipantes_Click(object sender, EventArgs e)
        {
            FormParticipantes frm = new FormParticipantes();
            frm.Show();
            this.Hide();
        }

        private void btnAlumno_Click(object sender, EventArgs e)
        {
            FormAlumno frm = new FormAlumno();
            frm.Show();
            this.Hide();
        }

        private void btnMateria_Click(object sender, EventArgs e)
        {
            FormMateria frm = new FormMateria();
            frm.Show();
            this.Hide();
        }

        private void MenuPrincipal_Load(object sender, EventArgs e)
        {

        }
    }
}
