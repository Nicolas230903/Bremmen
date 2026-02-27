using BE.NET8.PlantillasPDF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI.NET8.EditorPDF
{
    public static class TableFieldCatalog
    {
        public static List<TableColumn> GetStandardFields()
        {
            return new List<TableColumn>
        {
            new TableColumn { Key="Producto_ID", Title="ID Prod.", Width=70 },
            new TableColumn { Key="Codigo", Title="Código", Width=70 },
            new TableColumn { Key="Nombre", Title="Nombre", Width=140 },
            new TableColumn { Key="Descripcion", Title="Descripción", Width=200 },
            new TableColumn { Key="Categoria", Title="Categoría", Width=120 },

            // --- DETALLE ---
            new TableColumn { Key="Cantidad", Title="Cant.", Width=50 },
            new TableColumn { Key="PrecioUnitario", Title="Precio Unit.", Width=80 },
            new TableColumn { Key="IvaPorcentaje", Title="IVA %", Width=40 },
            new TableColumn { Key="IvaImporte", Title="IVA $", Width=60 },

            new TableColumn { Key="DescuentoPorc", Title="Desc. %", Width=50 },
            new TableColumn { Key="DescuentoImporte", Title="Desc. $", Width=60 },

            new TableColumn { Key="Total", Title="Total", Width=80 },

            // --- CAMPOS CALCULADOS ---
            new TableColumn { Key="Subtotal", Title="Subtotal", Width=80 }
        };
        }
    }
}
