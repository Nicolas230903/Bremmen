using BE;
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Reflection.Emit;
using BE.Compras;

namespace DAL.Mapers
{
    public class MP_Productos
    {
        private readonly Acceso acc = new Acceso();

        #region Querys
        private readonly string Insert_Producto = @"
        INSERT INTO Productos (
            Codigo,Nombre,Descripcion,Activo,PrecioCosto,FechaCreacion,Rubro_ID,Imagen,Utilidad,
            CodBarras,ExtencionImagen,IdIva,
            PorcentajeX10,PorcentajeX20,PorcentajeX25,PorcentajeX50,PorcentajeX100,PorcentajeXBulto,
            PrecioX10,PrecioX20,PrecioX25,PrecioX50,PrecioX100,PrecioXBulto,PrecioXUnidad,Proveedor_ID,Descuento,PrecioLista,StockMinimo
        ) 
        VALUES (
            @Codigo,@Nombre,@Descripcion,@Activo,@PrecioCosto,@Fecha,@Rubro_ID,@Imagen,@Utilidad,
            @CodBarras,@ExtencionImagen,@Iva,
            @PorcentajeX10,@PorcentajeX20,@PorcentajeX25,@PorcentajeX50,@PorcentajeX100,@PorcentajeXBulto,
            @PrecioX10,@PrecioX20,@PrecioX25,@PrecioX50,@PrecioX100,@PrecioXBulto,@PrecioXUnidad,@Proveedor_ID,@Descuento,@PrecioLista,@StockMinimo
        );

        DECLARE @ProductoID INT = SCOPE_IDENTITY();

        INSERT INTO Stock(Producto_ID, Deposito_ID, Cantidad)
        VALUES (@ProductoID, @Deposito, @Stock);

        IF @Stock > 0
            INSERT INTO MovimientosStock(Producto_ID, Deposito_ID, TipoMovimiento, Cantidad, Observacion)
            VALUES (@ProductoID, @Deposito, 'ENTRADA', @Stock, 'Stock inicial');

        SELECT @ProductoID AS Producto_ID;";

        public string UPDATE_PROD = @" DECLARE @StockAnterior INT = 0;
            DECLARE @DepositoAnterior INT = NULL;

            -- Buscar stock existente del producto (sin importar depósito)
            SELECT 
                @StockAnterior = Cantidad,
                @DepositoAnterior = Deposito_ID
            FROM Stock
            WHERE Producto_ID = @Producto_ID;

            -- 🔹 Actualizar datos del producto
            UPDATE Productos
            SET 
                Codigo = @Codigo,
                Nombre = @Nombre,
                Descripcion = @Descripcion,
                Activo = @Activo,
                PrecioCosto = @PrecioCosto,
                Rubro_ID = @Rubro_ID,
                Imagen = @Imagen,
                Utilidad = @Utilidad,
                CodBarras = @CodBarras,
                ExtencionImagen = @ExtencionImagen,
                IdIva = @Iva,
                PorcentajeX10 = @PorcentajeX10,
                PorcentajeX20 = @PorcentajeX20,
                PorcentajeX25 = @PorcentajeX25,
                PorcentajeX50 = @PorcentajeX50,
                PorcentajeX100 = @PorcentajeX100,
                PorcentajeXBulto = @PorcentajeXBulto,
                PrecioX10 = @PrecioX10,
                PrecioX20 = @PrecioX20,
                PrecioX25 = @PrecioX25,
                PrecioX50 = @PrecioX50,
                PrecioX100 = @PrecioX100,
                PrecioXBulto = @PrecioXBulto,
                PrecioXUnidad = @PrecioXUnidad,
                Proveedor_ID = @Proveedor_ID,
                Descuento = @Descuento,
                PrecioLista = @PrecioLista,
                StockMinimo = @StockMinimo
            WHERE Producto_ID = @Producto_ID;

            -- 🔹 Manejo de stock (UN SOLO REGISTRO)
            IF @DepositoAnterior IS NOT NULL
            BEGIN
                -- Existe stock → actualizar cantidad y depósito
                UPDATE Stock
                SET 
                    Cantidad = @NuevoStock,
                    Deposito_ID = @Deposito
                WHERE Producto_ID = @Producto_ID;
            END
            ELSE
            BEGIN
                -- No existe stock → insertar
                INSERT INTO Stock (Producto_ID, Deposito_ID, Cantidad)
                VALUES (@Producto_ID, @Deposito, @NuevoStock);
            END

