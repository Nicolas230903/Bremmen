using System;
using System.Collections.Generic;
using System.Linq;
using BE.Cheques;
using DAL.Cheques;

namespace BLL.Cheques
{
    public class ChequeBLL
    {
        private readonly ChequeDAL _chequeDAL;
        private readonly MovimientoChequeDAL _movimientoDAL;
        private readonly ChequePropioDAL _chequePropioDAL;
        private readonly ChequeTerceroDAL _chequeTerceroDAL;

        public ChequeBLL()
        {
            _chequeDAL = new ChequeDAL();
            _movimientoDAL = new MovimientoChequeDAL();
            _chequePropioDAL = new ChequePropioDAL();
            _chequeTerceroDAL = new ChequeTerceroDAL();
        }

        #region Operaciones Principales

        public int RegistrarChequePropio(ChequePropio chequePropio, string usuario)
        {
            try
            {
                // Validaciones
                if (!ValidarChequePropio(chequePropio))
                    throw new Exception("Los datos del cheque propio no son válidos");

                // Verificar que no exista el número de cheque
                if (_chequeDAL.ExisteNumeroCheque(chequePropio.NumeroCheque))
                    throw new Exception("Ya existe un cheque con ese número");

                // Establecer valores por defecto
                chequePropio.TipoCheque = "Propio";
                chequePropio.Estado = "EnCartera";
                chequePropio.FechaRegistro = DateTime.Now;
                chequePropio.UsuarioRegistro = usuario;
                chequePropio.Activo = true;

                // Insertar cheque base
                int chequeId = _chequeDAL.InsertarCheque(chequePropio);
                chequePropio.Cheque_ID = chequeId;

                // Insertar datos específicos de cheque propio
                _chequePropioDAL.InsertarChequePropio(chequePropio);

                // Registrar movimiento de recepción
                RegistrarMovimiento(chequeId, "Recepcion", "Empresa", "Cartera", 
                    chequePropio.Importe, 0, chequePropio.Importe, null, null, usuario, 
                    "Emisión de cheque propio");

                return chequeId;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al registrar cheque propio: {ex.Message}");
            }
        }

        public int RegistrarChequeTercero(ChequeTercero chequeTercero, int clienteId, string usuario)
        {
            try
            {
                // Validaciones
                if (!ValidarChequeTercero(chequeTercero))
                    throw new Exception("Los datos del cheque de tercero no son válidos");

                // Verificar que no exista el número de cheque
                if (_chequeDAL.ExisteNumeroCheque(chequeTercero.NumeroCheque))
                    throw new Exception("Ya existe un cheque con ese número");

                // Establecer valores por defecto
                chequeTercero.TipoCheque = "Tercero";
                chequeTercero.Estado = "EnCartera";
                chequeTercero.FechaRegistro = DateTime.Now;
                chequeTercero.UsuarioRegistro = usuario;
                chequeTercero.Activo = true;
                chequeTercero.Cliente_ID = clienteId;

                // Insertar cheque base
                int chequeId = _chequeDAL.InsertarCheque(chequeTercero);
                chequeTercero.Cheque_ID = chequeId;

                // Insertar datos específicos de cheque de tercero
                _chequeTerceroDAL.InsertarChequeTercero(chequeTercero);

                // Registrar movimiento de recepción
                RegistrarMovimiento(chequeId, "Recepcion", $"Cliente {clienteId}", "Cartera", 
                    chequeTercero.Importe, 0, chequeTercero.Importe, clienteId, null, usuario, 
                    "Recepción de cheque de tercero");

                return chequeId;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al registrar cheque de tercero: {ex.Message}");
            }
        }

        public bool DepositarCheque(int chequeId, string bancoDestino, string cuentaDestino, 
            string numeroDeposito, string usuario)
        {
            try
            {
                Cheque cheque = _chequeDAL.ObtenerChequePorId(chequeId);
                if (cheque == null)
                    throw new Exception("Cheque no encontrado");

                if (cheque.Estado != "EnCartera")
                    throw new Exception("Solo se pueden depositar cheques en cartera");

                // Actualizar estado del cheque
                cheque.Estado = "Depositado";
                cheque.FechaDeposito = DateTime.Now;
                _chequeDAL.ActualizarCheque(cheque);

                // Registrar movimiento
                RegistrarMovimiento(chequeId, "Deposito", "Cartera", $"Banco {bancoDestino}", 
                    cheque.Importe, cheque.Importe, 0, null, null, usuario, 
                    $"Depósito en cuenta {cuentaDestino} - N° {numeroDeposito}", 
                    bancoDestino, cuentaDestino, numeroDeposito);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al depositar cheque: {ex.Message}");
            }
        }

