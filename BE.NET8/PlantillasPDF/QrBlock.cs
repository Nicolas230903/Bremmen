using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.NET8.PlantillasPDF
{

    [JsonObject(MemberSerialization.OptIn)]
    public class QrBlock:BaseBlock
    {
        [JsonProperty] public string Value { get; set; } 
    }
}
