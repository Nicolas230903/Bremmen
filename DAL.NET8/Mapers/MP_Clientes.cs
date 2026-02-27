using BE;
using System;
using System.ComponentModel.Design;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DAL.Mapers
{
    public class MP_Clientes
    {
        private readonly Acceso acc = new Acceso();

        #region querys

        private readonly string INSERT_CLIENTE = @"INSERT INTO Cliente (Nombre,Apellido,Correo,Activo,Codigo,CUIT,RazonSocial,Rubro_ID,DNI,Telefono,EsMinorista,Pais,Provincia,Localidad,Direccion,IvaSituacion,TipoDocumentoAfip,CP,Descuento,Vendedor_ID,Notas)
        VALUES (@Nombre,@Apellido,@Correo,@Activo,@Codigo,@CUIT,@RazonSocial,@Rubro_ID,@DNI,@Telefono,@EsMinorista,@Pais,@Provincia,@Localidad,@Direccion,@Situ,@TipoDocumentoAfip,@CP,@Descuento,@Vendedor_ID,@Notas)

         DECLARE @ClienteID int
                SET @ClienteID = SCOPE_IDENTITY()

         INSERT INTO CuentasCorrientes(Cliente_ID, FechaRegistro,CodigoCliente,Debe,Haber)
                VALUES (@ClienteID, GETDATE(),@Codigo,@SaldoInicial,0)";


        private readonly string Get_Clientes_Ticket = @"SELECT Cliente_ID,Codigo,RazonSocial,CUIT,DNI FROM Cliente";

        private readonly string Update_Clientes = @"UPDATE Cliente SET Nombre = @Nombre, Apellido = @Apellido, Correo = @Correo, CUIT = @CUIT, RazonSocial = @RazonSocial, Rubro_ID = @Rubro_ID, DNI = @DNI, Telefono = @Telefono, Pais = @Pais, Provincia = @Provincia, Localidad = @Localidad, Direccion = @Direccion ,
        IvaSituacion = @iva, TipoDocumentoAfip = @tipodoc, CP = @CP , Activo = @Activo, Descuento = @Descuento, Vendedor_ID = @Vendedor_ID, Notas = @Notas
        where Cliente_ID = @Cliente_ID";

        #endregion

        public int InsertCliente(Clientes cliente)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Nombre",cliente.Nombre),
                new SqlParameter("@Apellido", cliente.Apellido),
                new SqlParameter("@Correo", cliente.Correo),
                new SqlParameter("@Activo", cliente.Activo),
                new SqlParameter("@Codigo", cliente.Codigo),
                new SqlParameter("@CUIT", cliente.CUIT),
                new SqlParameter("@RazonSocial", cliente.RazonSocial),
                new SqlParameter("@Rubro_ID",cliente.Rubro_ID),
                new SqlParameter("@DNI",cliente.DNI),
                new SqlParameter("@Telefono",cliente.Telefono),
                new SqlParameter("@EsMinorista",cliente.EsMinorista),
                new SqlParameter("@Pais" ,cliente.Pais),
                new SqlParameter("@Provincia" ,cliente.Provincia),
                new SqlParameter("@Localidad" ,cliente.Localidad),
                new SqlParameter("@Direccion" ,cliente.Direccion),
                new SqlParameter("@Situ" ,cliente.IvaSituacion),
                new SqlParameter("@TipoDocumentoAfip" ,cliente.TipoDocumentoAfip),
                new SqlParameter("@CP" ,cliente.CP),
                new SqlParameter("@Vendedor_ID",cliente.Vendedor_ID),
                new SqlParameter("@Descuento",cliente.Descuento),
                new SqlParameter("@SaldoInicial",cliente.SaldoIncial),
                new SqlParameter("@Notas",cliente.SaldoIncial)

            };

            return acc.EscribirQuery(INSERT_CLIENTE, sp);
        }

   
        public int ModificarCliente(Clientes cliente)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
             new SqlParameter("@Cliente_ID",cliente.Cliente_ID),
             new SqlParameter("@Nombre",cliente.Nombre),
             new SqlParameter("@Apellido", cliente.Apellido),
             new SqlParameter("@Correo", cliente.Correo),
             new SqlParameter("@CUIT", cliente.CUIT),
             new SqlParameter("@RazonSocial", cliente.RazonSocial),
             new SqlParameter("@Rubro_ID",cliente.Rubro_ID),
             new SqlParameter("@DNI",cliente.DNI),
             new SqlParameter("@Telefono",cliente.Telefono),
             new SqlParameter("@Pais" ,cliente.Pais),
             new SqlParameter("@Provincia" ,cliente.Provincia),
             new SqlParameter("@Localidad" ,cliente.Localidad),
             new SqlParameter("@Direccion" ,cliente.Direccion),
             new SqlParameter("@iva" ,cliente.IvaSituacion),
             new SqlParameter("@tipodoc" ,cliente.TipoDocumentoAfip),
             new SqlParameter("@CP" ,cliente.CP),
             new SqlParameter("@Activo" ,cliente.Activo),
             new SqlParameter("@Vendedor_ID",cliente.Vendedor_ID),
             new SqlParameter("@Descuento",cliente.Descuento),
             new SqlParameter("@Notas",cliente.Notas)

            };

            return acc.EscribirQuery(Update_Clientes, sp);
        }

        public bool ExisteCodigo(string codigo)
        {
            bool exists = false;

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Codigo",codigo),
            };

            DataTable result = acc.Leer("ExisteCodigo", sp);

            if (result.Rows.Count > 0 && Convert.ToInt32(result.Rows[0][0]) > 0)
            {
                exists = true;  // El usuario existe
            }

            return exists;
        }

        public Clientes ObtenerClienteIdPorEmail(string email,string nombre,string apelldo,string telefono, string rsocial)
        {

            string sql = @"
                SELECT *
                FROM Cliente
                WHERE 
                    (Correo = @email AND @email <> '')
                    OR
                    (Telefono = @telefono AND @telefono <> '')
            ";


            SqlParameter[] sp = 
            {
                new SqlParameter("@email", email ?? string.Empty),
                 new SqlParameter("@telefono", telefono ?? string.Empty)
            };

            DataTable dt = acc.LeerQuery(sql, sp);

            if (dt.Rows.Count == 0)
            {
                string codigo = GenerarCodigoCliente();

                string sqlInsert = @"
                    INSERT INTO Cliente (RazonSocial, Telefono, Correo, Codigo,Activo, FechaCreacion, Nombre,Apellido,EsMinorista,Vendedor_ID)
                    OUTPUT INSERTED.Cliente_ID
                    VALUES (@razon, @telefono, @correo, @codigo,1,GETDATE(),@nombre,@apellido,0,8)
                ";

                SqlParameter[] spInsert =
                {
                    new SqlParameter("@razon",rsocial),
                    new SqlParameter("@telefono",telefono),
                    new SqlParameter("@correo", email),
                    new SqlParameter("@codigo",codigo),
                    new SqlParameter("@nombre",nombre),
                    new SqlParameter("@apellido",apelldo)
                };

                int nuevoClienteId = Convert.ToInt32(
                    acc.ObetenerDatosQuery(sqlInsert, spInsert)
                );

                return new Clientes
                {
                    Cliente_ID = nuevoClienteId,
                    Correo = email,
                    Telefono = telefono,
                    Codigo = codigo,
                    RazonSocial = rsocial
                };
            }

            DataRow r = dt.Rows[0];

            return new Clientes
            {
                RazonSocial = r["RazonSocial"].ToString(),
                Telefono = r["Telefono"].ToString(),
                Codigo = r["Codigo"].ToString(),
                Cliente_ID = Convert.ToInt32(r["Cliente_ID"].ToString())
            };
               
        }

        public string GenerarCodigoCliente()
        {
            string sql = "SELECT ISNULL(MAX(Cliente_ID), 0) + 1 FROM Cliente";
            int nextId = Convert.ToInt32(acc.ObetenerDatosQuery(sql));

            return $"CLI{nextId.ToString("D6")}";
        }


        public bool ExisteCodigoMinorista(string codigo)
        {
            bool exists = false;

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Codigo",codigo),
            };

            DataTable result = acc.Leer("ExisteCodigoMinorista", sp);

            if (result.Rows.Count > 0 && Convert.ToInt32(result.Rows[0][0]) > 0)
            {
                exists = true;  // El usuario existe
            }

            return exists;
        }

        public bool ExisteDNI(string dni)
        {
            bool exists = false;

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@DNI",dni),
            };

            DataTable result = acc.Leer("ExisteDNI", sp);

            if (result.Rows.Count > 0 && Convert.ToInt32(result.Rows[0][0]) > 0)
            {
                exists = true;  // El usuario existe
            }

            return exists;
        }

        public bool ExisteDNIMinorista(string dni)
        {
            bool exists = false;


            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@DNI",dni),
            };

            DataTable result = acc.Leer("ExisteDNIMinorista", sp);

            if (result.Rows.Count > 0 && Convert.ToInt32(result.Rows[0][0]) > 0)
            {
                exists = true;  // El usuario existe
            }

            return exists;
        }

        public bool ExisteCorreo(string correo)
        {
            bool exists = false;

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Correo",correo),
            };

            DataTable result = acc.Leer("ExisteCorreo", sp);

            if (result.Rows.Count > 0 && Convert.ToInt32(result.Rows[0][0]) > 0)
            {
                exists = true;  // El usuario existe
            }

            return exists;
        }

        public bool ExisteCorreoMinorista(string correo)
        {
            bool exists = false;


            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Correo",correo),
            };

            DataTable result = acc.Leer("ExisteCorreoMinorista", sp);

            if (result.Rows.Count > 0 && Convert.ToInt32(result.Rows[0][0]) > 0)
            {
                exists = true;  // El usuario existe
            }

            return exists;
        }

        public DataTable GetClientesTicket()
        {
            return acc.LeerQuery(Get_Clientes_Ticket);
        }
        public DataTable GetClientesActivos()
        {
            return acc.Leer("GetClientesActivos");
        }

        public DataTable GetAllClientes()
        {

            return acc.Leer("GetClientes");
        }

        public DataTable GetClientesMinoristas()
        {
            return acc.Leer("GetClientesMinorista");
        }

        public DataTable GetClientesMinoristasActivos()
        {
            return acc.Leer("GetClientesMinoristasActivos");
        }

        public int EliminarCliente(bool activo, int clienteID)
        {

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Activo",activo),
                new SqlParameter("@Cliente_ID",clienteID)
            };

            return acc.Escribir("EliminarCliente", sp);
        }


    }
}
