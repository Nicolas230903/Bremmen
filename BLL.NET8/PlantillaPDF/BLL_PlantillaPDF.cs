//using BE;
//using BE.NET8.PlantillasPDF;
//using DAL.PlantillasPDF;
//using Newtonsoft.Json;
//using Newtonsoft.Json.Linq;
//using Servicio.PDF;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace BLL.PlantillaPDF
//{
//    public class BLL_PlantillaPDF
//    {
//        MP_PlantillaPDF dal = new MP_PlantillaPDF();

//        public TemplateModel ObtenerPlantillaPresupuesto(string nombre)
//        {
//            string json = dal.ObtenerPlantillaActiva(nombre);
//            return TemplateManager.FromJson(json);
//        }

//        public void GuardarPlantillaPresupuesto(string nombre,string tipo, TemplateModel plantilla,string ruta)
//        {
//            string json = TemplateManager.ToJson(plantilla);
//            dal.GuardarNuevaPlantilla(nombre,tipo, json,ruta);
//        }
//    }
//}
