using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.NET8.Mapers
{
    public class MP_Deposito
    {
        Acceso acc = new Acceso();

        #region Querys

        private readonly string GET_DEPOSITOS = @"SELECT * FROM DEPOSITOS";

        private readonly string INSERT_DEPOSITOS = @"INSERT INTO Depositos(Nombre) Values(@Nombre)";

        private readonly string UPDATE_DEPOSITO = @"UPDATE Depositos SET Nombre = @Nombre WHERE Deposito_ID = @ID";

        #endregion

        public DataTable GetDepositos()
        {
            return acc.LeerQuery(GET_DEPOSITOS);
        }

        public int InsertDeposito(string nombre)
        {
            SqlParameter[] SP = 
            {
                new SqlParameter("@Nombre", nombre)
            };

            return acc.EscribirQuery(INSERT_DEPOSITOS, SP); 
        }

        public int UpdateDeposito(string nombre,int id)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@Nombre",nombre),
                new SqlParameter("id",id)
            };

            return acc.EscribirQuery(UPDATE_DEPOSITO, sp);  
        }
    }
}
