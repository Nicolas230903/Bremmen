using BE.Compras;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Compras
{
    public class MP_Proveedores
    {
        private Acceso acc = new Acceso();

        #region querys
        private readonly string INSERT_PROVEEDOR = @"
        INSERT INTO Proveedores (Nombre, CUIT, Direccion, Telefono, Email, Estado,Codigo,RazonSocial,Notas)
        VALUES (@Nombre, @CUIT, @Direccion, @Telefono, @Email, 1,@Codigo, @rs, @notas);

        DECLARE @ProveedorID INT
        SET @ProveedorID = SCOPE_IDENTITY();

        INSERT INTO CuentasCorrientesProveedores (Proveedor_ID, FechaRegistro, NroCompra, Descripcion, Debe, Haber)
        VALUES (@ProveedorID, GETDATE(), NULL, 'Apertura de cuenta corriente', 0, 0);";

        private readonly string GET_PROVEEDORES = @"SELECT * FROM Proveedores";

        private readonly string UPDATE_PROVEEDORES = @"
        BEGIN
            UPDATE Proveedores
            SET Nombre = @Nombre,
                CUIT = @CUIT,
                Direccion = @Direccion,
                Telefono = @Telefono,
                Email = @Email,
                Estado = @Estado,
                Codigo = @Codigo,
                Notas = @Notas,
                RazonSocial = @rs
            WHERE Proveedor_ID = @Proveedor_ID;
        END;";

        private readonly string DELETE_PROVEEDORES = @"
        BEGIN
            UPDATE Proveedores
            SET Estado = 0
            WHERE Proveedor_ID = @Proveedor_ID;
        END;";
        #endregion

        public int InsertProveedor(Proveedores p)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
            new SqlParameter("@Nombre", p.Nombre),
            new SqlParameter("@CUIT", (object)p.CUIT ?? DBNull.Value),
            new SqlParameter("@Direccion", (object)p.Direccion ?? DBNull.Value),
            new SqlParameter("@Telefono", (object)p.Telefono ?? DBNull.Value),
            new SqlParameter("@Email", (object)p.Email ?? DBNull.Value),
            new SqlParameter("@Codigo", (object)p.Codigo ?? DBNull.Value),
            new SqlParameter("@rs", (object)p.RazonSocial ?? DBNull.Value)
            };

            return acc.EscribirQuery(INSERT_PROVEEDOR, sp);
        }

        public int UpdateProveedor(Proveedores p)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Proveedor_ID", p.Proveedor_ID),
                new SqlParameter("@Nombre", p.Nombre),
                new SqlParameter("@CUIT", (object)p.CUIT ?? DBNull.Value),
                new SqlParameter("@Direccion", (object)p.Direccion ?? DBNull.Value),
                new SqlParameter("@Telefono", (object)p.Telefono ?? DBNull.Value),
                new SqlParameter("@Email", (object)p.Email ?? DBNull.Value),
                new SqlParameter("@Codigo", (object)p.Codigo ?? DBNull.Value),
                new SqlParameter("@Estado", p.Estado),
                new SqlParameter("@rs", (object)p.RazonSocial ?? DBNull.Value),
                new SqlParameter("@notas", (object)p.Notas ?? DBNull.Value),

            };

           return acc.EscribirQuery(UPDATE_PROVEEDORES, sp);
        }

        public int DeleteProveedor(int proveedorId)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Proveedor_ID", proveedorId)
            };

           return acc.EscribirQuery(DELETE_PROVEEDORES, sp);
        }

        public DataTable GetProveedores()
        {
            return acc.LeerQuery(GET_PROVEEDORES);
        }
    }
}
