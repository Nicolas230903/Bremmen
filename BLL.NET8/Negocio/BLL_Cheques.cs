using BE;
using BE.Cheques;
using DAL.Mapers;
using System;
using System.Data;
using System.Linq;

namespace BLL.Negocio
{
    public class BLL_Cheques
    {
        private readonly MP_Cheques mpCheques = new MP_Cheques();

        #region Operaciones Principales

        public int RegistrarChequePropio(ChequePropio chequePropio, string usuario)
        {
            try
            {
                // Validaciones
                if (!ValidarChequePropio(chequePropio))
                    throw new Exception("Los datos del cheque propio no son válidos");

                // Verificar que no exista el número de cheque
                if (mpCheques.ExisteNumeroCheque(chequePropio.NumeroCheque))
                    throw new Exception("Ya existe un cheque con ese número");

                // Establecer valores por defecto
                chequePropio.TipoCheque = "Propio";
                chequePropio.Estado = "EnCartera";
                chequePropio.FechaRegistro = DateTime.Now;
                chequePropio.UsuarioRegistro = usuario;
                chequePropio.Activo = true;

                // Insertar cheque base
                int chequeId = mpCheques.InsertCheque(chequePropio);
                chequePropio.Cheque_ID = chequeId;

                // Insertar datos específicos de cheque propio
                mpCheques.InsertChequePropio(chequePropio);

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
                if (mpCheques.ExisteNumeroCheque(chequeTercero.NumeroCheque))
                    throw new Exception("Ya existe un cheque con ese número");

                // Establecer valores por defecto
                chequeTercero.TipoCheque = "Tercero";
                chequeTercero.Estado = "EnCartera";
                chequeTercero.FechaRegistro = DateTime.Now;
                chequeTercero.UsuarioRegistro = usuario;
                chequeTercero.Activo = true;
                chequeTercero.Cliente_ID = clienteId;

                // Insertar cheque base
                int chequeId = mpCheques.InsertCheque(chequeTercero);
                chequeTercero.Cheque_ID = chequeId;

                // Insertar datos específicos de cheque de tercero
                mpCheques.InsertChequeTercero(chequeTercero);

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
                DataTable dtCheque = mpCheques.GetChequeById(chequeId);
                if (dtCheque.Rows.Count == 0)
                    throw new Exception("Cheque no encontrado");

                var cheque = MapearCheque(dtCheque.Rows[0]);

                if (cheque.Estado != "EnCartera")
                    throw new Exception("Solo se pueden depositar cheques en cartera");

                // Actualizar estado del cheque
                cheque.Estado = "Depositado";
                cheque.FechaDeposito = DateTime.Now;
                mpCheques.UpdateCheque(cheque);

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
                DataTable dtCheque = mpCheques.GetChequeById(chequeId);
                if (dtCheque.Rows.Count == 0)
                    throw new Exception("Cheque no encontrado");

                var cheque = MapearCheque(dtCheque.Rows[0]);

                if (cheque.Estado != "EnCartera")
                    throw new Exception("Solo se pueden pagar con cheques en cartera");

                // Actualizar estado del cheque
                cheque.Estado = "Pagado";
                cheque.FechaPago = DateTime.Now;
                cheque.Proveedor_ID = proveedorId;
                mpCheques.UpdateCheque(cheque);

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
                DataTable dtCheque = mpCheques.GetChequeById(chequeId);
                if (dtCheque.Rows.Count == 0)
                    throw new Exception("Cheque no encontrado");

                var cheque = MapearCheque(dtCheque.Rows[0]);

                if (cheque.Estado != "EnCartera")
                    throw new Exception("Solo se pueden retirar cheques en cartera");

                if (montoRetiro > cheque.Importe)
                    throw new Exception("El monto a retirar no puede ser mayor al importe del cheque");

                // Si es retiro total, cambiar estado
                if (montoRetiro == cheque.Importe)
                {
                    cheque.Estado = "Retirado";
                    cheque.FechaRetiro = DateTime.Now;
                    mpCheques.UpdateCheque(cheque);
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
                DataTable dtCheque = mpCheques.GetChequeById(chequeId);
                if (dtCheque.Rows.Count == 0)
                    throw new Exception("Cheque no encontrado");

                var cheque = MapearCheque(dtCheque.Rows[0]);

                if (cheque.TipoCheque != "Tercero")
                    throw new Exception("Solo se pueden rechazar cheques de terceros");

                // Actualizar estado del cheque
                cheque.Estado = "Rechazado";
                mpCheques.UpdateCheque(cheque);

                // Actualizar datos específicos de cheque de tercero
                DataTable dtChequeTercero = mpCheques.GetChequeTerceroByChequeId(chequeId);
                if (dtChequeTercero.Rows.Count > 0)
                {
                    // Aquí se podría actualizar el motivo de rechazo si fuera necesario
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
                DataTable dt = mpCheques.GetChequeById(chequeId);
                if (dt.Rows.Count > 0)
                {
                    return MapearCheque(dt.Rows[0]);
                }
                return null;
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
                DataTable dt = mpCheques.GetChequePropioByChequeId(chequeId);
                if (dt.Rows.Count > 0)
                {
                    return MapearChequePropio(dt.Rows[0]);
                }
                return null;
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
                DataTable dt = mpCheques.GetChequeTerceroByChequeId(chequeId);
                if (dt.Rows.Count > 0)
                {
                    return MapearChequeTercero(dt.Rows[0]);
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener cheque de tercero: {ex.Message}");
            }
        }

        public DataTable ObtenerChequesEnCartera()
        {
            try
            {
                return mpCheques.GetChequesEnCartera();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener cheques en cartera: {ex.Message}");
            }
        }

        public DataTable ObtenerChequesPorCliente(int clienteId)
        {
            try
            {
                return mpCheques.GetChequesByCliente(clienteId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener cheques del cliente: {ex.Message}");
            }
        }

        public DataTable ObtenerChequesPorVencimiento(DateTime fechaDesde, DateTime fechaHasta)
        {
            try
            {
                return mpCheques.GetChequesByVencimiento(fechaDesde, fechaHasta);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener cheques por vencimiento: {ex.Message}");
            }
        }

        public DataTable BuscarCheques(string filtro)
        {
            try
            {
                return mpCheques.BuscarCheques(filtro);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al buscar cheques: {ex.Message}");
            }
        }

        public DataTable ObtenerMovimientosPorCheque(int chequeId)
        {
            try
            {
                return mpCheques.GetMovimientosByCheque(chequeId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener movimientos del cheque: {ex.Message}");
            }
        }

        public DataTable ObtenerChequesNoVerificados()
        {
            try
            {
                return mpCheques.GetChequesTercerosNoVerificados();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener cheques no verificados: {ex.Message}");
            }
        }

        #endregion

        #region Reportes

        public DataTable ObtenerResumenCartera()
        {
            try
            {
                return mpCheques.GetResumenCartera();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener resumen de cartera: {ex.Message}");
            }
        }

        public DataTable ObtenerChequesPorVencerEnDias(int dias)
        {
            try
            {
                DateTime fechaLimite = DateTime.Today.AddDays(dias);
                DataTable dt = mpCheques.GetChequesByVencimiento(DateTime.Today, fechaLimite);
                
                // Filtrar solo los que están en cartera
                var filteredRows = dt.AsEnumerable()
                    .Where(row => row["Estado"].ToString() == "EnCartera")
                    .ToArray();
                
                if (filteredRows.Length > 0)
                {
                    DataTable result = dt.Clone();
                    foreach (DataRow row in filteredRows)
                    {
                        result.ImportRow(row);
                    }
                    return result;
                }
                
                return dt.Clone();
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

            mpCheques.InsertMovimiento(movimiento);
        }

        #region Mapeos

        private Cheque MapearCheque(DataRow row)
        {
            return new Cheque
            {
                Cheque_ID = Convert.ToInt32(row["Cheque_ID"]),
                NumeroCheque = row["NumeroCheque"].ToString(),
                Importe = Convert.ToDecimal(row["Importe"]),
                FechaEmision = Convert.ToDateTime(row["FechaEmision"]),
                FechaVencimiento = Convert.ToDateTime(row["FechaVencimiento"]),
                Banco = row["Banco"].ToString(),
                Sucursal = row["Sucursal"] != DBNull.Value ? row["Sucursal"].ToString() : null,
                CuentaBancaria = row["CuentaBancaria"] != DBNull.Value ? row["CuentaBancaria"].ToString() : null,
                Titular = row["Titular"].ToString(),
                CUITTitular = row["CUITTitular"] != DBNull.Value ? row["CUITTitular"].ToString() : null,
                Observaciones = row["Observaciones"] != DBNull.Value ? row["Observaciones"].ToString() : null,
                Estado = row["Estado"].ToString(),
                TipoCheque = row["TipoCheque"].ToString(),
                Cliente_ID = row["Cliente_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["Cliente_ID"]) : null,
                Proveedor_ID = row["Proveedor_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["Proveedor_ID"]) : null,
                OperacionOrigen_ID = row["OperacionOrigen_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["OperacionOrigen_ID"]) : null,
                TipoOperacionOrigen = row["TipoOperacionOrigen"] != DBNull.Value ? row["TipoOperacionOrigen"].ToString() : null,
                FechaRegistro = Convert.ToDateTime(row["FechaRegistro"]),
                FechaDeposito = row["FechaDeposito"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaDeposito"]) : null,
                FechaPago = row["FechaPago"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaPago"]) : null,
                FechaRetiro = row["FechaRetiro"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaRetiro"]) : null,
                Activo = Convert.ToBoolean(row["Activo"]),
                UsuarioRegistro = row["UsuarioRegistro"].ToString()
            };
        }

        private ChequePropio MapearChequePropio(DataRow row)
        {
            var chequePropio = new ChequePropio
            {
                ChequePropio_ID = Convert.ToInt32(row["ChequePropio_ID"]),
                NumeroCuentaEmpresa = row["NumeroCuentaEmpresa"].ToString(),
                CuentaBancariaEmpresa_ID = Convert.ToInt32(row["CuentaBancariaEmpresa_ID"]),
                Firmante = row["Firmante"].ToString(),
                CargoFirmante = row["CargoFirmante"] != DBNull.Value ? row["CargoFirmante"].ToString() : null,
                AutorizadoPor = row["AutorizadoPor"] != DBNull.Value ? row["AutorizadoPor"].ToString() : null,
                MotivoEmision = row["MotivoEmision"] != DBNull.Value ? row["MotivoEmision"].ToString() : null
            };

            // Mapear datos del cheque base
            chequePropio.Cheque_ID = Convert.ToInt32(row["Cheque_ID"]);
            chequePropio.NumeroCheque = row["NumeroCheque"].ToString();
            chequePropio.Importe = Convert.ToDecimal(row["Importe"]);
            chequePropio.FechaEmision = Convert.ToDateTime(row["FechaEmision"]);
            chequePropio.FechaVencimiento = Convert.ToDateTime(row["FechaVencimiento"]);
            chequePropio.Banco = row["Banco"].ToString();
            chequePropio.Sucursal = row["Sucursal"] != DBNull.Value ? row["Sucursal"].ToString() : null;
            chequePropio.CuentaBancaria = row["CuentaBancaria"] != DBNull.Value ? row["CuentaBancaria"].ToString() : null;
            chequePropio.Titular = row["Titular"].ToString();
            chequePropio.CUITTitular = row["CUITTitular"] != DBNull.Value ? row["CUITTitular"].ToString() : null;
            chequePropio.Observaciones = row["Observaciones"] != DBNull.Value ? row["Observaciones"].ToString() : null;
            chequePropio.Estado = row["Estado"].ToString();
            chequePropio.TipoCheque = row["TipoCheque"].ToString();
            chequePropio.Cliente_ID = row["Cliente_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["Cliente_ID"]) : null;
            chequePropio.Proveedor_ID = row["Proveedor_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["Proveedor_ID"]) : null;
            chequePropio.OperacionOrigen_ID = row["OperacionOrigen_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["OperacionOrigen_ID"]) : null;
            chequePropio.TipoOperacionOrigen = row["TipoOperacionOrigen"] != DBNull.Value ? row["TipoOperacionOrigen"].ToString() : null;
            chequePropio.FechaRegistro = Convert.ToDateTime(row["FechaRegistro"]);
            chequePropio.FechaDeposito = row["FechaDeposito"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaDeposito"]) : null;
            chequePropio.FechaPago = row["FechaPago"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaPago"]) : null;
            chequePropio.FechaRetiro = row["FechaRetiro"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaRetiro"]) : null;
            chequePropio.Activo = Convert.ToBoolean(row["Activo"]);
            chequePropio.UsuarioRegistro = row["UsuarioRegistro"].ToString();

            return chequePropio;
        }

        private ChequeTercero MapearChequeTercero(DataRow row)
        {
            var chequeTercero = new ChequeTercero
            {
                ChequeTercero_ID = Convert.ToInt32(row["ChequeTercero_ID"]),
                ClienteNombre = row["ClienteNombre"] != DBNull.Value ? row["ClienteNombre"].ToString() : null,
                ClienteDNI = row["ClienteDNI"] != DBNull.Value ? row["ClienteDNI"].ToString() : null,
                ClienteCUIT = row["ClienteCUIT"] != DBNull.Value ? row["ClienteCUIT"].ToString() : null,
                ClienteDireccion = row["ClienteDireccion"] != DBNull.Value ? row["ClienteDireccion"].ToString() : null,
                ClienteTelefono = row["ClienteTelefono"] != DBNull.Value ? row["ClienteTelefono"].ToString() : null,
                Verificado = Convert.ToBoolean(row["Verificado"]),
                FechaVerificacion = row["FechaVerificacion"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaVerificacion"]) : null,
                VerificadoPor = row["VerificadoPor"] != DBNull.Value ? row["VerificadoPor"].ToString() : null,
                ObservacionesVerificacion = row["ObservacionesVerificacion"] != DBNull.Value ? row["ObservacionesVerificacion"].ToString() : null,
                RutaImagenFrente = row["RutaImagenFrente"] != DBNull.Value ? row["RutaImagenFrente"].ToString() : null,
                RutaImagenDorso = row["RutaImagenDorso"] != DBNull.Value ? row["RutaImagenDorso"].ToString() : null,
                ScoreRiesgo = Convert.ToInt32(row["ScoreRiesgo"]),
                MotivoRechazo = row["MotivoRechazo"] != DBNull.Value ? row["MotivoRechazo"].ToString() : null,
                FechaRechazo = row["FechaRechazo"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaRechazo"]) : null
            };

            // Mapear datos del cheque base
            chequeTercero.Cheque_ID = Convert.ToInt32(row["Cheque_ID"]);
            chequeTercero.NumeroCheque = row["NumeroCheque"].ToString();
            chequeTercero.Importe = Convert.ToDecimal(row["Importe"]);
            chequeTercero.FechaEmision = Convert.ToDateTime(row["FechaEmision"]);
            chequeTercero.FechaVencimiento = Convert.ToDateTime(row["FechaVencimiento"]);
            chequeTercero.Banco = row["Banco"].ToString();
            chequeTercero.Sucursal = row["Sucursal"] != DBNull.Value ? row["Sucursal"].ToString() : null;
            chequeTercero.CuentaBancaria = row["CuentaBancaria"] != DBNull.Value ? row["CuentaBancaria"].ToString() : null;
            chequeTercero.Titular = row["Titular"].ToString();
            chequeTercero.CUITTitular = row["CUITTitular"] != DBNull.Value ? row["CUITTitular"].ToString() : null;
            chequeTercero.Observaciones = row["Observaciones"] != DBNull.Value ? row["Observaciones"].ToString() : null;
            chequeTercero.Estado = row["Estado"].ToString();
            chequeTercero.TipoCheque = row["TipoCheque"].ToString();
            chequeTercero.Cliente_ID = row["Cliente_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["Cliente_ID"]) : null;
            chequeTercero.Proveedor_ID = row["Proveedor_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["Proveedor_ID"]) : null;
            chequeTercero.OperacionOrigen_ID = row["OperacionOrigen_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["OperacionOrigen_ID"]) : null;
            chequeTercero.TipoOperacionOrigen = row["TipoOperacionOrigen"] != DBNull.Value ? row["TipoOperacionOrigen"].ToString() : null;
            chequeTercero.FechaRegistro = Convert.ToDateTime(row["FechaRegistro"]);
            chequeTercero.FechaDeposito = row["FechaDeposito"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaDeposito"]) : null;
            chequeTercero.FechaPago = row["FechaPago"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaPago"]) : null;
            chequeTercero.FechaRetiro = row["FechaRetiro"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaRetiro"]) : null;
            chequeTercero.Activo = Convert.ToBoolean(row["Activo"]);
            chequeTercero.UsuarioRegistro = row["UsuarioRegistro"].ToString();

            return chequeTercero;
        }

        #endregion

        #endregion
    }
}
