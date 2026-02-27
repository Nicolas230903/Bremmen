-- =============================================
-- Módulo de Gestión de Cheques
-- =============================================

-- TABLA PRINCIPAL DE CHEQUES
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Cheques' AND xtype='U')
BEGIN
    CREATE TABLE Cheques (
        Cheque_ID INT IDENTITY(1,1) PRIMARY KEY,
        NumeroCheque VARCHAR(50) NOT NULL UNIQUE,
        Importe DECIMAL(18,2) NOT NULL,
        FechaEmision DATE NOT NULL,
        FechaVencimiento DATE NOT NULL,
        Banco VARCHAR(100) NOT NULL,
        Sucursal VARCHAR(50),
        CuentaBancaria VARCHAR(50),
        Titular VARCHAR(200) NOT NULL,
        CUITTitular VARCHAR(20),
        Observaciones TEXT,
        
        -- Estados: EnCartera, Depositado, Pagado, Rechazado, Retirado
        Estado VARCHAR(20) NOT NULL DEFAULT 'EnCartera',
        
        -- Tipo: Propio, Tercero
        TipoCheque VARCHAR(10) NOT NULL,
        
        -- Relaciones
        Cliente_ID INT NULL,
        Proveedor_ID INT NULL,
        OperacionOrigen_ID INT NULL,
        TipoOperacionOrigen VARCHAR(20), -- 'Venta' o 'Compra'
        
        -- Fechas de control
        FechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),
        FechaDeposito DATETIME NULL,
        FechaPago DATETIME NULL,
        FechaRetiro DATETIME NULL,
        
        -- Control de concurrencia
        Activo BIT NOT NULL DEFAULT 1,
        UsuarioRegistro VARCHAR(50) NOT NULL,
        
        -- Constraints
        CONSTRAINT CK_Cheques_Estado CHECK (Estado IN ('EnCartera', 'Depositado', 'Pagado', 'Rechazado', 'Retirado')),
        CONSTRAINT CK_Cheques_TipoCheque CHECK (TipoCheque IN ('Propio', 'Tercero')),
        CONSTRAINT CK_Cheques_Importe CHECK (Importe > 0),
        CONSTRAINT CK_Cheques_Fechas CHECK (FechaVencimiento >= FechaEmision)
    )
    
    CREATE INDEX IX_Cheques_Numero ON Cheques(NumeroCheque);
    CREATE INDEX IX_Cheques_Estado ON Cheques(Estado);
    CREATE INDEX IX_Cheques_FechaVencimiento ON Cheques(FechaVencimiento);
    CREATE INDEX IX_Cheques_Cliente ON Cheques(Cliente_ID);
    CREATE INDEX IX_Cheques_Proveedor ON Cheques(Proveedor_ID);
END

-- TABLA DE CHEQUES PROPIOS
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ChequesPropios' AND xtype='U')
BEGIN
    CREATE TABLE ChequesPropios (
        ChequePropio_ID INT IDENTITY(1,1) PRIMARY KEY,
        Cheque_ID INT NOT NULL,
        
        -- Datos específicos de cheques propios
        NumeroCuentaEmpresa VARCHAR(50) NOT NULL,
        CuentaBancariaEmpresa_ID INT NOT NULL,
        Firmante VARCHAR(100) NOT NULL,
        CargoFirmante VARCHAR(100),
        
        -- Control de emisión
        AutorizadoPor VARCHAR(100),
        MotivoEmision TEXT,
        
        -- Constraints
        CONSTRAINT FK_ChequesPropios_Cheque FOREIGN KEY (Cheque_ID) REFERENCES Cheques(Cheque_ID),
        CONSTRAINT UQ_ChequesPropios_Cheque UNIQUE (Cheque_ID)
    )
END

