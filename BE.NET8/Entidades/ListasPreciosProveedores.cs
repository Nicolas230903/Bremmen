using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Entidades
{
    public class ListasPreciosProveedores
    {
        public int ListaCosto_ID {  get; set; }
        public string Nombre {  get; set; }
        public decimal Descuento {  get; set; }
        public bool Activo {  get; set; }
    }
}
