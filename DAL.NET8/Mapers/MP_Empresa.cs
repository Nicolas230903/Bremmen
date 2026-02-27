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
    public class MP_Empresa
    {
        private readonly Acceso acc = new Acceso();

        #region Querys

        private readonly string UPDATE_EMPRESA = @"UPDATE Empresa SET Nombre = @Nombre, CUIT = @CUIT, Direccion = @Direccion,
        Telefono = @Telefono, Email = @Email, IIBB = @IIBB, InicioActividades = @Inicio, CondicionIva = @iva
        WHERE Empresa_ID = @ID";

        private readonly string GET_EMPRESA = @"SELECT * FROM Empresa";
        #endregion

        public int UpdateEmpresa(Empresa ep)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Nombre",ep.Nombre),
                new SqlParameter("@CUIT",ep.CUIT),
                new SqlParameter("@Direccion",ep.Direccion),
                new SqlParameter("@Telefono",ep.Telefono),
                new SqlParameter("@Email",ep.Email),
                new SqlParameter("@IIBB",ep.IIBB),
                new SqlParameter("@Inicio",ep.InicioActividaddes),
                new SqlParameter("@iva",ep.CondicionIva),
                new SqlParameter("@ID",ep.Empresa_ID)

            };

            return acc.EscribirQuery(UPDATE_EMPRESA, sp);
        }


        public DataTable GetEmpresa()
        {
            return acc.LeerQuery(GET_EMPRESA);
        }
    }
}
