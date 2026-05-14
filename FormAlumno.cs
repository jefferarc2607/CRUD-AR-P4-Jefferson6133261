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
    public partial class FormAlumno : Form
    {
        SqlConnection conn;
        SqlCommand cmd;
        public FormAlumno()
        {
            InitializeComponent();
            string cadena;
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
                string sql = "INSERT INTO Alumno VALUES(@codigo, @pnombre, @snombre, @papellido, @sapellido, @edad, @direccion)";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                cmd.Parameters.AddWithValue("@pnombre", txtPrimerNombre.Text == "" ? (object)DBNull.Value : txtPrimerNombre.Text);
                cmd.Parameters.AddWithValue("@snombre", txtSegundoNombre.Text == "" ? (object)DBNull.Value : txtSegundoNombre.Text);
                cmd.Parameters.AddWithValue("@papellido", txtPrimerApellido.Text == "" ? (object)DBNull.Value : txtPrimerApellido.Text);
                cmd.Parameters.AddWithValue("@sapellido", txtSegundoApellido.Text == "" ? (object)DBNull.Value : txtSegundoApellido.Text);
                cmd.Parameters.AddWithValue("@edad", txtEdad.Text == "" ? (object)DBNull.Value : Convert.ToInt32(txtEdad.Text));
                cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text == "" ? (object)DBNull.Value : txtDireccion.Text);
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
                string sql = "SELECT * FROM Alumno WHERE CodigoAlumno = @codigo";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtPrimerNombre.Text = dr["PrimerNombre"].ToString();
                    txtSegundoNombre.Text = dr["SegundoNombre"].ToString();
                    txtPrimerApellido.Text = dr["PrimerApellido"].ToString();
                    txtSegundoApellido.Text = dr["SegundoApellido"].ToString();
                    txtEdad.Text = dr["Edad"].ToString();
                    txtDireccion.Text = dr["Direccion"].ToString();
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
                string sql = "UPDATE Alumno SET PrimerNombre=@pnombre, SegundoNombre=@snombre, PrimerApellido=@papellido, SegundoApellido=@sapellido, Edad=@edad, Direccion=@direccion WHERE CodigoAlumno=@codigo";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pnombre", txtPrimerNombre.Text == "" ? (object)DBNull.Value : txtPrimerNombre.Text);
                cmd.Parameters.AddWithValue("@snombre", txtSegundoNombre.Text == "" ? (object)DBNull.Value : txtSegundoNombre.Text);
                cmd.Parameters.AddWithValue("@papellido", txtPrimerApellido.Text == "" ? (object)DBNull.Value : txtPrimerApellido.Text);
                cmd.Parameters.AddWithValue("@sapellido", txtSegundoApellido.Text == "" ? (object)DBNull.Value : txtSegundoApellido.Text);
                cmd.Parameters.AddWithValue("@edad", txtEdad.Text == "" ? (object)DBNull.Value : Convert.ToInt32(txtEdad.Text));
                cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text == "" ? (object)DBNull.Value : txtDireccion.Text);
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
                    string sql = "DELETE FROM Alumno WHERE CodigoAlumno=@codigo";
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

        private void Limpiar()
        {
            txtCodigo.Text = txtPrimerNombre.Text = txtSegundoNombre.Text = txtPrimerApellido.Text = txtSegundoApellido.Text = txtEdad.Text = txtDireccion.Text = "";
        }

        private void Volver()
        {
            MenuPrincipal menu = new MenuPrincipal();
            menu.Show();
            this.Hide();
        }
    }
}