            -- 🔹 Registrar movimiento si hubo cambio de stock o depósito
            IF @NuevoStock <> @StockAnterior OR @DepositoAnterior <> @Deposito
            BEGIN
                INSERT INTO MovimientosStock (
                    Producto_ID,
                    Deposito_ID,
                    TipoMovimiento,
                    Cantidad,
                    Observacion
                )
                VALUES (
                    @Producto_ID,
                    @Deposito,
                    CASE 
                        WHEN @NuevoStock > @StockAnterior THEN 'ENTRADA'
                        WHEN @NuevoStock < @StockAnterior THEN 'SALIDA'
                        ELSE 'TRASLADO'
                    END,
                    ABS(@NuevoStock - @StockAnterior),
                    @Observacion
                );
            END";

        private readonly string GetProductosPaginados = @"
        SELECT productos.Producto_ID,
        Codigo,
        productos.Nombre,
        Descripcion,
        Utilidad,
        PrecioCosto AS Costo,
        Rubro_ID,
        CodBarras,
        S.Cantidad AS Stock,
        IdIva,
        PorcentajeX10,
        PorcentajeX20,
        PorcentajeX25,
        PorcentajeX50,
        PorcentajeX100,
        PorcentajeXBulto,
        PrecioXUnidad AS Publico,
        PrecioX10 AS Distribuidor,
        PrecioX20 AS Obrador,
        PrecioX25 AS Lista1,
        PrecioX50 AS Lista2,
        PrecioX100 AS Lista3,
        PrecioXBulto AS Lista4,
        Activo,
        D.Deposito_ID AS Deposito,
        D.Nombre,
        PrecioLista,
        Descuento,
        StockMinimo,Proveedor_ID
        FROM Productos
        LEFT JOIN Stock S ON S.Producto_ID = Productos.Producto_ID
        LEFT JOIN Depositos D ON D.Deposito_ID = S.Deposito_ID
        WHERE Activo = 1
        ORDER BY productos.Producto_ID
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

        private readonly string GEt_PROD_ELIMINADOS = @"SELECT productos.Producto_ID,
        Codigo,
        productos.Nombre,
        Descripcion,
        Utilidad,
        PrecioCosto AS Costo,
        Rubro_ID,
        CodBarras,
        S.Cantidad AS Stock,
        IdIva,
        PorcentajeX10,
        PorcentajeX20,
        PorcentajeX25,
        PorcentajeX50,
        PorcentajeX100,
        PorcentajeXBulto,
        PrecioXUnidad AS Publico,
        PrecioX10 AS Distribuidor,
        PrecioX20 AS Obrador,
        PrecioX25 AS Lista1,
        PrecioX50 AS Lista2,
        PrecioX100 AS Lista3,
        PrecioXBulto AS Lista4,
        Activo,
        D.Deposito_ID AS Deposito,
        D.Nombre,
        PrecioLista,
        Descuento,
        StockMinimo,Proveedor_ID
        FROM Productos
        LEFT JOIN Stock S ON S.Producto_ID = Productos.Producto_ID
        LEFT JOIN Depositos D ON D.Deposito_ID = S.Deposito_ID
        WHERE Activo = 0
        ORDER BY productos.Producto_ID
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

        private readonly string GetProductos = @" 
         SELECT productos.Producto_ID,Codigo,
            productos.Nombre,Descripcion,Utilidad,PrecioCosto AS Costo, Rubro_ID,CodBarras,S.Cantidad AS Stock,
            IdIva,PorcentajeX10,PorcentajeX20,PorcentajeX25, PorcentajeX50,PorcentajeX100,PorcentajeXBulto,
            PrecioXUnidad AS Publico,
            PrecioX10 AS Distribuidor,
            PrecioX20 AS Obrador,
            PrecioX25 AS Lista1,
            PrecioX50 AS Lista2,
            PrecioX100 AS Lista3,
            PrecioXBulto AS Lista4,
            Activo,D.Deposito_ID AS Deposito,PrecioLista,Descuento,
            StockMinimo,Proveedor_ID
        FROM Productos 
        LEFT JOIN Stock S ON S.Producto_ID = Productos.Producto_ID 
        LEFT JOIN Depositos D ON D.Deposito_ID = S.Deposito_ID 
        WHERE Activo = 1";

     

