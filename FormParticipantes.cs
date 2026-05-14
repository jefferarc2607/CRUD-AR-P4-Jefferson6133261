using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ARJeffersonCRUD6133261
{
    public partial class FormParticipantes : Form
    {
        SqlConnection conn;
        SqlCommand cmd;
        string cadena;

        public FormParticipantes()
        {
            InitializeComponent();

            conexion cn = new conexion();
            cn.conec();
            cadena = cn.cadena;
            conn = new SqlConnection(cadena);
            conn.Open();
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "INSERT INTO Participantes VALUES(@codigo, @nombres, @apellidos, @edad)";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                cmd.Parameters.AddWithValue("@nombres", txtNombres.Text);
                cmd.Parameters.AddWithValue("@apellidos", txtApellidos.Text);
                cmd.Parameters.AddWithValue("@edad", Convert.ToInt32(txtEdad.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Insertado");
                Limpiar();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "SELECT * FROM Participantes WHERE Codigo = @codigo";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtNombres.Text = dr["Nombres"].ToString();
                    txtApellidos.Text = dr["Apellidos"].ToString();
                    txtEdad.Text = dr["Edad"].ToString();
                    btnModificar.Visible = true;
                    btnEliminar.Visible = true;
                }
                else MessageBox.Show("No existe");
                dr.Close();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "UPDATE Participantes SET Nombres=@nombres, Apellidos=@apellidos, Edad=@edad WHERE Codigo=@codigo";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nombres", txtNombres.Text);
                cmd.Parameters.AddWithValue("@apellidos", txtApellidos.Text);
                cmd.Parameters.AddWithValue("@edad", Convert.ToInt32(txtEdad.Text));
                cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Modificado");
                Volver();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Eliminar?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    string sql = "DELETE FROM Participantes WHERE Codigo=@codigo";
                    cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Eliminado");
                    Volver();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        private void btnVolver_Click(object sender, EventArgs e) { Volver(); }

        private void Limpiar() { txtCodigo.Text = txtNombres.Text = txtApellidos.Text = txtEdad.Text = ""; }

        private void Volver()
        {
            MenuPrincipal menu = new MenuPrincipal();
            menu.Show();
            this.Hide();
        }
    }
}