        public bool PagarProveedorConCheque(int chequeId, int proveedorId, string usuario)
        {
            try
            {
                Cheque cheque = _chequeDAL.ObtenerChequePorId(chequeId);
                if (cheque == null)
                    throw new Exception("Cheque no encontrado");

                if (cheque.Estado != "EnCartera")
                    throw new Exception("Solo se pueden pagar con cheques en cartera");

                // Actualizar estado del cheque
                cheque.Estado = "Pagado";
                cheque.FechaPago = DateTime.Now;
                cheque.Proveedor_ID = proveedorId;
                _chequeDAL.ActualizarCheque(cheque);

                // Registrar movimiento
                RegistrarMovimiento(chequeId, "Pago", "Cartera", $"Proveedor {proveedorId}", 
                    cheque.Importe, cheque.Importe, 0, null, proveedorId, usuario, 
                    "Pago a proveedor con cheque");

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al pagar proveedor con cheque: {ex.Message}");
            }
        }

        public bool RetirarEfectivoDeCheque(int chequeId, decimal montoRetiro, string usuario)
        {
            try
            {
                Cheque cheque = _chequeDAL.ObtenerChequePorId(chequeId);
                if (cheque == null)
                    throw new Exception("Cheque no encontrado");

                if (cheque.Estado != "EnCartera")
                    throw new Exception("Solo se pueden retirar cheques en cartera");

                if (montoRetiro > cheque.Importe)
                    throw new Exception("El monto a retirar no puede ser mayor al importe del cheque");

                // Si es retiro total, cambiar estado
                if (montoRetiro == cheque.Importe)
                {
                    cheque.Estado = "Retirado";
                    cheque.FechaRetiro = DateTime.Now;
                    _chequeDAL.ActualizarCheque(cheque);
                }

                // Registrar movimiento
                RegistrarMovimiento(chequeId, "Retiro", "Cartera", "Caja", 
                    montoRetiro, cheque.Importe, cheque.Importe - montoRetiro, null, null, usuario, 
                    $"Retiro de efectivo por ${montoRetiro}");

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al retirar efectivo de cheque: {ex.Message}");
            }
        }

        public bool RechazarCheque(int chequeId, string motivo, string usuario)
        {
            try
            {
                Cheque cheque = _chequeDAL.ObtenerChequePorId(chequeId);
                if (cheque == null)
                    throw new Exception("Cheque no encontrado");

                if (cheque.TipoCheque != "Tercero")
                    throw new Exception("Solo se pueden rechazar cheques de terceros");

                // Actualizar estado del cheque
                cheque.Estado = "Rechazado";
                _chequeDAL.ActualizarCheque(cheque);

                // Actualizar datos específicos de cheque de tercero
                var chequeTercero = _chequeTerceroDAL.ObtenerChequeTerceroPorChequeId(chequeId);
                if (chequeTercero != null)
                {
                    _chequeTerceroDAL.RechazarCheque(chequeTercero.ChequeTercero_ID, motivo);
                }

                // Registrar movimiento
                RegistrarMovimiento(chequeId, "Rechazo", "Cartera", "Rechazado", 
                    cheque.Importe, cheque.Importe, 0, null, null, usuario, 
                    $"Cheque rechazado: {motivo}");

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al rechazar cheque: {ex.Message}");
            }
        }

        #endregion

        #region Consultas

