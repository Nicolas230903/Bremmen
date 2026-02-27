using BE.NET8.Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.NET8.Mapers
{
    public class MP_Vendedores
    {
        Acceso acc = new Acceso();

        private string GETVENDEDOERS = @"  SELECT
        Vendedor_ID,
        Codigo,
        Nombre,
        Apellido,
        DNI,
        CUIT,
        RazonSocial,
        Telefono,
        Email,
        Localidad,
        Zona,
        Direccion,
        Tipo,
        Provincia,
        PorcentajeComision,
        LimiteCredito,
        Activo
    FROM Vendedores";

        private string EXIST_DNI = @"BEGIN
            SELECT COUNT(*)
            FROM Vendedores
            WHERE DNI = @DNI
              AND (@Vendedor_ID = 0 OR Vendedor_ID <> @Vendedor_ID)
        END";

        private readonly string EXIST_CODIGO = @"BEGIN
            SELECT COUNT(*)
            FROM Vendedores
            WHERE Codigo = @Codigo
              AND (@Vendedor_ID = 0 OR Vendedor_ID <> @Vendedor_ID)
        END";

        private readonly string EXIST_CUIT = @"BEGIN
            SELECT COUNT(*)
            FROM Vendedores
            WHERE CUIT = @CUIT
              AND (@Vendedor_ID = 0 OR Vendedor_ID <> @Vendedor_ID)
        END";

        private readonly string GET_REVENDEDORES = @"SELECT
        Vendedor_ID,
        Codigo,
        Nombre,
        Apellido,
        DNI,
        CUIT,
        RazonSocial,
        Telefono,
        Email,
        Localidad,
        Zona,
        Direccion,
        Tipo,
        Provincia,
        PorcentajeComision,
        LimiteCredito,
        Activo
    FROM Vendedores
WHERE Tipo = 'R'";
        public DataTable GetVendedores()
        {
            return acc.LeerQuery(GETVENDEDOERS);
        }
        public DataTable GetReVendedores()
        {
            return acc.LeerQuery(GET_REVENDEDORES);
        }

        public int InsertVendedor(Vendedor v)
        {
            SqlParameter outputId = new SqlParameter("@Vendedor_ID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Nombre", v.Nombre),
                new SqlParameter("@Apellido", v.Apellido),
                new SqlParameter("@RazonSocial", v.RazonSocial),
                new SqlParameter("@DNI", v.DNI),
                new SqlParameter("@CUIT", v.CUIT),
                new SqlParameter("@Telefono", v.Telefono),
                new SqlParameter("@Email", v.Email),
                new SqlParameter("@Provincia", v.Provincia),
                new SqlParameter("@Localidad", v.Localidad),
                new SqlParameter("@Direccion", v.Direccion),
                new SqlParameter("@Zona", v.Zona),
                new SqlParameter("@Tipo", v.Tipo),
                new SqlParameter("@PorcentajeComision", v.PorcentajeComision),
                new SqlParameter("@LimiteCredito", v.LimiteCredito),
                new SqlParameter("@Activo", v.Activo),
                new SqlParameter("@Codigo", v.Codigo),
                outputId
            };



            acc.Escribir("sp_InsertVendedor", sp);

            return (int)outputId.Value;
        }

        public int UpdateVendedor(Vendedor v)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
            new SqlParameter("@Vendedor_ID", v.Vendedor_ID),
            new SqlParameter("@Codigo",v.Codigo),
            new SqlParameter("@Nombre", v.Nombre),
            new SqlParameter("@Apellido", v.Apellido),
            new SqlParameter("@RazonSocial", v.RazonSocial),
            new SqlParameter("@DNI", v.DNI),
            new SqlParameter("@CUIT", v.CUIT),
            new SqlParameter("@Telefono", v.Telefono),
            new SqlParameter("@Email", v.Email),
            new SqlParameter("@Provincia", v.Provincia),
            new SqlParameter("@Localidad", v.Localidad),
            new SqlParameter("@Direccion", v.Direccion),
            new SqlParameter("@Zona", v.Zona),
            new SqlParameter("@Tipo", v.Tipo),
            new SqlParameter("@PorcentajeComision", v.PorcentajeComision),
            new SqlParameter("@LimiteCredito", v.LimiteCredito),
            new SqlParameter("@Activo", v.Activo)
            };

            return acc.Escribir("sp_UpdateVendedor", sp);
        }

        public int ExisteDNI(string dni, int? vendedorId = null)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@DNI", dni),
                new SqlParameter("@Vendedor_ID", vendedorId ?? 0)
            };

            int result = acc.EscribirQuery(EXIST_DNI, sp) ;

            return result;
        }

        public int ExisteCUIT(string cuit, int? vendedorId = null)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@CUIT", cuit),
                new SqlParameter("@Vendedor_ID", vendedorId ?? 0)
            };

            int result = acc.EscribirQuery(EXIST_CUIT, sp);

            return result;
        }

        public int ExisteCodigo(string codigo, int? vendedorId = null)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@Codigo", codigo),
                new SqlParameter("@Vendedor_ID", vendedorId ?? 0)
            };

            int result = acc.EscribirQuery(EXIST_CODIGO, sp);

            return result;
        }

        public void AbrirCuentaCorriente(int vendedorId,decimal saldoIncial)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Vendedor_ID", vendedorId),
                new SqlParameter("@SaldoIncial", saldoIncial)
            };

            acc.Escribir("sp_AbrirCuentaCorrienteRevendedor", sp);
        }
    }
}
