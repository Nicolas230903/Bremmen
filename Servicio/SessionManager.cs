using BE;
using DAL;
using DAL.Mapers;
using System;
using System.Threading.Tasks;

namespace Service
{
    public class SessionManager
    {
        private static object _lock = new Object();
        private static SessionManager _session;
        public bool SesionIniciada { get; private set; }

        public static int CajaAcutalID ;

        public static decimal SaldoCajaActual;

        public static Usuarios _usu;
        public Usuarios Usuario { get; set; }
        public DateTime FechaInicio { get; set; }

        public static SessionManager Conect(string loginName)
        {
            lock (_lock)
            {
                if (_session == null)
                {
                    MP_Usuarios pers = new MP_Usuarios();
                    Usuarios usuario = pers.ObtenerUsuarioLoginName(loginName);
                    if (usuario != null)
                    {
                        _session = new SessionManager
                        {
                            Usuario = usuario,
                            FechaInicio = DateTime.Now,
                            SesionIniciada = true
                        };
                        _usu = usuario; // Asignar el usuario a _usu si es necesario

                        try
                        {
                            Acceso acceso = new Acceso();
                            acceso.EjecutarLiquidacionAutomatica();
                        }
                        catch (Exception)
                        {

                            throw;
                        }

                    }
                }
            }

            return _session;
        }

        public static Usuarios getPerfil()
        {
            return _usu;
        }

        public static void Logout()
        {
            lock (_lock)
            {
                if (_session != null)
                {
                    _session = null;
                }
                else
                {
                    throw new Exception("Sesión no iniciada");
                }
            }
        }
    }
}