        private readonly string GET_PORD_CANT = @"
         SELECT * FROM vw_ProductosStock ORDER BY Nombre;
        ";

        private readonly string Delete_Producto = @"
        -- Verifico si el producto existe en presupuestos
        IF EXISTS (
            SELECT 1 
            FROM DetallePresupuesto 
            WHERE Producto_ID = @Producto_ID
        )
        BEGIN
            RAISERROR('No se puede eliminar el producto porque está asociado a presupuestos.', 16, 1);
            RETURN;
        END

        -- Elimino el producto
        UPDATE Productos SET Activo = 0 WHERE Producto_ID = @Producto_ID;";

        private readonly string Get_AllProductos = @"select * from Productos";

        private readonly string Get_Archivos = @"Select Imagen,ExtencionImagen from Productos WHERE Producto_ID = @Producto_ID";

        private readonly string Get_IVA = @"SELECT * FROM IVAS";

        private readonly string Get_Products_Export = @"SELECT Codigo,Nombre,PrecioLista,PrecioCosto,PrecioXUnidad AS Publico,PrecioX10 AS Distribuidor,PrecioX20 AS Obrador
        FROM Productos";

        private readonly string Get_Productos_barras = @"SELECT TOP 1 * FROM Productos P
        INNER JOIN Stock S ON S.Producto_ID = P.Producto_ID
        INNER JOIN Depositos D ON D.Deposito_ID = S.Deposito_ID
        WHERE CodBarras = @CodBarras";


        private readonly string GET_PROD_Codigo = @"
        BEGIN
        SELECT TOP 1 * 
        FROM Productos P
        INNER JOIN Stock S ON S.Producto_ID = P.Producto_ID
        INNER JOIN Depositos D ON D.Deposito_ID = S.Deposito_ID
        WHERE Codigo = @Codigo;
        END";

        private readonly string GET_LISTA = @"
        SELECT
             p.Producto_ID,
             p.Codigo,
             p.Nombre,
             S.Cantidad,
             r.Nombre AS Rubro,
             pr.Nombre AS Proveedor,
             p.PrecioLista,
	         p.PrecioCosto,
	         P.PrecioXUnidad AS Publico,
	         P.PrecioX10 AS Distribuidor,
	         P.PrecioX20 AS Obrador
         FROM Productos p
         LEFT JOIN Rubro r ON r.Rubro_ID = p.Rubro_ID
         LEFT JOIN Proveedores pr ON pr.Proveedor_ID = p.Proveedor_ID
         LEFT JOIN Stock S ON S.Producto_ID = p.Producto_ID
         WHERE p.Activo = 1
           AND (@Proveedor_ID IS NULL OR p.Proveedor_ID = @Proveedor_ID)
           AND (@Rubro_ID IS NULL OR p.Rubro_ID = @Rubro_ID)
           AND (p.Nombre LIKE '%' + @Texto + '%' OR p.Codigo LIKE '%' + @Texto + '%')
         ORDER BY p.Nombre;";

        private readonly string BUSCAR_PROD = @"
        SELECT 
            P.Producto_ID,
            P.Codigo,
            P.Nombre,
            P.Descripcion,
            P.Utilidad,
            P.PrecioCosto AS Costo,
            P.Rubro_ID,
            P.CodBarras,
            S.Cantidad AS Stock,
            P.IdIva,
            P.PorcentajeX10,
            P.PorcentajeX20,
            P.PorcentajeX25,
            P.PorcentajeX50,
            P.PorcentajeX100,
            P.PorcentajeXBulto,
            PrecioXUnidad AS Publico,
            PrecioX10 AS Distribuidor,
            PrecioX20 AS Obrador,
            PrecioX25 AS Lista1,
            PrecioX50 AS Lista2,
            PrecioX100 AS Lista3,
            PrecioXBulto AS Lista4,
            P.Activo,
            D.Deposito_ID AS Deposito,
            P.PrecioLista,
            P.Descuento,
            P.StockMinimo,
            P.Proveedor_ID
        FROM Productos P
        LEFT JOIN Stock S ON S.Producto_ID = P.Producto_ID
        LEFT JOIN Depositos D ON D.Deposito_ID = S.Deposito_ID
        WHERE P.Activo = 1
        AND (
            -- 🔹 Texto corto → buscar rápido por código
            (@TextoCorto = 1 AND P.Codigo LIKE @TextoInicio)

            -- 🔹 Texto largo → buscar por nombre y descripción
         OR (@TextoCorto = 0 AND (
                P.Nombre LIKE @Texto
             OR P.Descripcion LIKE @Texto
         ))
        )
        ORDER BY P.Producto_ID
        OFFSET @Offset ROWS
        FETCH NEXT @PageSize ROWS ONLY;";