-- TABLA DE CHEQUES DE TERCEROS
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ChequesTerceros' AND xtype='U')
BEGIN
    CREATE TABLE ChequesTerceros (
        ChequeTercero_ID INT IDENTITY(1,1) PRIMARY KEY,
        Cheque_ID INT NOT NULL,
        
        -- Datos específicos de cheques de terceros
        ClienteNombre VARCHAR(200),
        ClienteDNI VARCHAR(20),
        ClienteCUIT VARCHAR(20),
        ClienteDireccion VARCHAR(300),
        ClienteTelefono VARCHAR(50),
        
        -- Verificación del cheque
        Verificado BIT NOT NULL DEFAULT 0,
        FechaVerificacion DATETIME NULL,
        VerificadoPor VARCHAR(50),
        ObservacionesVerificacion TEXT,
        
        -- Documentación adjunta
        RutaImagenFrente VARCHAR(500),
        RutaImagenDorso VARCHAR(500),
        
        -- Control de riesgos
        ScoreRiesgo INT NOT NULL DEFAULT 5,
        MotivoRechazo TEXT,
        FechaRechazo DATETIME NULL,
        
        -- Constraints
        CONSTRAINT FK_ChequesTerceros_Cheque FOREIGN KEY (Cheque_ID) REFERENCES Cheques(Cheque_ID),
        CONSTRAINT UQ_ChequesTerceros_Cheque UNIQUE (Cheque_ID),
        CONSTRAINT CK_ChequesTerceros_ScoreRiesgo CHECK (ScoreRiesgo BETWEEN 1 AND 10)
    )
END

-- TABLA DE MOVIMIENTOS DE CHEQUES
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='MovimientosCheques' AND xtype='U')
BEGIN
    CREATE TABLE MovimientosCheques (
        MovimientoCheque_ID INT IDENTITY(1,1) PRIMARY KEY,
        Cheque_ID INT NOT NULL,
        
        -- Tipo de movimiento: Recepcion, Deposito, Pago, Retiro, Transferencia, Rechazo
        TipoMovimiento VARCHAR(20) NOT NULL,
        
        -- Origen y destino
        Origen VARCHAR(50) NOT NULL,
        Destino VARCHAR(50) NOT NULL,
        
        -- Montos
        MontoMovimiento DECIMAL(18,2) NOT NULL,
        SaldoAnterior DECIMAL(18,2) NOT NULL,
        SaldoPosterior DECIMAL(18,2) NOT NULL,
        
        -- Relaciones
        OperacionRelacionada_ID INT NULL,
        TipoOperacionRelacionada VARCHAR(20), -- 'Venta', 'Compra', 'Retiro'
        Cliente_ID INT NULL,
        Proveedor_ID INT NULL,
        
        -- Fechas y usuarios
        FechaMovimiento DATETIME NOT NULL DEFAULT GETDATE(),
        UsuarioMovimiento VARCHAR(50) NOT NULL,
        Observaciones TEXT,
        
        -- Datos bancarios para depósitos
        BancoDestino VARCHAR(100),
        CuentaDestino VARCHAR(50),
        NumeroDeposito VARCHAR(50),
        FechaAcreditacion DATETIME NULL,
        
        -- Control
        Activo BIT NOT NULL DEFAULT 1,
        
        -- Constraints
        CONSTRAINT FK_MovimientosCheques_Cheque FOREIGN KEY (Cheque_ID) REFERENCES Cheques(Cheque_ID),
        CONSTRAINT CK_MovimientosCheques_TipoMovimiento CHECK (TipoMovimiento IN ('Recepcion', 'Deposito', 'Pago', 'Retiro', 'Transferencia', 'Rechazo')),
        CONSTRAINT CK_MovimientosCheques_Monto CHECK (MontoMovimiento > 0)
    )
    
    CREATE INDEX IX_MovimientosCheques_Cheque ON MovimientosCheques(Cheque_ID);
    CREATE INDEX IX_MovimientosCheques_Fecha ON MovimientosCheques(FechaMovimiento);
    CREATE INDEX IX_MovimientosCheques_Tipo ON MovimientosCheques(TipoMovimiento);
END

