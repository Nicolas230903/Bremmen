using BE;
using DAL.Mapers;
using System.Data;
using System.Security.Policy;
using ClosedXML.Excel;
using System;

namespace BLL.Negocio
{
    public class BLL_Productos
    {
        MP_Productos obj = new MP_Productos();

        public int InsertProductos(Productos pr)
        {
            return obj.InsertProductos(pr);
        }

        public void ImportarDesdeExcel(string rutaExcel)
        {
            DataTable dt = LeerExcel(rutaExcel);
            obj.ImportarProductosMasivo(dt);
        }

        public void AjusteStock(int productoId, int depositoId, int ajuste, string observacion)
        {
            obj.AjusteStock(productoId,depositoId,ajuste,observacion);
        }

        public void ImportarProductos(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0)
                throw new Exception("El archvio no contiene datos");

            obj.ImportarStaging(dt);
            obj.EjecutarImportacioFinal();
        }

        public DataTable BuscarProductos(string texto, int pagina, int registrosPorPagina)
        {
            return obj.BuscarProductos(texto,pagina,registrosPorPagina);
        }

        public int ContarProductosBuscados(string texto)
        {
            return obj.ContarProductosBuscados(texto);
        }
        public void ActualizarListaPrecios(int? proveedorId,int? rubroid, decimal porcentaje)
        {
            obj.AumentarListaPrecios(proveedorId, rubroid, porcentaje);
        }

        public DataTable GetLista(int? proveedor,int? rubro, string texto)
        {
            return obj.GetLista(proveedor,rubro,texto);
        }
        public Productos GetProdCodigo(string codigo)
        {
            return obj.GetProdCodigo(codigo);
        }


        public DataTable GetListaPreciosParaExcel(List<int> rubros, List<int> proveedores)
        {
            return obj.GetListaPreciosParaExcel(rubros, proveedores);
        }
        public void ActualizarPrecioListaProducto(int productoID, decimal preciolista)
        {
            obj.ActualizarPrecioListaProducto(productoID, preciolista);
        }
        public void ExportarAExcel(DataTable dt , string rutaArchivo)
        {
            using(var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("ListaPrecios");

                ws.Cell(1, 1).InsertTable(dt, "Productos", true);

                ws.Columns().AdjustToContents();
                ws.Row(1).Style.Font.Bold = true;

                wb.SaveAs(rutaArchivo);
            }
        }

        public DataTable GetProductsExport()
        {
            return obj.GetProductosExport();
        }

        public DataTable GetProdCant()
        {
            return obj.GetCantProd();
        }

