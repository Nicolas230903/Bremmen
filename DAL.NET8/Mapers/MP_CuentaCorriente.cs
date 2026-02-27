using BE;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using static System.Net.Mime.MediaTypeNames;
using BE.NET8.Contabilidad;

namespace DAL.Mapers
{
    public class MP_CuentaCorriente
    {
        Acceso acc = new Acceso();

        //CLIENTES
        private readonly string InsertMov = @"
        BEGIN
                DECLARE @Debe  DECIMAL(18,2) = 0;
                DECLARE @Haber DECIMAL(18,2) = 0;

                -- Ajuste según tipo
                IF @TipoMovimiento = 'D'
                    SET @Debe = @Importe;
                ELSE
                    SET @Haber = @Importe;

                INSERT INTO CuentasCorrientes
                (
                    Cliente_ID,
                    FechaRegistro,
                    Descripcion,
                    Debe,
                    Haber
                )
                VALUES
                (
                    @Cliente_ID,
                    @Fecha,
                    @Descripcion,
                    @Debe,
                    @Haber
                );

            END";

        private readonly string UpdateMov = @"
        BEGIN
            DECLARE @Debe  DECIMAL(18,2) = 0;
            DECLARE @Haber DECIMAL(18,2) = 0;

            IF @TipoMovimiento = 'D'
                SET @Debe = @Importe;
            ELSE
                SET @Haber = @Importe;

            UPDATE CuentasCorrientes
            SET
                FechaRegistro = @Fecha,
                Descripcion   = @Descripcion,
                Debe          = @Debe,
                Haber         = @Haber
            WHERE CuentaCorriente_ID = @CuentaCorriente_ID
              AND Cliente_ID    = @Cliente_ID;
        END";

        private readonly string DeleteMov = @"
        BEGIN
            DELETE FROM CuentasCorrientes
            WHERE CuentaCorriente_ID = @CuentaCorriente_ID
              AND Cliente_ID    = @Cliente_ID;
        END";

        //PROVEEDORES
        private readonly string InsertMovPR = @"
        BEGIN
                DECLARE @Debe  DECIMAL(18,2) = 0;
                DECLARE @Haber DECIMAL(18,2) = 0;

                -- Ajuste según tipo
                IF @TipoMovimiento = 'D'
                    SET @Debe = @Importe;
                ELSE
                    SET @Haber = @Importe;

                INSERT INTO CuentasCorrientesProveedores
                (
                    Proveedor_ID,
                    FechaRegistro,
                    Descripcion,
                    Debe,
                    Haber
                )
                VALUES
                (
                    @Proveedor_ID,
                    @Fecha,
                    @Descripcion,
                    @Debe,
                    @Haber
                );

            END";

        private readonly string UpdateMovPR = @"
        BEGIN
            DECLARE @Debe  DECIMAL(18,2) = 0;
            DECLARE @Haber DECIMAL(18,2) = 0;

            IF @TipoMovimiento = 'D'
                SET @Debe = @Importe;
            ELSE
                SET @Haber = @Importe;

            UPDATE CuentasCorrientesProveedores
            SET
                FechaRegistro = @Fecha,
                Descripcion   = @Descripcion,
                Debe          = @Debe,
                Haber         = @Haber
            WHERE CuentaCorrienteProv_ID = @CuentaCorriente_ID
              AND Proveedor_ID    = @Proveedor_ID;
        END";

        private readonly string DeleteMovPR = @"
        BEGIN
            DELETE FROM CuentasCorrientesProveedores
            WHERE CuentaCorrienteProv_ID = @CuentaCorriente_ID
              AND Proveedor_ID    = @Proveedor_ID;
        END";

        public DataTable GetCC(int cliente_ID,bool ultimocero)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Cliente_ID",cliente_ID),
                new SqlParameter("DesdeUltimoSaldoCero",ultimocero)
            };

            return acc.Leer("GetCuentasCorrientes", sp);
        }


        public DataTable GetCCProv(int proveedor_ID)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Proveedor_ID",proveedor_ID)
            };

            return acc.Leer("GetCuentasCorrientesProveedor", sp);
        }

        //CLIENTE
        public int InsertMovimiento(CuentasCorrientes mov, DateTime Fecha,string tipo)
        {
            if(tipo == "C")
            {
                SqlParameter[] sp =
                {
                new SqlParameter("@Cliente_ID", mov.Cliente_ID),
                new SqlParameter("@TipoMovimiento", mov.TipoMovimineto),
                new SqlParameter("@Fecha",Fecha),
                new SqlParameter("@Importe", mov.Importe),
                new SqlParameter("@Descripcion", mov.Descripcion)
            };

                return acc.EscribirQuery(InsertMov, sp);
            }
            else
            {
                SqlParameter[] sp =
          {
                new SqlParameter("@Proveedor_ID", mov.Proveedor_ID),
                new SqlParameter("@TipoMovimiento", mov.TipoMovimineto),
                new SqlParameter("@Fecha",Fecha),
                new SqlParameter("@Importe", mov.Importe),
                new SqlParameter("@Descripcion", mov.Descripcion)
            };

                return acc.EscribirQuery(InsertMovPR, sp);
            }
        
        }
        public int ModificaMovimiento(CuentasCorrientes mov, DateTime Fecha,string tipo)
        {
            if(tipo == "C")
            {
                SqlParameter[] sp =
                {
                    new SqlParameter("@Cliente_ID", mov.Cliente_ID),
                    new SqlParameter("@CuentaCorriente_ID",mov.CuentaCorriente_ID),
                    new SqlParameter("@TipoMovimiento", mov.TipoMovimineto),
                    new SqlParameter("@Fecha",Fecha),
                    new SqlParameter("@Importe",mov.Importe),
                    new SqlParameter("@Descripcion",mov.Descripcion)
                };

                return acc.EscribirQuery(UpdateMov, sp);
            }
            else
            {
                SqlParameter[] sp =
               {
                new SqlParameter("@Proveedor_ID", mov.Proveedor_ID),
                new SqlParameter("@CuentaCorriente_ID",mov.CuentaCorrienteProv_ID),
                new SqlParameter("@TipoMovimiento", mov.TipoMovimineto),
                new SqlParameter("@Fecha",Fecha),
                new SqlParameter("@Importe",mov.Importe),
                new SqlParameter("@Descripcion",mov.Descripcion)
                };

                return acc.EscribirQuery(UpdateMovPR, sp);
            }
          
        }
        public int DeleteMovimiento(CuentasCorrientes mov,string tipo)
        {
            if(tipo == "C")
            {
                SqlParameter[] sp =
                {
                new SqlParameter("@Cliente_ID",mov.Cliente_ID),
                new SqlParameter("@CuentaCorriente_ID",mov.CuentaCorriente_ID)
                };

                return acc.EscribirQuery(DeleteMov, sp);
            }
            else{
                SqlParameter[] sp =
                {
                new SqlParameter("@Proveedor_ID",mov.Proveedor_ID),
                new SqlParameter("@CuentaCorriente_ID",mov.CuentaCorrienteProv_ID)
                };

                return acc.EscribirQuery(DeleteMovPR, sp);
            }
        
        }

    }

}