        private readonly string CONTAR_PROD_BUSC = @"
         SELECT COUNT(1)
        FROM Productos P
        WHERE P.Activo = 1
        AND (
            (@TextoCorto = 1 AND P.Codigo LIKE @TextoInicio)
         OR (@TextoCorto = 0 AND (
                P.Nombre LIKE @Texto
             OR P.Descripcion LIKE @Texto
         ))
        ); ";

        private readonly string EXPORTE_EXCEL = @"SET NOCOUNT ON;

-- =====================
-- RUBROS
-- =====================
DECLARE @RubrosTable TABLE (ID INT);

IF @Rubros IS NOT NULL
BEGIN
    INSERT INTO @RubrosTable (ID)
    SELECT CAST(x.value('.', 'INT') AS INT)
    FROM (
        SELECT CAST('<r>' + REPLACE(@Rubros, ',', '</r><r>') + '</r>' AS XML)
    ) a(XmlCol)
    CROSS APPLY XmlCol.nodes('/r') x(x);
END

-- =====================
-- PROVEEDORES
-- =====================
DECLARE @ProveedoresTable TABLE (ID INT);

IF @Proveedores IS NOT NULL
BEGIN
    INSERT INTO @ProveedoresTable (ID)
    SELECT CAST(x.value('.', 'INT') AS INT)
    FROM (
        SELECT CAST('<p>' + REPLACE(@Proveedores, ',', '</p><p>') + '</p>' AS XML)
    ) b(XmlCol)
    CROSS APPLY XmlCol.nodes('/p') x(x);
END

-- =====================
-- CONSULTA FINAL
-- =====================
SELECT
    p.Codigo,
    p.Nombre AS Producto,
    prov.RazonSocial AS Proveedor,
    r.Nombre AS Rubro,
    p.PrecioXUnidad AS Publico
FROM Productos p
INNER JOIN Rubro r ON r.Rubro_ID = p.Rubro_ID
LEFT JOIN Proveedores prov ON prov.Proveedor_ID = p.Proveedor_ID
WHERE p.Activo = 1
  AND (
        @Rubros IS NULL
        OR p.Rubro_ID IN (SELECT ID FROM @RubrosTable)
      )
  AND (
        @Proveedores IS NULL
        OR p.Proveedor_ID IN (SELECT ID FROM @ProveedoresTable)
      )
ORDER BY
    r.Nombre,
    p.Nombre;

";

        #endregion
        public int InsertProductos(Productos pr)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Codigo",pr.Codigo),
                new SqlParameter("@Nombre",pr.Nombre),
                new SqlParameter("@Descripcion",pr.Descripcion),
                new SqlParameter("@Activo",pr.Activo),
                new SqlParameter("@Fecha",pr.FechaCreacion),
                new SqlParameter("@PrecioCosto",pr.PrecioCosto),
                new SqlParameter("@Rubro_ID",pr.Rubro_ID),
                new SqlParameter("@Imagen",pr.Imagen),
                new SqlParameter("@CodBarras",pr.CodBarras),
                new SqlParameter("@Utilidad",pr.Utilidad),
                new SqlParameter("@ExtencionImagen",pr.ExtencionImagen),
                new SqlParameter("@Stock",pr.Stock),
                new SqlParameter("@Iva",pr.IdIva),
                new SqlParameter("@PorcentajeX10",pr.PorcentajeX10),
                new SqlParameter("@PorcentajeX20",pr.PorcentajeX20),
                new SqlParameter("@PorcentajeX25",pr.PorcentajeX25),
                new SqlParameter("@PorcentajeX50",pr.PorcentajeX50),
                new SqlParameter("@PorcentajeX100",pr.PorcentajeX100),
                new SqlParameter("@PorcentajeXBulto",pr.PorcentajeXBulto),
                new SqlParameter("@PrecioXUnidad",pr.PrecioXUnidad),
                new SqlParameter("@PrecioX10",pr.PrecioX10),
                new SqlParameter("@PrecioX20",pr.PrecioX20),
                new SqlParameter("@PrecioX25",pr.PrecioX25),
                new SqlParameter("@PrecioX50",pr.PrecioX50),
                new SqlParameter("@PrecioX100",pr.PrecioX100),
                new SqlParameter("@PrecioXBulto",pr.PrecioXBulto),
                new SqlParameter("@Deposito",pr.Deposito),
                new SqlParameter("@Proveedor_ID",pr.Proveedor_ID),
                new SqlParameter("@Descuento",pr.Descuento),
                new SqlParameter("@PrecioLista",pr.PrecioLista),
                new SqlParameter("@StockMinimo",pr.StockMinimo),

            };

