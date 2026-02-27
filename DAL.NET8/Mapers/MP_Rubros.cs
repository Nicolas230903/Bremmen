using BE;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DAL.Mapers
{
    public class MP_Rubros
    {
        private readonly Acceso acc = new Acceso();

        #region Querys

        private readonly string UPDATE_RUBRO = @"UPDATE Rubro SET Nombre = @Nombre , Descripcion = @Descripcion WHERE Rubro_ID = @ID";

        private readonly string ELIMINAR_RUBRO = @"DELETE FROM Rubro
        WHERE Rubro_ID = @ID
          AND NOT EXISTS (SELECT 1 
                          FROM Productos 
                          WHERE Productos.Rubro_ID = Rubro.Rubro_ID)
          AND NOT EXISTS (SELECT 1 
                          FROM Cliente 
                          WHERE Cliente.Rubro_ID = Rubro.Rubro_ID);";
        #endregion

        public int InsertRubro(Rubros rubros)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Nombre",rubros.Nombre),
                new SqlParameter("@Descripcion",rubros.Descripcion)
            };

            return acc.Escribir("InsertRubro", sp);
        }

        public void InsertarRubroSiNoExiste(string nombre)
        {
            string sql = @"
        IF NOT EXISTS (
            SELECT 1 FROM Rubro WHERE Nombre = @Nombre
        )
        INSERT INTO Rubro (Nombre, Descripcion)
        VALUES (@Nombre, '')";

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Nombre",nombre)
            };

            int result = acc.EscribirQuery(sql,sp);
        }
        public int UpdateRubro(Rubros rb)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Nombre",rb.Nombre),
                new SqlParameter("@Descripcion",rb.Descripcion),
                new SqlParameter("@ID",rb.Rubro_ID)
            };

            return acc.EscribirQuery(UPDATE_RUBRO, sp);
        }

        public int EliminarProducto(int id)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@ID",id)
            };

            return acc.EscribirQuery(ELIMINAR_RUBRO, sp);
        }

        public DataTable GetRubros()
        {
            return acc.Leer("GetRubros");
        }
    }
}