-- TABLA DE CUENTAS BANCARIAS DE LA EMPRESA
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='CuentasBancariasEmpresa' AND xtype='U')
BEGIN
    CREATE TABLE CuentasBancariasEmpresa (
        CuentaBancariaEmpresa_ID INT IDENTITY(1,1) PRIMARY KEY,
        Banco VARCHAR(100) NOT NULL,
        NumeroCuenta VARCHAR(50) NOT NULL UNIQUE,
        TipoCuenta VARCHAR(20) NOT NULL, -- CajaAhorro, CuentaCorriente
        CBU VARCHAR(30) UNIQUE,
        Alias VARCHAR(50),
        Sucursal VARCHAR(50),
        TitularCuenta VARCHAR(200) NOT NULL,
        CUITTitular VARCHAR(20),
        
        -- Control de chequeras
        ChequeraActual INT NOT NULL DEFAULT 1,
        PrimerChequeNumero INT,
        UltimoChequeNumero INT,
        ProximoChequeNumero INT,
        
        -- Estado
        Activa BIT NOT NULL DEFAULT 1,
        FechaApertura DATE NOT NULL,
        FechaCierre DATE NULL,
        MotivoCierre TEXT,
        
        -- Límites y configuraciones
        LimiteDiario DECIMAL(18,2) DEFAULT 0,
        LimiteMensual DECIMAL(18,2) DEFAULT 0,
        PermiteCheques BIT NOT NULL DEFAULT 1,
        DiasAcreditacionCheques INT NOT NULL DEFAULT 2,
        
        -- Auditoría
        FechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),
        UsuarioRegistro VARCHAR(50) NOT NULL,
        Observaciones TEXT,
        
        -- Constraints
        CONSTRAINT CK_CuentasBancariasEmpresa_TipoCuenta CHECK (TipoCuenta IN ('CajaAhorro', 'CuentaCorriente')),
        CONSTRAINT CK_CuentasBancariasEmpresa_Chequera CHECK (ChequeraActual > 0),
        CONSTRAINT CK_CuentasBancariasEmpresa_LimiteDiario CHECK (LimiteDiario >= 0),
        CONSTRAINT CK_CuentasBancariasEmpresa_LimiteMensual CHECK (LimiteMensual >= 0),
        CONSTRAINT CK_CuentasBancariasEmpresa_DiasAcreditacion CHECK (DiasAcreditacionCheques > 0)
    )
    
    CREATE INDEX IX_CuentasBancariasEmpresa_Banco ON CuentasBancariasEmpresa(Banco);
    CREATE INDEX IX_CuentasBancariasEmpresa_Activa ON CuentasBancariasEmpresa(Activa);
END

-- VISTA PARA CONSULTAR CHEQUES CON TODOS SUS DATOS
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='VW_ChequesCompleto' AND xtype='V')
BEGIN
    EXEC('
    CREATE VIEW VW_ChequesCompleto AS
    SELECT 
        c.*,
        cp.ChequePropio_ID,
        cp.NumeroCuentaEmpresa,
        cp.Firmante,
        ct.ChequeTercero_ID,
        ct.ClienteNombre,
        ct.ClienteDNI,
        ct.Verificado,
        ct.ScoreRiesgo,
        CASE 
            WHEN c.TipoCheque = ''Propio'' THEN cp.ChequePropio_ID
            WHEN c.TipoCheque = ''Tercero'' THEN ct.ChequeTercero_ID
            ELSE NULL
        END AS TipoCheque_ID
    FROM Cheques c
    LEFT JOIN ChequesPropios cp ON c.Cheque_ID = cp.Cheque_ID
    LEFT JOIN ChequesTerceros ct ON c.Cheque_ID = ct.Cheque_ID
    WHERE c.Activo = 1
    ')
END

-- VISTA PARA ESTADO DE CARTERA DE CHEQUES
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='VW_EstadoCarteraCheques' AND xtype='V')
BEGIN
    EXEC('
    CREATE VIEW VW_EstadoCarteraCheques AS
    SELECT 
        Estado,
        TipoCheque,
        COUNT(*) AS Cantidad,
        SUM(Importe) AS TotalImporte,
        MIN(FechaVencimiento) AS ProximoVencimiento,
        MAX(FechaVencimiento) AS UltimoVencimiento
    FROM Cheques 
    WHERE Activo = 1
    GROUP BY Estado, TipoCheque
    ')
END

PRINT 'Modulo de Cheques creado exitosamente'
