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
    public class TableBlock : BaseBlock
    {
        [JsonProperty] public List<TableColumn> Columns { get; set; } = new();
        [JsonProperty] public string HeaderBackground { get; set; } = "#EAEAEA";
        [JsonProperty] public string BorderColor { get; set; } = "#000000";
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class TableColumn
    {
        [JsonProperty] public string Key { get; set; }
        [JsonProperty] public string Title { get; set; }
        [JsonProperty] public bool Visible { get; set; } = true;
        [JsonProperty] public int Order { get; set; }
        [JsonProperty] public float Width { get; set; } = 100;
        [JsonProperty] public string Align { get; set; } = "Left";

    }
}
