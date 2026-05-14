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
    public partial class FormMateria : Form
    {
        SqlConnection conn;
        SqlCommand cmd;
        public FormMateria()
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
                string sql = "INSERT INTO Materia VALUES(@codigo, @nombre, @uv, @pre)";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                cmd.Parameters.AddWithValue("@nombre", txtNombre.Text == "" ? (object)DBNull.Value : txtNombre.Text);
                cmd.Parameters.AddWithValue("@uv", txtUV.Text == "" ? (object)DBNull.Value : Convert.ToInt32(txtUV.Text));
                cmd.Parameters.AddWithValue("@pre", txtPre.Text == "" ? (object)DBNull.Value : txtPre.Text);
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
                string sql = "SELECT * FROM Materia WHERE CodigoMateria = @codigo";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtNombre.Text = dr["NombreMateria"].ToString();
                    txtUV.Text = dr["UV"].ToString();
                    txtPre.Text = dr["Prerequisites"].ToString();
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
                string sql = "UPDATE Materia SET NombreMateria=@nombre, UV=@uv, Prerequisites=@pre WHERE CodigoMateria=@codigo";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nombre", txtNombre.Text == "" ? (object)DBNull.Value : txtNombre.Text);
                cmd.Parameters.AddWithValue("@uv", txtUV.Text == "" ? (object)DBNull.Value : Convert.ToInt32(txtUV.Text));
                cmd.Parameters.AddWithValue("@pre", txtPre.Text == "" ? (object)DBNull.Value : txtPre.Text);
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
                    string sql = "DELETE FROM Materia WHERE CodigoMateria=@codigo";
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
            txtCodigo.Text = txtNombre.Text = txtUV.Text = txtPre.Text = "";
        }

        private void Volver()
        {
            MenuPrincipal menu = new MenuPrincipal();
            menu.Show();
            this.Hide();
        }
    }
}
