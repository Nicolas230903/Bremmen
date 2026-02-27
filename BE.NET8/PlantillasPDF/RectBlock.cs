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
    public class RectBlock : BaseBlock
    {
        [JsonProperty] public string BorderColor { get; set; } = "#000000";
        [JsonProperty] public float BorderWidth { get; set; } = 1;
        [JsonProperty] public string FillColor { get; set; } = null;
    }
}