        public Cheque ObtenerChequePorId(int chequeId)
        {
            try
            {
                return _chequeDAL.ObtenerChequePorId(chequeId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener cheque: {ex.Message}");
            }
        }

        public ChequePropio ObtenerChequePropioPorId(int chequeId)
        {
            try
            {
                return _chequePropioDAL.ObtenerChequePropioPorChequeId(chequeId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener cheque propio: {ex.Message}");
            }
        }

        public ChequeTercero ObtenerChequeTerceroPorId(int chequeId)
        {
            try
            {
                return _chequeTerceroDAL.ObtenerChequeTerceroPorChequeId(chequeId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener cheque de tercero: {ex.Message}");
            }
        }

        public List<Cheque> ObtenerChequesEnCartera()
        {
            try
            {
                return _chequeDAL.ObtenerChequesEnCartera();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener cheques en cartera: {ex.Message}");
            }
        }

        public List<Cheque> ObtenerChequesPorCliente(int clienteId)
        {
            try
            {
                return _chequeDAL.ObtenerChequesPorCliente(clienteId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener cheques del cliente: {ex.Message}");
            }
        }

        public List<Cheque> ObtenerChequesPorVencimiento(DateTime fechaDesde, DateTime fechaHasta)
        {
            try
            {
                return _chequeDAL.ObtenerChequesPorVencimiento(fechaDesde, fechaHasta);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener cheques por vencimiento: {ex.Message}");
            }
        }

        public List<Cheque> BuscarCheques(string filtro)
        {
            try
            {
                return _chequeDAL.BuscarCheques(filtro);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al buscar cheques: {ex.Message}");
            }
        }

        public List<MovimientoCheque> ObtenerMovimientosPorCheque(int chequeId)
        {
            try
            {
                return _movimientoDAL.ObtenerMovimientosPorCheque(chequeId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener movimientos del cheque: {ex.Message}");
            }
        }

        public List<ChequeTercero> ObtenerChequesNoVerificados()
        {
            try
            {
                return _chequeTerceroDAL.ObtenerChequesNoVerificados();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener cheques no verificados: {ex.Message}");
            }
        }

        #endregion

        #region Reportes

        public Dictionary<string, decimal> ObtenerResumenCartera()
        {
            try
            {
                var chequesEnCartera = _chequeDAL.ObtenerChequesEnCartera();
                
                var resumen = new Dictionary<string, decimal>
                {
                    ["TotalCheques"] = chequesEnCartera.Count,
                    ["TotalImporte"] = chequesEnCartera.Sum(c => c.Importe),
                    ["ChequesPropios"] = chequesEnCartera.Count(c => c.TipoCheque == "Propio"),
                    ["ChequesTerceros"] = chequesEnCartera.Count(c => c.TipoCheque == "Tercero"),
                    ["ImportePropios"] = chequesEnCartera.Where(c => c.TipoCheque == "Propio").Sum(c => c.Importe),
                    ["ImporteTerceros"] = chequesEnCartera.Where(c => c.TipoCheque == "Tercero").Sum(c => c.Importe)
                };

                return resumen;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener resumen de cartera: {ex.Message}");
            }
        }

        public List<Cheque> ObtenerChequesPorVencerEnDias(int dias)
        {
            try
            {
                DateTime fechaLimite = DateTime.Today.AddDays(dias);
                return _chequeDAL.ObtenerChequesPorVencimiento(DateTime.Today, fechaLimite)
                    .Where(c => c.Estado == "EnCartera")
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener cheques por vencer: {ex.Message}");
            }
        }

        #endregion

        #region Métodos Privados

        private bool ValidarChequePropio(ChequePropio cheque)
        {
            if (string.IsNullOrWhiteSpace(cheque.NumeroCheque))
                return false;

            if (cheque.Importe <= 0)
                return false;

            if (cheque.FechaVencimiento < DateTime.Today)
                return false;

            if (string.IsNullOrWhiteSpace(cheque.Banco))
                return false;

            if (string.IsNullOrWhiteSpace(cheque.Titular))
                return false;

            if (string.IsNullOrWhiteSpace(cheque.Firmante))
                return false;

            return true;
        }

        private bool ValidarChequeTercero(ChequeTercero cheque)
        {
            if (string.IsNullOrWhiteSpace(cheque.NumeroCheque))
                return false;

            if (cheque.Importe <= 0)
                return false;

            if (cheque.FechaVencimiento < DateTime.Today)
                return false;

            if (string.IsNullOrWhiteSpace(cheque.Banco))
                return false;

            if (string.IsNullOrWhiteSpace(cheque.Titular))
                return false;

            return true;
        }

        private void RegistrarMovimiento(int chequeId, string tipoMovimiento, string origen, 
            string destino, decimal montoMovimiento, decimal saldoAnterior, decimal saldoPosterior, 
            int? clienteId, int? proveedorId, string usuario, string observaciones, 
            string bancoDestino = null, string cuentaDestino = null, string numeroDeposito = null)
        {
            var movimiento = new MovimientoCheque
            {
                Cheque_ID = chequeId,
                TipoMovimiento = tipoMovimiento,
                Origen = origen,
                Destino = destino,
                MontoMovimiento = montoMovimiento,
                SaldoAnterior = saldoAnterior,
                SaldoPosterior = saldoPosterior,
                Cliente_ID = clienteId,
                Proveedor_ID = proveedorId,
                FechaMovimiento = DateTime.Now,
                UsuarioMovimiento = usuario,
                Observaciones = observaciones,
                BancoDestino = bancoDestino,
                CuentaDestino = cuentaDestino,
                NumeroDeposito = numeroDeposito,
                Activo = true
            };

            _movimientoDAL.InsertarMovimiento(movimiento);
        }

        #endregion
    }
}
