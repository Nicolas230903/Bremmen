namespace BE
{
    public class Usuarios
    {
        private int userID;

        public int UserID
        {
            get { return userID; }
            set { userID = value; }
        }
        private string userName;

        public string UserName
        {
            get { return userName; }
            set { userName = value; }
        }
        private string password;

        public string Password
        {
            get { return password; }
            set { password = value; }
        }
        private string correo;

        public string Correo
        {
            get { return correo; }
            set { correo = value; }
        }
        private string nombre;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        private string dni;

        public string DNI
        {
            get { return dni; }
            set { dni = value; }
        }
        private bool estado;

        public bool Estado
        {
            get { return estado; }
            set { estado = value; }
        }
        private int idRol;

        public int IdRol
        {
            get { return idRol; }
            set { idRol = value; }
        }

        public int NroCaja { get; set; }

    }
}
