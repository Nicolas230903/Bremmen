using BE;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace DAL.Mapers
{
    public class MP_Permiso
    {
        private readonly Acceso acc = new Acceso();

        public  DataTable ObtenerPermisosPorUsuario(int idUsuario)
        {
            string query = "ObtenerPermisosPorUsuario"; // Nombre del procedimiento almacenado
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@IdUsuario", idUsuario)
            };

            return acc.Leer(query, sp); // Asumiendo que 'LeerDirecto' es un método que ejecuta una consulta y devuelve un DataTable
        }

    }
}
