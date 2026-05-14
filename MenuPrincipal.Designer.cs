using System.Windows.Forms;

namespace ARJeffersonCRUD6133261
{
    partial class MenuPrincipal
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnParticipantes;
        private System.Windows.Forms.Button btnAlumno;
        private System.Windows.Forms.Button btnMateria;
        private System.Windows.Forms.Label lblTitulo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnParticipantes = new System.Windows.Forms.Button();
            this.btnAlumno = new System.Windows.Forms.Button();
            this.btnMateria = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnParticipantes
            // 
            this.btnParticipantes.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnParticipantes.ForeColor = System.Drawing.Color.White;
            this.btnParticipantes.Location = new System.Drawing.Point(80, 80);
            this.btnParticipantes.Name = "btnParticipantes";
            this.btnParticipantes.Size = new System.Drawing.Size(240, 40);
            this.btnParticipantes.TabIndex = 1;
            this.btnParticipantes.Text = "Mantenimiento de Participantes";
            this.btnParticipantes.Click += new System.EventHandler(this.btnParticipantes_Click);
            // 
            // btnAlumno
            // 
            this.btnAlumno.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlumno.ForeColor = System.Drawing.Color.White;
            this.btnAlumno.Location = new System.Drawing.Point(80, 140);
            this.btnAlumno.Name = "btnAlumno";
            this.btnAlumno.Size = new System.Drawing.Size(240, 40);
            this.btnAlumno.TabIndex = 2;
            this.btnAlumno.Text = "Mantenimiento de Alumnos";
            this.btnAlumno.Click += new System.EventHandler(this.btnAlumno_Click);
            // 
            // btnMateria
            // 
            this.btnMateria.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMateria.ForeColor = System.Drawing.Color.White;
            this.btnMateria.Location = new System.Drawing.Point(80, 200);
            this.btnMateria.Name = "btnMateria";
            this.btnMateria.Size = new System.Drawing.Size(240, 40);
            this.btnMateria.TabIndex = 3;
            this.btnMateria.Text = "Mantenimiento de Materias";
            this.btnMateria.Click += new System.EventHandler(this.btnMateria_Click);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft YaHei UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(104, 33);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(199, 26);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "CRUD Participantes";
            // 
            // MenuPrincipal
            // 
            this.BackColor = System.Drawing.Color.DarkRed;
            this.ClientSize = new System.Drawing.Size(400, 300);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.btnParticipantes);
            this.Controls.Add(this.btnAlumno);
            this.Controls.Add(this.btnMateria);
            this.Name = "MenuPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menú Principal";
            this.Load += new System.EventHandler(this.MenuPrincipal_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}

