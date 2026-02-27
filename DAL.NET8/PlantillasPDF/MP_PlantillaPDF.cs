using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.PlantillasPDF
{
    public class MP_PlantillaPDF
    {
        private readonly Acceso acc = new Acceso();


        private readonly string SQL_GET_ACTIVA = @"
        SELECT TOP 1 * 
        FROM PlantillasPDF 
        WHERE TipoDocumento = @tipo AND Activa = 1";

        private readonly string SQL_GUARDAR = @"

        -- Desactivar las demás
        DELETE FROM PlantillasPDF
        WHERE TipoDocumento = @tipo;

        INSERT INTO PlantillasPDF (Nombre, TipoDocumento, JsonPlantilla,RutaPlantilla, Activa)
        VALUES (@nombre, @tipo, @json,@ruta, 1);    
    ";

        public string ObtenerPlantillaActiva(string tipoDocumento)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@tipo",tipoDocumento)
            };

            DataTable dt = acc.LeerQuery(SQL_GET_ACTIVA, sp);

            if (dt.Rows.Count == 0)
                return "{}";

            return dt.Rows[0]["JsonPlantilla"].ToString();
        }

        public void GuardarNuevaPlantilla(string nombre, string tipoDocumento, string json,string ruta)
        {
            SqlParameter[] sp =
            {
            new SqlParameter("@nombre", nombre),
            new SqlParameter("@tipo", tipoDocumento),
            new SqlParameter("@json", json),
            new SqlParameter("@ruta", ruta)
        };

            acc.EscribirQuery(SQL_GUARDAR, sp);
        }
    }
}
