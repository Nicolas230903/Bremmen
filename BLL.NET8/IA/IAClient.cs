//using OpenAI;
//using System;
//using System.Collections.Generic;
//using System.Configuration;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace BLL.IA
//{
//    public class IAClient
//    {
//        public static OpenAIClient Create()
//        {
//            string apiKey = ConfigurationManager.AppSettings["OpenAIKey"];

//            if (string.IsNullOrEmpty(apiKey))
//                throw new Exception("No se encontró la API Key en Settings.");

//            return new OpenAIClient(apiKey);
//        }
//    }
//}
