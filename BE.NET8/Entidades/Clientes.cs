namespace BE
{
    public class Clientes
    {
        public string Notas { get; set; }

        private int cliente_ID;

        public int Cliente_ID
        {
            get { return cliente_ID; }
            set { cliente_ID = value; }
        }

        private string nombre;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        private string apellido;

        public string CP { get; set; }
        public string Apellido
        {
            get { return apellido; }
            set { apellido = value; }
        }
        private string correo;

        public string Correo
        {
            get { return correo; }
            set { correo = value; }
        }

        private bool activo;

        public bool Activo
        {
            get { return activo; }
            set { activo = value; }
        }

        private string codigo;

        public string Codigo
        {
            get { return codigo; }
            set { codigo = value; }
        }
        private string cuit;

        public string CUIT
        {
            get { return cuit; }
            set { cuit = value; }
        }

        private string razonSocial;

        public string RazonSocial
        {
            get { return razonSocial; }
            set { razonSocial = value; }
        }

        public decimal SaldoIncial { get; set; }

        private int rubro_ID;

        public int Rubro_ID
        {
            get { return rubro_ID; }
            set { rubro_ID = value; }
        }

        private string dni;

        public string DNI
        {
            get { return dni; }
            set { dni = value; }
        }

        private string telefono;

        public string Telefono
        {
            get { return telefono; }
            set { telefono = value; }
        }

        private string pais;

        public string Pais
        {
            get { return pais; }
            set { pais = value; }
        }

        private string provincia;

        public string Provincia
        {
            get { return provincia; }
            set { provincia = value; }
        }

        private string localidad;

        public string Localidad
        {
            get { return localidad; }
            set { localidad = value; }
        }

        private string direccion;

        public string Direccion
        {
            get { return direccion; }
            set { direccion = value; }
        }

        private bool esMinorista;

        public bool EsMinorista
        {
            get { return esMinorista; }
            set { esMinorista = value; }
        }

        public int IvaSituacion { get; set; }
        public int TipoDocumentoAfip { get; set; }

        public decimal Descuento {get; set; }
        public int Vendedor_ID { get; set; }
        public decimal PorcentajeComisionVendedor { get; set; }
        public string TipoVendedor { get; set; }
        public string TelefonoVendedor { get; set; }

        public string NombreVendedor { get; set; }

        public string NroComprobante {  get; set; }
    }
}
