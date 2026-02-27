using BE.NET8.PlantillasPDF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.PlantillasPDF
{
    public class PlantillasPDF
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string TipoDocumento { get; set; }
        public string RutaPlantilla { get; set; }
    }
}
