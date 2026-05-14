using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARJeffersonCRUD6133261
{
    internal class conexion
    {
        public string cadena;

        public void conec()
        {
            cadena = "Data Source=JEFFERSONARCE77\\SQLEXPRESS;Initial Catalog=BD_6133261Jefferson;Integrated Security=True;";
        }
    }
}
