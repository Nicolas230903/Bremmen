using DAL.Mapers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OfficeOpenXml;
using System.IO;
using LicenseContext = OfficeOpenXml.LicenseContext;
using System.Data;

namespace Servicio
{
    public class PrecioService
    {
        MP_Productos ProductoRepository = new MP_Productos();
        public int ImportarPreciosDesdeExcelDuravit(string rutaExcel)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Codigo", typeof(string));
            dt.Columns.Add("Precio", typeof(decimal));

            using (var package = new ExcelPackage(new FileInfo(rutaExcel)))
            {
                foreach (var sheet in package.Workbook.Worksheets)
                {
                    for (int row = 7; row <= sheet.Dimension.End.Row; row++)
                    {
                        // Producto izquierda (B / E)
                        ProcesarProducto(
                            sheet.Cells[row, 2].Text,
                            sheet.Cells[row, 5].Text,
                            dt
                        );

                        // Producto derecha (G / J)
                        ProcesarProducto(
                            sheet.Cells[row, 7].Text,
                            sheet.Cells[row, 10].Text,
                            dt
                        );
                    }
                }
            }

            int cantProdImp = dt.Rows.Count;
            // 🔥 UNA SOLA LLAMADA A SQL
            ProductoRepository.AumentarPrecioExcelDuravit(dt);

            return cantProdImp;
        }

        public int ImportarPreciosDesdeExcelImplas(string rutaExcel)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Codigo", typeof(string));
            dt.Columns.Add("Precio", typeof(decimal));

            using (var package = new ExcelPackage(new FileInfo(rutaExcel)))
            {
                foreach (var sheet in package.Workbook.Worksheets)
                {
                    for (int row = 7; row <= sheet.Dimension.End.Row; row++)
                    {
                        // Producto izquierda (B / E)
                        ProcesarProductoImplas(
                            sheet.Cells[row, 1].Text,
                            sheet.Cells[row, 5].Text,
                            dt
                        );

                        // Producto derecha (G / J)
                        ProcesarProductoImplas(
                            sheet.Cells[row, 6].Text,
                            sheet.Cells[row, 10].Text,
                            dt
                        );

                        ProcesarProductoImplas(
                            sheet.Cells[row, 11].Text,
                            sheet.Cells[row, 15].Text,
                            dt
                        );
                    }
                }
            }

            int cantProdImp = dt.Rows.Count;
            // 🔥 UNA SOLA LLAMADA A SQL
            ProductoRepository.AumentarPrecioExcelImplas(dt);

            return cantProdImp;
        }

        public static string ObtenerCodigoValido(string codProd, string nombre)
        {
            if (string.IsNullOrWhiteSpace(codProd) || string.IsNullOrWhiteSpace(nombre))
                return null;

            if (codProd.Length <= 4)
                return null;

            // Quitar las 4 letras
            string numeroCorto = codProd.Substring(4);

            // Tomar el número inicial del nombre
            int espacio = nombre.IndexOf(' ');
            if (espacio <= 0)
                return null;

            string numeroLargo = nombre.Substring(0, espacio);

            // Validación final
            return numeroLargo.EndsWith(numeroCorto)
                ? numeroLargo
                : null;
        }


        public void ImportarDesdeExcel(string rutaExcel)
        {
            
            DataTable tabla = LeerExcelProductos(rutaExcel);

            if (tabla.Rows.Count == 0)
                throw new Exception("No hay productos válidos para importar.");

            ProductoRepository.AumentarPrecioExcelNuevos(tabla);
        }
        public static DataTable LeerExcelProductos(string rutaExcel)
        {
            var tabla = CrearTablaProductos();

            using var package = new ExcelPackage(new FileInfo(rutaExcel));
            var ws = package.Workbook.Worksheets[0];

            int filaInicio = 2; // encabezado en fila 1
            int filaFin = ws.Dimension.End.Row;

            for (int row = filaInicio; row <= filaFin; row++)
            {
                string proveedor = ws.Cells[row, 6].Text.Trim();

                string codProd = ws.Cells[row, 20].Text.Trim();
                string nombre = ws.Cells[row, 3].Text.Trim();

                if (!decimal.TryParse(ws.Cells[row, 7].Text, out decimal stock))
                    continue;

                if (!decimal.TryParse(ws.Cells[row, 8].Text, out decimal stockmin))
                    continue;

                decimal precio;
                if (!decimal.TryParse(
                        ws.Cells[row, 22].Text,
                        NumberStyles.Any,
                        CultureInfo.GetCultureInfo("es-AR"),
                        out precio))
                {
                    continue;
                }

                //string codigoValido = ObtenerCodigoValido(codProd, nombre);

                if (codProd == null)
                    continue;

                tabla.Rows.Add(codProd, precio,stockmin,stock);
            }


            return tabla;
        }
        private static DataTable CrearTablaProductos()
        {
            var table = new DataTable();
            table.Columns.Add("Codigo", typeof(string));
            table.Columns.Add("Precio", typeof(decimal));
            table.Columns.Add("stockMin", typeof(decimal));
            table.Columns.Add("cantidad", typeof(decimal));
            return table;
        }


        private void ProcesarProducto(
     string codigoTexto,
     string precioTexto,
     DataTable dt)
        {
            if (string.IsNullOrWhiteSpace(codigoTexto))
                return;

            if (!TryObtenerPrecio(precioTexto, out decimal precio))
                return; // 👈 si NO es número, NO agrega la fila

            string codigo = codigoTexto.Trim();

            dt.Rows.Add(codigo, precio);
        }

        private void ProcesarProductoImplas(
      string codigoTexto,
      string precioTexto,
      DataTable dt)
        {
            if (string.IsNullOrWhiteSpace(codigoTexto))
                return;

            if (!TryObtenerPrecio(precioTexto, out decimal precio))
                return; // 👈 si NO es número, NO agrega la fila

            string codigo = "IM" + codigoTexto.Trim();

            dt.Rows.Add(codigo, precio);
        }


        private bool TryObtenerPrecio(string texto, out decimal precio)
        {
            precio = 0;

            if (string.IsNullOrWhiteSpace(texto))
                return false;

            string limpio = texto
                .Replace("$", "")
                .Replace(".", "")
                .Replace(",", ".");

            return decimal.TryParse(
                limpio,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out precio
            );
        }

        private decimal LimpiarPrecio(string valor)
        {
            valor = valor.Replace("$", "")
                         .Replace(".", "")
                         .Replace(",", ".");
            return decimal.Parse(
                valor,
                System.Globalization.CultureInfo.InvariantCulture
            );
        }


    }
}
