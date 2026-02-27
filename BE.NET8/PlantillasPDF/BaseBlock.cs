using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.NET8.PlantillasPDF
{
    [JsonObject(MemberSerialization.OptIn)]
    public class BaseBlock
    {
        [JsonProperty] public string Id { get; set; }
        [JsonProperty] public string Type { get; set; }
        [JsonProperty] public float X { get; set; }
        [JsonProperty] public float Y { get; set; }
        [JsonProperty] public float Width { get; set; }
        [JsonProperty] public float Height { get; set; }
        [JsonProperty]public bool FlowBelowTable { get; set; } = false;
    }


}
