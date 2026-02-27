using BE;
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DAL.Mapers
{
    public class MP_Usuarios
    {
        private readonly Acceso acc = new Acceso();

        public DataTable InicioSession(Usuarios us)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@UserName",us.UserName),
                new SqlParameter("@Password",us.Password),
                //new SqlParameter("IdRol",us.IdRol)
            };

            return acc.Leer("InicioSession", sp);
        }


        public DataTable GetRoles()
        {
            return acc.Leer("GetRoles");
        }

        public Usuarios ObtenerUsuarioLoginName(string loginName)
        {
            Usuarios result = null;
            SqlParameter[] parametros = new SqlParameter[1]
            {
            new SqlParameter("@UserName", loginName)
            };
            DataTable dataTable = acc.Leer("GetUserForUserName", parametros);
            if (dataTable.Rows.Count > 0)
            {
                DataRow dataRow = dataTable.Rows[0];
                result = new Usuarios
                {
                    UserID = Convert.ToInt32(dataRow["UserID"]),
                    Nombre = dataRow["Nombre"].ToString(),
                    DNI = dataRow["DNI"].ToString(),
                    IdRol = Convert.ToInt32(dataRow["IdRol"]),
                };
            }

            return result;
        }

        public int InsertUsuario(Usuarios us)
        {

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@UserName",us.UserName),
                new SqlParameter("@Password",us.Password),
                new SqlParameter("@Nombre", us.Nombre),
                new SqlParameter("@Correo", us.Correo),
                new SqlParameter("@Estado", us.Estado),
                new SqlParameter("@DNI", us.DNI),
                new SqlParameter("@IdRol", us.IdRol)

            };

            return acc.Escribir("InsertUsuarios", sp);
        }

        public bool ExisteUsuario(string username)
        {
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@UserName", username),
                new SqlParameter
                {
                    ParameterName = "@Exists",
                    SqlDbType = SqlDbType.Bit,
                    Direction = ParameterDirection.Output
                }
            };

            acc.Leer("ExisteUsuario", param);

            bool exists = (bool)param[1].Value;
            return exists;
        }

        public DataTable GetUsuarios()
        {
            return acc.Leer("GetUsuarios");
        }

        public int ModificarUsuarios(Usuarios us)
        {

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("UserID", us.UserID),
                new SqlParameter("@UserName",us.UserName),
                new SqlParameter("@Password",us.Password),
                new SqlParameter("@Nombre", us.Nombre),
                new SqlParameter("@Dni", us.DNI),
                new SqlParameter("@Correo", us.Correo),
                new SqlParameter("@IdRol", us.IdRol),
                new SqlParameter("@Estado", us.Estado)
            };

            return acc.Escribir("UpdateUsuarios", sp);
        }
    }
}
