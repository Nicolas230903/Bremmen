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
    public class ImageBlock : BaseBlock
    {
        [JsonProperty] public string ImagePath { get; set; } = "";
        [JsonProperty] public bool KeepAspectRatio { get; set; } = true;
    }
}
