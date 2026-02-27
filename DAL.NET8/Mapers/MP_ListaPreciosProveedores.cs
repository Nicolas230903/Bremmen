using BE.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Mapers
{
    public class MP_ListaPreciosProveedores
    {

        Acceso acc= new Acceso();

        private readonly string GET_ListaS = @"SELECT * FROM ListaCostos";

        private readonly string GET_LISTAS_ACTIVAS = @"SELECT * FROM ListaCostos WHERE Activa = 1";

        private readonly string INSERT_LISTAS = @"INSERT INTO ListaCostos(Nombre,Descuento,Activa) VALUES(@Nombre,@Descuento,1)";

        private readonly string UPDATE_LISTAS = @"UPDATE ListaCostos SET Nombre = @Nombre, Descuento = @Descuento WHERE ListaCosto_ID = @Id";

        private readonly string DESCACT_LISTAS = @"UPDATE ListaCostos SET Activa = @Estado WHERE ListaCosto_ID = @Id";


        public int InsertLista(ListasPreciosProveedores ls)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Nombre",ls.Nombre),
                new SqlParameter("@Descuento",ls.Descuento)
            };

            return acc.EscribirQuery(INSERT_LISTAS,sp);
        }

        public DataTable GetListasActivas()
        {
            return acc.LeerQuery(GET_LISTAS_ACTIVAS);
        }
        public int UpdateLista(ListasPreciosProveedores ls)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Nombre",ls.Nombre),
                new SqlParameter("@Descuento",ls.Descuento),
                new SqlParameter("@Id",ls.ListaCosto_ID)
            };

            return acc.EscribirQuery(UPDATE_LISTAS, sp);
        }

        public int DESACAT_LISTA(int id, int estado)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Estado",estado),
                new SqlParameter("@Id",id)
            };

            return acc.EscribirQuery(DESCACT_LISTAS,sp);
        }

        public DataTable GetListas()
        {
            return acc.LeerQuery(GET_ListaS);
        }
    }
}