            object resultado = acc.ObetenerDatosQuery(Insert_Producto, sp);
            return Convert.ToInt32(resultado);
        }

        public Productos GetProdCodigo(string codifo)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Codigo",codifo)
            };

            DataTable dt = acc.LeerQuery(GET_PROD_Codigo, sp);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Productos
                {
                    Producto_ID = Convert.ToInt32(row["Producto_ID"]),
                    Codigo = row["Codigo"].ToString(),
                    Nombre = row["Nombre"].ToString(),
                    Descripcion = row["Descripcion"].ToString(),
                    Utilidad = Convert.ToDecimal(row["Utilidad"]),
                    PrecioCosto = Convert.ToDecimal(row["PrecioCosto"]),
                    IdIva = Convert.ToInt32(row["IdIva"]),
                    PorcentajeX10 = Convert.ToDecimal(row["PorcentajeX10"]),
                    PorcentajeX20 = Convert.ToDecimal(row["PorcentajeX20"]),
                    PorcentajeX25 = Convert.ToDecimal(row["PorcentajeX25"]),
                    PorcentajeX50 = Convert.ToDecimal(row["PorcentajeX50"]),
                    PorcentajeX100 = Convert.ToDecimal(row["PorcentajeX100"]),
                    PorcentajeXBulto = Convert.ToDecimal(row["PorcentajeXBulto"]),
                    PrecioXUnidad = Convert.ToDecimal(row["PrecioXUnidad"]),
                    PrecioX10 = Convert.ToDecimal(row["PrecioX10"]),
                    PrecioX20 = Convert.ToDecimal(row["PrecioX20"]),
                    PrecioX25 = Convert.ToDecimal(row["PrecioX25"]),
                    PrecioX50 = Convert.ToDecimal(row["PrecioX50"]),
                    PrecioX100 = Convert.ToDecimal(row["PrecioX100"]),
                    PrecioXBulto = Convert.ToDecimal(row["PrecioXBulto"]),
                    Deposito = Convert.ToInt32(row["Deposito_ID"]),
                    Stock = Convert.ToInt32(row["Cantidad"]),
                    PrecioLista = Convert.ToDecimal(row["PrecioLista"])
                };
            }

            return null;
        }
        public DataTable GetProductosExport()
        {
            return acc.LeerQuery(Get_Products_Export);
        }
        public DataTable GetListaPreciosParaExcel(List<int> rubros, List<int> proveedores)
        {

            SqlParameter[] sp =
                {
                    new SqlParameter("@Rubros",
                        rubros.Count == 0 ? DBNull.Value : string.Join(",", rubros)),

                    new SqlParameter("@Proveedores",
                        proveedores.Count == 0 ? DBNull.Value : string.Join(",", proveedores))
                };

            return acc.LeerQuery(EXPORTE_EXCEL,sp);
        }

        public DataTable GetCantProd()
        {
            return acc.LeerQuery(GET_PORD_CANT);
        }
        public void ImportarProductosMasivo(DataTable dt)
        {
            SqlParameter param = new SqlParameter("@Productos", dt);
            param.SqlDbType = SqlDbType.Structured;
            param.TypeName = "ProductosTableType2"; // el TYPE definido en SQL

            SqlParameter[] parametros = new SqlParameter[] { param };

            acc.Escribir("ImportarProductosMasivo", parametros);
        }

        public void AumentarPrecioExcelDuravit(DataTable productos)
        {
            SqlParameter[] sp = 
            {
                new SqlParameter("@Productos",productos)
            };

            acc.Escribir("sp_ActualizarProductosDesdeExcelMasivo", sp);
        }

        public void AumentarPrecioExcelImplas(DataTable productos)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@Productos",productos)
            };

            acc.Escribir("sp_ActualizarProductosDesdeExcelMasivoImplas", sp);
        }

        public void AumentarPrecioExcelNuevos(DataTable productos)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@Productos",productos)
            };

            acc.Escribir("sp_ActualizarProductosDesdeExcelMasivoNuevos", sp);
        }

        public void AjusteStock(int productoId, int depositoId, int ajuste, string observacion)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@Producto_ID",productoId),
                new SqlParameter("@Deposito_ID",depositoId),
                new SqlParameter("@Ajuste",ajuste),
                new SqlParameter("@Observacion",observacion)
            };

            acc.Escribir("AjustarStock", sp);
        }
        public void AumentarListaPrecios(int? proveedorID, int? rubroID, decimal porcentaje)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Proveedor_ID",proveedorID),
                new SqlParameter("@Rubro_ID",rubroID),
                new SqlParameter("@Porcentaje",porcentaje)
            };

            acc.Escribir("sp_AumentarPrecioListaProveedor", sp);
        }
        public void ActualizarPrecioListaProducto(int productoId, decimal precioLista)
        {
            string sql = @"
        UPDATE Productos
        SET 
            PrecioLista = @PrecioLista,
            PrecioCosto = @PrecioLista * (1 - ISNULL(Descuento,0) / 100),

            PrecioXUnidad = (@PrecioLista * (1 - ISNULL(Descuento,0) / 100)) 
                             * (1 + ISNULL(Utilidad,0) / 100),

            PrecioX10 = (@PrecioLista * (1 - ISNULL(Descuento,0) / 100)) 
                         * (1 + ISNULL(PorcentajeX10,0) / 100),

            PrecioX20 = (@PrecioLista * (1 - ISNULL(Descuento,0) / 100)) 
                         * (1 + ISNULL(PorcentajeX20,0) / 100),

            PrecioX25 = (@PrecioLista * (1 - ISNULL(Descuento,0) / 100)) 
                         * (1 + ISNULL(PorcentajeX25,0) / 100),

            PrecioX50 = (@PrecioLista * (1 - ISNULL(Descuento,0) / 100)) 
                         * (1 + ISNULL(PorcentajeX50,0) / 100),

            PrecioX100 = (@PrecioLista * (1 - ISNULL(Descuento,0) / 100)) 
                          * (1 + ISNULL(PorcentajeX100,0) / 100),

            PrecioXBulto = (@PrecioLista * (1 - ISNULL(Descuento,0) / 100)) 
                            * (1 + ISNULL(PorcentajeXBulto,0) / 100)

        WHERE Producto_ID = @Producto_ID;
    ";

            SqlParameter[] sp =
            {
        new SqlParameter("@PrecioLista", precioLista),
        new SqlParameter("@Producto_ID", productoId)
    };

            acc.EscribirQuery(sql, sp);
        }


        public void ImportarStaging(DataTable dt)
        {
            acc.BulkInsert("Productos_Staging", dt);
        }

        public DataTable BuscarProductos(string texto, int pagina, int registrosPorPagina)
        {
            int offset = (pagina - 1) * registrosPorPagina;
            bool textoCorto = texto.Length < 6;

            SqlParameter[] parametros =
            {
                new SqlParameter("@Texto", "%" + texto + "%"),
                new SqlParameter("@TextoInicio", texto + "%"),
                new SqlParameter("@TextoCorto", textoCorto ? 1 : 0),
                new SqlParameter("@Offset", offset),
                new SqlParameter("@PageSize", registrosPorPagina)
            };

            return acc.LeerQuery(BUSCAR_PROD, parametros);
        }

        public int ContarProductosBuscados(string texto)
        {
            bool textoCorto = texto.Length < 6;
            SqlParameter[] parametros =
               {
                    new SqlParameter("@Texto", "%" + texto + "%"),
                    new SqlParameter("@TextoInicio", texto + "%"),
                    new SqlParameter("@TextoCorto", textoCorto ? 1 : 0)
                };

            return Convert.ToInt32(
                acc.ObetenerDatosQuery(CONTAR_PROD_BUSC, parametros));
        }


        public Productos ObtenerProductoPorCodigo(string SKU)
        {
            string sql = @"
                SELECT TOP 1
                    P.Producto_ID,
                    P.Codigo,
                    P.Nombre,
                    IVAS.Porcentaje AS PorcentajeIva,
                    ST.Deposito_ID
                FROM Productos P
                INNER JOIN IVAS ON IVAS.IdIva = P.IdIva
                INNER JOIN Stock ST ON ST.Producto_ID = P.Producto_ID
                WHERE P.Codigo = @codigo
                ORDER BY ST.Deposito_ID
            ";

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@codigo",SKU)
            };


            DataTable dt = acc.LeerQuery(sql, sp);

            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];

            return new Productos
            {
                Producto_ID = Convert.ToInt32(r["Producto_ID"].ToString()),
                PorcentajeIva = Convert.ToDecimal(r["PorcentajeIva"].ToString()),
                Deposito = Convert.ToInt32(r["Deposito_ID"].ToString()),

                Codigo = r["Codigo"].ToString(),
                Nombre = r["Nombre"].ToString(),

            };

        }

        public void EjecutarImportacioFinal()
        {
            acc.Escribir("ImportarProductosDesdeStaging", null);
        }
        public DataTable GetLista(int? proveedorid, int? rubroid, string texto)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Proveedor_ID",(object)proveedorid ?? DBNull.Value),
                new SqlParameter("@Rubro_ID",(object)rubroid ?? DBNull.Value),
                new SqlParameter("@Texto",(object)texto ?? DBNull.Value)
            };

            return acc.LeerQuery(GET_LISTA, sp);
        }
        public Productos BuscarPorBarras(string codbarras)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter(@"CodBarras",codbarras)
            };

            DataTable dt = acc.LeerQuery(Get_Productos_barras, sp);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Productos
                {
                    Producto_ID = Convert.ToInt32(row["Producto_ID"]),
                    Codigo = row["Codigo"].ToString(),
                    Nombre = row["Nombre"].ToString(),
                    Descripcion = row["Descripcion"].ToString(),
                    Utilidad = Convert.ToDecimal(row["Utilidad"]),
                    PrecioCosto = Convert.ToDecimal(row["PrecioCosto"]),
                    IdIva = Convert.ToInt32(row["IdIva"]),
                    PorcentajeX10 = Convert.ToDecimal(row["PorcentajeX10"]),
                    PorcentajeX20 = Convert.ToDecimal(row["PorcentajeX20"]),
                    PorcentajeX25 = Convert.ToDecimal(row["PorcentajeX25"]),
                    PorcentajeX50 = Convert.ToDecimal(row["PorcentajeX50"]),
                    PorcentajeX100 = Convert.ToDecimal(row["PorcentajeX100"]),
                    PorcentajeXBulto = Convert.ToDecimal(row["PorcentajeXBulto"]),
                    PrecioXUnidad = Convert.ToDecimal(row["PrecioXUnidad"]),
                    PrecioX10 = Convert.ToDecimal(row["PrecioX10"]),
                    PrecioX20 = Convert.ToDecimal(row["PrecioX20"]),
                    PrecioX25 = Convert.ToDecimal(row["PrecioX25"]),
                    PrecioX50 = Convert.ToDecimal(row["PrecioX50"]),
                    PrecioX100 = Convert.ToDecimal(row["PrecioX100"]),
                    PrecioXBulto = Convert.ToDecimal(row["PrecioXBulto"]),
                    Deposito = Convert.ToInt32(row["Deposito_ID"]),
                    Stock = Convert.ToInt32(row["Cantidad"])
                };
            }

            return null;
        }
        public bool ExisteCodigo(string codigo)
        {
            bool exists = false;

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Codigo",codigo),
            };

            DataTable result = acc.Leer("ExisteCodigoProd", sp);

            if (result.Rows.Count > 0 && Convert.ToInt32(result.Rows[0][0]) > 0)
            {
                exists = true;
            }

            return exists;
        }

        public bool ExisteNombre(string nombre)
        {
            bool exists = false;

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Nombre",nombre),
            };

            DataTable result = acc.Leer("ExisteNombreProd", sp);

            if (result.Rows.Count > 0 && Convert.ToInt32(result.Rows[0][0]) > 0)
            {
                exists = true;
            }

            return exists;
        }

        public int UpdateProductos(Productos pr, string observacion)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
            new SqlParameter("@Producto_ID", pr.Producto_ID),
            new SqlParameter("@Codigo", pr.Codigo),
            new SqlParameter("@Nombre", pr.Nombre),
            new SqlParameter("@Descripcion", pr.Descripcion),
            new SqlParameter("@Activo", pr.Activo),
            new SqlParameter("@PrecioCosto", pr.PrecioCosto),
            new SqlParameter("@Rubro_ID", pr.Rubro_ID),
            new SqlParameter("@Imagen", pr.Imagen),
            new SqlParameter("@Utilidad", pr.Utilidad),
            new SqlParameter("@CodBarras", pr.CodBarras),
            new SqlParameter("@ExtencionImagen", pr.ExtencionImagen),
            new SqlParameter("@Iva", pr.IdIva),
            new SqlParameter("@PorcentajeX10", pr.PorcentajeX10),
            new SqlParameter("@PorcentajeX20", pr.PorcentajeX20),
            new SqlParameter("@PorcentajeX25", pr.PorcentajeX25),
            new SqlParameter("@PorcentajeX50", pr.PorcentajeX50),
            new SqlParameter("@PorcentajeX100", pr.PorcentajeX100),
            new SqlParameter("@PorcentajeXBulto", pr.PorcentajeXBulto),
            new SqlParameter("@PrecioX10", pr.PrecioX10),
            new SqlParameter("@PrecioX20", pr.PrecioX20),
            new SqlParameter("@PrecioX25", pr.PrecioX25),
            new SqlParameter("@PrecioX50", pr.PrecioX50),
            new SqlParameter("@PrecioX100", pr.PrecioX100),
            new SqlParameter("@PrecioXBulto", pr.PrecioXBulto),
            new SqlParameter("@PrecioXUnidad", pr.PrecioXUnidad),
            new SqlParameter("@Deposito", pr.Deposito),
            new SqlParameter("@NuevoStock", pr.Stock),
            new SqlParameter("@Proveedor_ID",pr.Proveedor_ID),
            new SqlParameter("@Descuento",pr.Descuento),
            new SqlParameter("@PrecioLista",pr.PrecioLista),
            new SqlParameter("@StockMinimo",pr.StockMinimo),
            new SqlParameter("@Observacion", observacion)
            };

            return acc.EscribirQuery(UPDATE_PROD, sp);
        }

        public int EliminarProducto(int ProductoID)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Producto_ID", ProductoID)
            };

            return acc.EscribirQuery(Delete_Producto, sp);
        }
        public int ObtenerTotalProductos()
        {
            string query = "SELECT COUNT(1) FROM Productos WHERE Activo = 1";
            return Convert.ToInt32(acc.ObetenerDatosQuery(query));
        }

        public DataTable ObtenerProductosPaginados(int pagina, int registrosPorPagina)
        {
            int offset = (pagina - 1) * registrosPorPagina;

            SqlParameter[] parametros =
            {
                new SqlParameter("@Offset", offset),
                new SqlParameter("@PageSize", registrosPorPagina)
            };

            return acc.LeerQuery(GetProductosPaginados, parametros);
        }
        public DataTable ObtenerProductosEliminados(int pagina, int registrosPorPagina)
        {
            int offset = (pagina - 1) * registrosPorPagina;

            SqlParameter[] parametros =
            {
                new SqlParameter("@Offset", offset),
                new SqlParameter("@PageSize", registrosPorPagina)
            };

            return acc.LeerQuery(GEt_PROD_ELIMINADOS, parametros);
        }
        public DataTable GetIvas()
        {
            return acc.LeerQuery(Get_IVA);
        }

        public DataTable GetAllProductos()
        {
            return acc.LeerQuery(Get_AllProductos);
        }

        public DataTable GetProductosActivos()
        {
            return acc.LeerQuery(GetProductos);
        }

        public DataTable GetArchivos(int Producto_ID)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Producto_ID",Producto_ID)
            };

            return acc.LeerQuery(Get_Archivos, sp);
        }

    }
}