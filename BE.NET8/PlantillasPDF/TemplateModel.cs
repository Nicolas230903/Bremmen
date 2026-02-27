using BE.PlantillasPDF;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.NET8.PlantillasPDF
{
        [JsonObject(MemberSerialization.OptIn)]
        public class TemplateModel
        {
        [JsonProperty] public string TemplateName { get; set; }

        // "A4", "Ticket80", "Ticket58"
        [JsonProperty] public string PageSize { get; set; } = "A4";

        // Tamaño en puntos (guardado en JSON)
        [JsonProperty] public float PageWidth { get; set; } = 595;  // A4 width
        [JsonProperty] public float PageHeight { get; set; } = 842; // A4 height

        // Indica que la altura es continua (tickets)
        [JsonProperty] public bool Continuous { get; set; } = false;

        [JsonProperty] public List<BaseBlock> Blocks { get; set; } = new();
    }
}
