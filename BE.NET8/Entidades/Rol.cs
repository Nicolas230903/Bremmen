using System;

namespace BE
{
    public class Rol
    {
        private int idRol;

        public int IdRol
        {
            get { return idRol; }
            set { idRol = value; }
        }
        private string descripcion;

        public string Descripcion
        {
            get { return descripcion; }
            set { descripcion = value; }
        }
        private DateTime fechaRegistro;

        public DateTime FechaRegistro
        {
            get { return fechaRegistro; }
            set { fechaRegistro = value; }
        }

    }
}
