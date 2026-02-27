//using OpenAI.Managers;
//using OpenAI.ObjectModels.RequestModels;
//using OpenAI.ObjectModels;
//using Newtonsoft.Json;
//using BE.Entidades;
//using BE.IA;
//using OpenAI.Chat;
//using System.Collections.Generic;
//using System.Threading.Tasks;

//namespace BLL.IA
//{
//    public class StockIAService
//    {
//        private readonly OpenAIService _openAI;

//        public StockIAService(string apiKey)
//        {
//            _openAI = new OpenAIService(new OpenAI.ObjectModels.OpenAIOptions
//            {
//                ApiKey = apiKey
//            });
//        }

//        public async Task<List<StockIAResultado>> AnalizarStock(List<StockIARequest> productos)
//        {
//            string jsonProductos = JsonConvert.SerializeObject(productos);

//            var prompt =
//            "Sos un analista experto en reposición de stock. " +
//            "Analizá los productos y devolveme un JSON con: " +
//            "ProductoID, Riesgo (bajo/medio/alto), CantidadSugerida y Motivo. " +
//            "Datos: " + jsonProductos;

//            var response = await _openAI.ChatCompletion.CreateCompletion(new ChatCompletionCreateRequest
//            {
//                Model = Models.Gpt_4_1_Mini,
//                Messages = new List<ChatMessage>
//                {
//                    ChatMessage.FromUser(prompt)
//                }
//            });

//            string contenido = response.Choices.First().Message.Content;

//            return JsonConvert.DeserializeObject<List<StockIAResultado>>(contenido);
//        }
//    }
//}
