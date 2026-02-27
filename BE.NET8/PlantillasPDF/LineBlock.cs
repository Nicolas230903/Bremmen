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
    public class LineBlock : BaseBlock
    {
        [JsonProperty] public float Thickness { get; set; } = 1;
        [JsonProperty] public string Color { get; set; } = "#000000";
        [JsonProperty] public bool Horizontal { get; set; } = true;
    }
}
