using BE;
using DAL.Mapers;
using System.Data;

namespace BLL.Negocio
{
    public class BLL_Usuarios
    {

        MP_Usuarios obj = new MP_Usuarios();

        public DataTable InicioSession(Usuarios us)
        {
            return obj.InicioSession(us);
        }

        public DataTable GetRoles()
        {
            return obj.GetRoles();
        }

        public int InsertUsuarios(Usuarios us)
        {
            return obj.InsertUsuario(us);
        }

        public bool ExisteUsuario(string username)
        {
            return obj.ExisteUsuario(username);
        }

        public DataTable GetUsuarios()
        {
            return obj.GetUsuarios();
        }

        public int ModificarUsuarios(Usuarios us)
        {
            return obj.ModificarUsuarios(us);
        }
    }
}
