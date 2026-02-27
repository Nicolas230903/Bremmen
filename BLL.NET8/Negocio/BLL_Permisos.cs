using BE;
using DAL.Mapers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Negocio
{
 
   public class BLL_Permisos
   {
      private readonly MP_Permiso mpPermiso = new MP_Permiso();

        public DataTable ObtenerPermisosPorUsuario(int userId)
        {
                // Llama al método de la DAL y devuelve el resultado
                return mpPermiso.ObtenerPermisosPorUsuario(userId);
        }
   }
}



