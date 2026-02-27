using BE.NET8.Entidades;
using DAL.NET8.Mapers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.NET8.Negocio
{
    public class BLL_Vendedor
    {
        MP_Vendedores dal = new MP_Vendedores();


        public void Insertar(Vendedor v)
        {
            ValidarDuplicados(v);
            Validar(v);

            int id = dal.InsertVendedor(v);

            dal.AbrirCuentaCorriente(id,v.SaldoInicial);
        }

        private void ValidarDuplicados(Vendedor v)
        {
            if (!string.IsNullOrWhiteSpace(v.DNI) &&
                dal.ExisteDNI(v.DNI, v.Vendedor_ID) > 0)
                throw new Exception("Ya existe un vendedor con ese DNI");

            if (!string.IsNullOrWhiteSpace(v.CUIT) &&
                dal.ExisteCUIT(v.CUIT, v.Vendedor_ID) > 0)
                throw new Exception("Ya existe un vendedor con ese CUIT");

            if (!string.IsNullOrWhiteSpace(v.Codigo) &&
                dal.ExisteCodigo(v.Codigo, v.Vendedor_ID) > 0)
                throw new Exception("Ya existe un vendedor con ese Código");
        }



        public DataTable GetVendedores()
        {
            return dal.GetVendedores();
        }

        public DataTable GetReVendedores()
        {
            return dal.GetReVendedores();
        }
        public void Update(Vendedor v)
        {
            ValidarDuplicados(v);
            Validar(v);

            dal.UpdateVendedor(v);

            dal.AbrirCuentaCorriente(v.Vendedor_ID,v.SaldoInicial);
        }


        private void Validar(Vendedor v)
        {
            if (string.IsNullOrWhiteSpace(v.Nombre))
                throw new Exception("El nombre es obligatorio");

            if (v.PorcentajeComision < 0 || v.PorcentajeComision > 100)
                throw new Exception("La comisión debe estar entre 0 y 100");

            if (v.Tipo == "R")
            {
                if (string.IsNullOrWhiteSpace(v.CUIT))
                    throw new Exception("El CUIT es obligatorio para revendedores");

                if (string.IsNullOrWhiteSpace(v.RazonSocial))
                    throw new Exception("La razón social es obligatoria");
            }
        }
    }
}
