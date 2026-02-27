using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.NET8.Entidades
{
    public class Vendedor
    {
        public int Vendedor_ID { get; set; }
        public string Codigo { get; set; }
        // Datos personales
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string RazonSocial { get; set; }
        public decimal SaldoInicial { get; set; }

        // Identificación
        public string DNI { get; set; }
        public string CUIT { get; set; }
        public string CondicionIVA { get; set; }

        // Ubicación
        public string Direccion { get; set; }
        public string Localidad { get; set; }
        public string Provincia { get; set; }
        public string Zona { get; set; }

        // Contacto
        public string Telefono { get; set; }
        public string Email { get; set; }

        // Comercial
        public string Tipo { get; set; } // 'V' o 'R'
        public decimal PorcentajeComision { get; set; }
        public decimal LimiteCredito { get; set; }

        public bool Activo { get; set; }
    }
}