        public Productos BuscarPorBarras(string codigo)
        {
            return obj.BuscarPorBarras(codigo);
        }
        public DataTable LeerExcel(string rutaArchivo)
        {
            var dt = new DataTable();

            dt.Columns.Add("Codigo", typeof(string));
            dt.Columns.Add("Nombre", typeof(string));
            dt.Columns.Add("Descripcion", typeof(string));
            dt.Columns.Add("Activo", typeof(bool));            // se setea a 1 siempre
            dt.Columns.Add("PrecioCosto", typeof(decimal));
            dt.Columns.Add("Rubro_ID", typeof(int));
            dt.Columns.Add("CodBarras", typeof(string));
            dt.Columns.Add("IdIva", typeof(int));
            dt.Columns.Add("Deposito_ID", typeof(int));
            dt.Columns.Add("Stock", typeof(int));
            dt.Columns.Add("PrecioXUnidad", typeof(decimal));
            dt.Columns.Add("PrecioX10", typeof(decimal));
            dt.Columns.Add("PrecioX20", typeof(decimal));
            dt.Columns.Add("PrecioX25", typeof(decimal));
            dt.Columns.Add("PrecioX50", typeof(decimal));
            dt.Columns.Add("PrecioX100", typeof(decimal));
            dt.Columns.Add("PrecioXBulto", typeof(decimal));
            dt.Columns.Add("PorcentajeX10", typeof(decimal));
            dt.Columns.Add("PorcentajeX20", typeof(decimal));
            dt.Columns.Add("PorcentajeX25", typeof(decimal));
            dt.Columns.Add("PorcentajeX50", typeof(decimal));
            dt.Columns.Add("PorcentajeX100", typeof(decimal));
            dt.Columns.Add("PorcentajeXBulto", typeof(decimal));
            dt.Columns.Add("Utilidad", typeof(decimal));
            dt.Columns.Add("Imagen", typeof(byte[]));
            dt.Columns.Add("ExtencionImagen", typeof(string));

            using (var workbook = new XLWorkbook(rutaArchivo))
            {
                var hoja = workbook.Worksheet(1);

                bool primerFila = true;
                foreach (var fila in hoja.RowsUsed())
                {
                    if (primerFila)
                    {
                        primerFila = false;
                        continue;
                    }
                        
                    var row = dt.NewRow();
                    // 🔹 Orden del Excel (17 columnas)
                    row["Codigo"] = fila.Cell(1).GetString().Trim();
                    row["Nombre"] = fila.Cell(2).GetString().Trim();
                    row["Descripcion"] = fila.Cell(3).GetString().Trim();
                    row["Activo"] = true;               // SIEMPRE 1
                    row["PrecioCosto"] = fila.Cell(4).GetValue<decimal>();
                    row["Rubro_ID"] = fila.Cell(5).GetValue<int>();
                    row["CodBarras"] = fila.Cell(6).GetString().Trim();
                    row["IdIva"] = fila.Cell(7).GetValue<int>();
                    row["Deposito_ID"] = fila.Cell(8).GetValue<int>();
                    row["Stock"] = fila.Cell(9).GetValue<int>();
                    row["PrecioXUnidad"] = fila.Cell(10).GetValue<decimal>();
                    row["PrecioX10"] = fila.Cell(11).GetValue<decimal>();
                    row["PrecioX20"] = fila.Cell(12).GetValue<decimal>();
                    row["PrecioX25"] = fila.Cell(13).GetValue<decimal>();
                    row["PrecioX50"] = fila.Cell(14).GetValue<decimal>();
                    row["PrecioX100"] = fila.Cell(15).GetValue<decimal>();
                    row["PrecioXBulto"] = fila.Cell(16).GetValue<decimal>(); // si tu Excel tiene 16 columnas


                    // 🔹 Inicializamos columnas calculadas
                    row["PorcentajeX10"] = 0m;
                    row["PorcentajeX20"] = 0m;
                    row["PorcentajeX25"] = 0m;
                    row["PorcentajeX50"] = 0m;
                    row["PorcentajeX100"] = 0m;
                    row["PorcentajeXBulto"] = 0m;
                    row["Utilidad"] = 0m;
                    row["Imagen"] = new byte[0];
                    row["ExtencionImagen"] = "";

                    dt.Rows.Add(row);
                }
            }

            // 🔹 Recalcular precios en base a costo, porcentajes, utilidad e IVA
            foreach (DataRow row in dt.Rows)
            {
                decimal precioCosto = row.Field<decimal>("PrecioCosto");
                
                int idIva = row.Field<int>("IdIva");

                // IVA real según tu tabla
                decimal ivaPorcentaje = 0m;
                bool precioIncluyeIVA = false;
                switch (idIva)
                {
                    case 0:  // Sin IVA
                        ivaPorcentaje = 0m;
                        precioIncluyeIVA = true;
                        break;

                    case 1:  // +21%
                        ivaPorcentaje = 0.21m;
                        precioIncluyeIVA = false;
                        break;

                    case 2:  // +11%
                        ivaPorcentaje = 0.11m;
                        precioIncluyeIVA = false;
                        break;

                    case 3:  // +10,5%
                        ivaPorcentaje = 0.105m;
                        precioIncluyeIVA = false;
                        break;

                    case 4:  // 21% incluido
                        ivaPorcentaje = 0.21m;
                        precioIncluyeIVA = true;
                        break;

                    case 5:  // 10,5% incluido
                        ivaPorcentaje = 0.105m;
                        precioIncluyeIVA = true;
                        break;
                }

                decimal multIVA = 1 + ivaPorcentaje;

                decimal CalcPorcentaje(string colPrecio)
                {
                    if (!dt.Columns.Contains(colPrecio)) return 0;

                    decimal precioFinal = row.Field<decimal>(colPrecio);
                    if (precioFinal <= 0 || precioCosto <= 0) return 0;

                    decimal sinIVA = precioIncluyeIVA
                        ? precioFinal / multIVA   
                        : precioFinal;          

                    decimal porc = ((sinIVA - precioCosto) / precioCosto) * 100m;

                    return Math.Round(porc, 2);
                }

                row["PorcentajeX10"] = CalcPorcentaje("PrecioX10");
                row["PorcentajeX20"] = CalcPorcentaje("PrecioX20");
                row["PorcentajeX25"] = CalcPorcentaje("PrecioX25");
                row["PorcentajeX50"] = CalcPorcentaje("PrecioX50");
                row["PorcentajeX100"] = CalcPorcentaje("PrecioX100");
                row["PorcentajeXBulto"] = CalcPorcentaje("PrecioXBulto");

                if (dt.Columns.Contains("PrecioXUnidad"))
                    row["Utilidad"] = CalcPorcentaje("PrecioXUnidad");
                else
                    row["Utilidad"] = 0;
            }

            return dt;
        }

        public int UpdateProductos(Productos pr, string obs)
        {
            return obj.UpdateProductos(pr, obs);
        }

        public bool ExisteCodigo(string codigo)
        {
            return obj.ExisteCodigo(codigo);
        }

        public bool ExisteNombre(string nombre)
        {
            return obj.ExisteNombre(nombre);
        }

        public int EliminarProductos(int Producto_ID)
        {
            return obj.EliminarProducto(Producto_ID);
        }

        public DataTable ObtenerProductosPaginados(int pagina, int registrosPorPagina)
        {
            return obj.ObtenerProductosPaginados(pagina, registrosPorPagina);
        }

        public DataTable ObtenerProductosEliminados(int pagina, int registrosPorPagina)
        {
            return obj.ObtenerProductosEliminados(pagina, registrosPorPagina);
        }

        public int ObtenerTotalProductos()
        {
            return obj.ObtenerTotalProductos();
        }
        public DataTable GetAllProductos()
        {
            return obj.GetAllProductos();
        }
        public DataTable GetArchivos(int Productos_ID)
        {
            return obj.GetArchivos(Productos_ID);
        }
        public DataTable GetProdcutosActivos()
        {
            return obj.GetProductosActivos();
        }

        public DataTable GetIva()
        {
            return obj.GetIvas();
        }

        //public bool ProductosMayorA10k()
        //{
        //    return obj.ProductosMayorA10K();
        //}

        //public bool ProductosElectronica()
        //{
        //    return obj.ProductosElectronica();
        //}

        //public bool TraerProductos()
        //{
        //    return obj.Productos();
        //}
    }
}
