using BE;
using DAL.Mapers;
using System.Data;

namespace BLL.Negocio
{
    public class BLL_Clientes
    {
        MP_Clientes obj = new MP_Clientes();

        public int InsertClientes(Clientes cl)
        {
            return obj.InsertCliente(cl);
        }

        public DataTable GetClientesTicket()
        {
            return obj.GetClientesTicket();
        }
        public bool ExisteCodigo(string codigo)
        {
            return obj.ExisteCodigo(codigo);
        }

        public bool ExisteCodigoMinorista(string codigo)
        {
            return obj.ExisteCodigoMinorista(codigo);
        }


        public bool ExisteDNI(string dni)
        {
            return obj.ExisteDNI(dni);
        }

        public bool ExisteDNIMinorista(string dni)
        {
            return obj.ExisteDNIMinorista(dni);
        }
        public bool ExisteCorreo(string correo)
        {
            return obj.ExisteCorreo(correo);
        }
        public bool ExisteCorreoMinorista(string correo)
        {
            return obj.ExisteCorreoMinorista(correo);
        }

        public int ModificarClientes(Clientes cl)
        {
            return obj.ModificarCliente(cl);
        }



        public DataTable GetClientesActivos()
        {
            return obj.GetClientesActivos();
        }

        public int EliminarCliente(bool activo, int clienteID)
        {
            return obj.EliminarCliente(activo, clienteID);
        }

        public DataTable GetAllClientes()
        {
            return obj.GetAllClientes();
        }

        public DataTable GetClientesMinoristas()
        {
            return obj.GetClientesMinoristas();
        }

        public DataTable GetClientesMinoristasActivos()
        {
            return obj.GetClientesMinoristasActivos();
        }
    }
}
