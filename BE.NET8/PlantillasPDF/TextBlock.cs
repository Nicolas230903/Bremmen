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
    public class TextBlock : BaseBlock
    {
        [JsonProperty] public string Text { get; set; }
        [JsonProperty] public int FontSize { get; set; } = 12;
        [JsonProperty] public string FontFamily { get; set; } = "Arial";
        [JsonProperty] public string Color { get; set; } = "#000000";
        [JsonProperty] public bool Bold { get; set; } = false;
        [JsonProperty] public bool Italic { get; set; } = false;
        [JsonProperty] public string Align { get; set; } = "Left";
    }
}
