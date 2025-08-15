CREATE DATABASE SISTEMA_DE_CAJEROS;
use SISTEMA_DE_CAJEROS;

--DROP TABLE CAJERO
CREATE TABLE CAJERO(
ClaveUsuario VARCHAR(5) UNIQUE NOT NULL,
Contraseña VARCHAR(10) NOT NULL,
Nombrecompleto VARCHAR(100),
CURP VARCHAR(19) UNIQUE,
FechaNacimiento DATE,
NumeroNomina VARCHAR(20) UNIQUE,
CorreoElectronico VARCHAR(20),
FechaIngreso DATE,
Rol INT,
PRIMARY KEY (ClaveUsuario)
);

CREATE TABLE CAJA(
NumeroCaja INT UNIQUE NOT NULL,
Abierta INT
PRIMARY KEY (NumeroCaja)
);

--DROP TABLE DEPARTAMENTO
CREATE TABLE DEPARTAMENTO(
ClaveDepartamento VARCHAR(5),
NombreDepartamento VARCHAR(20),
PRIMARY KEY (ClaveDepartamento)
);

--DROP TABLE METODOPAGO
CREATE TABLE METODOPAGO(
Pago_ID INT NOT NULL,
NombreMetodo VARCHAR(30),
PRIMARY KEY (Pago_ID)
);

--DROP TABLE DESCUENTO
CREATE TABLE DESCUENTO(
Descuento_ID INT NOT NULL,
FechaInicio DATE,
FechaFin DATE,
Valor FLOAT,
CodigoProducto VARCHAR(5),
PRIMARY KEY (Descuento_ID),
FOREIGN KEY(CodigoProducto)
	REFERENCES PRODUCTO(CodigoProducto)
);

--DROP TABLE PRODUCTO
CREATE TABLE PRODUCTO(
CodigoProducto VARCHAR(5) UNIQUE NOT NULL,
Nombre VARCHAR(100),
Descripcion VARCHAR(200),
UnidadMedida VARCHAR(30),
Costo FLOAT,
PrecioUnitario FLOAT,
FechaAlta DATE,
Existencia INT,
PuntoReorden INT,
UnidadesVendidas INT,
Merma INT,
ClaveDepartamento VARCHAR(5),
PRIMARY KEY (CodigoProducto),
FOREIGN KEY(ClaveDepartamento)
	REFERENCES DEPARTAMENTO(ClaveDepartamento)
);

--DROP TABLE NOTACREDITO
CREATE TABLE NOTACREDITO(
NotaCredito_ID VARCHAR(5) NOT NULL,
Subtotal FLOAT,
Total FLOAT,
FechaCreacion DATE,
NumeroCaja INT
PRIMARY KEY (NotaCredito_ID)
FOREIGN KEY(NumeroCaja)
	REFERENCES CAJA(NumeroCaja)
);

--DROP TABLE VENTA
CREATE TABLE VENTA(
NumeroRecibo VARCHAR(5) NOT NULL,
Subtotal FLOAT,
Total FLOAT,
FechaVenta DATE,
NumeroCaja INT,
Cambio FLOAT,
NotaCredito_ID VARCHAR(5),
PRIMARY KEY (NumeroRecibo),
FOREIGN KEY(NotaCredito_ID)
	REFERENCES NOTACREDITO(NotaCredito_ID),
FOREIGN KEY(NumeroCaja)
	REFERENCES CAJA(NumeroCaja)
);

--DROP TABLE PRODUCTO_CAJERO
CREATE TABLE PRODUCTO_CAJERO(
Producto_Cajero_ID INT IDENTITY(0,1) NOT NULL,
FechaCambio DATE,
ClaveUsuario VARCHAR(5),
CodigoProducto VARCHAR(5),
PRIMARY KEY (Producto_Cajero_ID),
FOREIGN KEY(ClaveUsuario)
	REFERENCES CAJERO(ClaveUsuario),
FOREIGN KEY(CodigoProducto)
	REFERENCES PRODUCTO(CodigoProducto)
);

--DROP TABLE PRODUCTO_VENTA
CREATE TABLE PRODUCTO_VENTA(
Cantidad INT,
Subtotal FLOAT,
CodigoProducto VARCHAR(5) NOT NULL,
NumeroRecibo VARCHAR(5) NOT NULL,
PRIMARY KEY (CodigoProducto,NumeroRecibo),
FOREIGN KEY(CodigoProducto)
	REFERENCES PRODUCTO(CodigoProducto),
FOREIGN KEY(NumeroRecibo)
	REFERENCES VENTA(NumeroRecibo)
);

--DROP TABLE VENTA_METODOPAGO
CREATE TABLE VENTA_METODOPAGO(
CantidadTotal FLOAT,
NumeroRecibo VARCHAR(5) NOT NULL,
Pago_ID INT NOT NULL,
PRIMARY KEY (NumeroRecibo,Pago_ID),
FOREIGN KEY(NumeroRecibo)
	REFERENCES VENTA(NumeroRecibo),
FOREIGN KEY(Pago_ID)
	REFERENCES METODOPAGO(Pago_ID),
);

--DROP TABLE PRODUCTO_NOTACREDITO
CREATE TABLE PRODUCTO_NOTACREDITO(
CodigoProducto VARCHAR(5),
NotaCredito_ID VARCHAR(5),
Merma INT,
Cantidad INT,
PRIMARY KEY (CodigoProducto,NotaCredito_ID),
FOREIGN KEY(CodigoProducto)
	REFERENCES PRODUCTO(CodigoProducto),
FOREIGN KEY(NotaCredito_ID)
	REFERENCES NOTACREDITO(NotaCredito_ID),
);

------------------------------------------------------------
------------------------PROCEDURES--------------------------
------------------------------------------------------------

CREATE PROCEDURE IniciarSesion
@ClaveUsuario VARCHAR(5),
@Contraseña VARCHAR(10)
AS
BEGIN
SELECT ClaveUsuario,Contraseña,Rol FROM CAJERO 
WHERE ClaveUsuario=@ClaveUsuario AND Contraseña=@Contraseña
END
GO

CREATE PROC BuscarCajero
@Condicion VARCHAR(100)
AS
SELECT * FROM CAJERO WHERE ClaveUsuario LIKE @Condicion+'%' OR Nombrecompleto LIKE @Condicion+'%' 
GO
CREATE PROCEDURE ConsultarCajero
AS
BEGIN
SELECT * FROM CAJERO 
END
GO
CREATE PROCEDURE InsertarCajero
@ClaveUsuario VARCHAR(5),
@Contraseña VARCHAR(10) ,
@Nombrecompleto VARCHAR(100),
@CURP VARCHAR(19),
@FechaNacimiento DATE,
@NumeroNomina VARCHAR(20),
@CorreoElectronico VARCHAR(20),
@FechaIngreso DATE,
@Rol INT
AS
BEGIN
INSERT INTO CAJERO(ClaveUsuario,Contraseña,Nombrecompleto,CURP,FechaNacimiento,NumeroNomina,CorreoElectronico,FechaIngreso,Rol)
VALUES (@ClaveUsuario,@Contraseña,@Nombrecompleto,@CURP,@FechaNacimiento,@NumeroNomina,@CorreoElectronico,@FechaIngreso,@Rol)
END
GO
CREATE PROCEDURE ActualizarCajero
@ClaveUsuario VARCHAR(5),
@Contraseña VARCHAR(10) ,
@Nombrecompleto VARCHAR(100),
@CURP VARCHAR(19),
@FechaNacimiento DATE,
@NumeroNomina VARCHAR(20),
@CorreoElectronico VARCHAR(20),
@FechaIngreso DATE,
@Rol INT
AS
BEGIN
UPDATE CAJERO
SET Contraseña=@Contraseña,Nombrecompleto=@Nombrecompleto,CURP=@CURP,FechaNacimiento=@FechaNacimiento,NumeroNomina=@NumeroNomina,CorreoElectronico=@CorreoElectronico,FechaIngreso=@FechaIngreso,Rol=@Rol
WHERE ClaveUsuario=@ClaveUsuario
END
GO
CREATE PROCEDURE EliminarCajero
@ClaveUsuario VARCHAR(5)
AS
BEGIN
DELETE FROM CAJERO 
WHERE ClaveUsuario=@ClaveUsuario
END
GO

CREATE PROCEDURE BuscarCaja
@NumeroCaja INT
AS
BEGIN
SELECT NumeroCaja AS 'Numero de caja',
Abierta AS 'Disponible'
FROM CAJA
WHERE NumeroCaja=@NumeroCaja
END
GO
CREATE PROCEDURE ConsultarCaja
AS
BEGIN
SELECT NumeroCaja AS 'Numero de caja',
Abierta AS 'Disponible' FROM CAJA 
END
GO
CREATE PROCEDURE InsertarCaja
@NumeroCaja INT,
@Abierta INT
AS
BEGIN
INSERT INTO CAJA(NumeroCaja,Abierta)
VALUES(@NumeroCaja,@Abierta)
END
GO
CREATE PROCEDURE ActualizarCaja
@NumeroCaja INT,
@Abierta INT
AS
BEGIN
UPDATE CAJA
SET Abierta=@Abierta
WHERE NumeroCaja=@NumeroCaja
END
GO
CREATE PROCEDURE EliminarCaja
@NumeroCaja INT
AS
BEGIN
DELETE FROM CAJA 
WHERE NumeroCaja=@NumeroCaja
END
GO

CREATE PROCEDURE BuscarDepartamento
@Condicion VARCHAR(100)
AS
SELECT ClaveDepartamento AS Clave, 
NombreDepartamento AS Nombre 
FROM DEPARTAMENTO WHERE ClaveDepartamento LIKE @Condicion+'%' OR NombreDepartamento LIKE @Condicion+'%' 
GO
CREATE PROCEDURE InsertarDepartamento
@ClaveDepartamento VARCHAR(5),
@NombreDepartamento VARCHAR(20)
AS
BEGIN
INSERT INTO DEPARTAMENTO(ClaveDepartamento,NombreDepartamento)
VALUES (@ClaveDepartamento,@NombreDepartamento)
END
GO
CREATE PROCEDURE ActualizarDepartamento
@ClaveDepartamento VARCHAR(5),
@NombreDepartamento VARCHAR(20)
AS
BEGIN
UPDATE DEPARTAMENTO
SET NombreDepartamento=@NombreDepartamento
WHERE ClaveDepartamento=@ClaveDepartamento
END
GO
CREATE PROCEDURE EliminarDepartamento
@ClaveDepartamento VARCHAR(5)
AS
BEGIN
UPDATE PRODUCTO
SET ClaveDepartamento=NULL 
WHERE ClaveDepartamento=@ClaveDepartamento
DELETE FROM DEPARTAMENTO 
WHERE DEPARTAMENTO.ClaveDepartamento=@ClaveDepartamento
END
GO

CREATE PROCEDURE BuscarMetodoPago
@Condicion VARCHAR(100)
AS
SELECT Pago_ID AS ID, 
NombreMetodo AS Nombre 
FROM METODOPAGO WHERE NombreMetodo LIKE @Condicion+'%' 
GO
CREATE PROCEDURE InsertarMetodoPago
@Pago_ID INT,
@NombreMetodo VARCHAR(30)
AS
BEGIN
INSERT INTO METODOPAGO(Pago_ID,NombreMetodo)
VALUES (@Pago_ID,@NombreMetodo)
END
GO
CREATE PROCEDURE ActualizarMetodoPago
@Pago_ID INT,
@NombreMetodo VARCHAR(30)
AS
BEGIN
UPDATE METODOPAGO
SET NombreMetodo=@NombreMetodo
WHERE Pago_ID=@Pago_ID
END
GO
CREATE PROCEDURE EliminarMetodoPago
@Pago_ID INT
AS
BEGIN
DELETE FROM METODOPAGO 
WHERE Pago_ID=@Pago_ID
END
GO

CREATE PROCEDURE ConsultarDescuentos
AS
SELECT Descuento_ID AS ID,
FechaInicio AS 'Fecha de Inicio',
FechaFin AS 'Fecha de Fin',
Valor AS 'Valor',
CodigoProducto AS Codigo
FROM DESCUENTO
GO
CREATE PROCEDURE BuscarDescuento
@Condicion INT
AS
SELECT Descuento_ID AS ID,
FechaInicio AS 'Fecha de Inicio',
FechaFin AS 'Fecha de Fin',
Valor AS 'Valor',
CodigoProducto AS Codigo
FROM DESCUENTO WHERE Descuento_ID = @Condicion 
GO
CREATE PROCEDURE InsertarDescuento
@Descuento_ID INT,
@FechaInicio DATE,
@FechaFin DATE,
@Valor FLOAT,
@CodigoProducto VARCHAR(5)
AS
BEGIN
INSERT INTO DESCUENTO(Descuento_ID,FechaInicio,FechaFin,Valor,CodigoProducto)
VALUES (@Descuento_ID,@FechaInicio,@FechaFin,@Valor,@CodigoProducto)
END
GO
CREATE PROCEDURE ActualizarDescuento
@Descuento_ID INT,
@FechaInicio DATE,
@FechaFin DATE,
@Valor FLOAT,
@CodigoProducto VARCHAR(5)
AS
BEGIN
UPDATE DESCUENTO
SET FechaInicio = @FechaInicio,
FechaFin = @FechaFin,
Valor =@Valor,
CodigoProducto = @CodigoProducto
WHERE Descuento_ID = @Descuento_ID
END
GO
CREATE PROCEDURE EliminarDescuento
@Descuento_ID INT
AS
BEGIN
DELETE FROM DESCUENTO 
WHERE Descuento_ID=@Descuento_ID
END
GO

CREATE PROC BuscarProducto
@Condicion VARCHAR(100)
AS
SELECT CodigoProducto AS Codigo,
Nombre,
Descripcion,
UnidadMedida AS 'Unidad de medida',
Costo,
PrecioUnitario AS 'Precio unitario',
FechaAlta AS 'Fecha de Alta',
Existencia,
PuntoReorden AS 'Punto de reorden',
UnidadesVendidas AS 'Unidades vendidas',
Merma,
ClaveDepartamento AS Departamento
FROM PRODUCTO WHERE Nombre LIKE @Condicion+'%' OR CodigoProducto LIKE @Condicion+'%' 
GO
CREATE PROCEDURE InsertarProducto
@CodigoProducto VARCHAR(5),
@Nombre VARCHAR(100),
@Descripcion VARCHAR(200),
@UnidadMedida VARCHAR(30),
@Costo FLOAT,
@PrecioUnitario FLOAT,
@FechaAlta DATE,
@Existencia INT,
@PuntoReorden INT,
@UnidadesVendidas INT,
@Merma INT,
@ClaveDepartamento VARCHAR(5)
AS
BEGIN
INSERT INTO PRODUCTO(CodigoProducto,Nombre,Descripcion,UnidadMedida,Costo,PrecioUnitario,FechaAlta,Existencia,PuntoReorden,UnidadesVendidas,Merma,ClaveDepartamento)
VALUES (@CodigoProducto,@Nombre,@Descripcion,@UnidadMedida,@Costo,@PrecioUnitario,@FechaAlta,@Existencia,@PuntoReorden,@UnidadesVendidas,@Merma,@ClaveDepartamento)
END
GO
CREATE PROCEDURE ActualizarProducto
@CodigoProducto VARCHAR(5),
@Nombre VARCHAR(100),
@Descripcion VARCHAR(200),
@UnidadMedida VARCHAR(30),
@Costo FLOAT,
@PrecioUnitario FLOAT,
@FechaAlta DATE,
@Existencia INT,
@PuntoReorden INT,
@UnidadesVendidas INT,
@Merma INT,
@ClaveDepartamento VARCHAR(5)
AS
BEGIN
UPDATE PRODUCTO
SET Nombre=@Nombre,Descripcion=@Descripcion,UnidadMedida=@UnidadMedida,Costo=@Costo,PrecioUnitario=@PrecioUnitario,FechaAlta=@FechaAlta,Existencia=@Existencia,PuntoReorden=@PuntoReorden,UnidadesVendidas=@UnidadesVendidas,Merma=@Merma,ClaveDepartamento=@ClaveDepartamento
WHERE CodigoProducto=@CodigoProducto
END
GO
CREATE PROCEDURE EliminarProducto
@CodigoProducto VARCHAR(5)
AS
BEGIN
UPDATE PRODUCTO_CAJERO
SET CodigoProducto=NULL 
WHERE CodigoProducto=@CodigoProducto
DELETE FROM PRODUCTO 
WHERE PRODUCTO.CodigoProducto=@CodigoProducto
END
GO

CREATE PROC BuscarVenta
@Condicion VARCHAR(100)
AS
SELECT NumeroRecibo AS 'Numero de venta',
Subtotal ,
Total ,
FechaVenta  AS 'Fecha de venta',
NumeroCaja  AS Caja,
Cambio,
NotaCredito_ID
FROM VENTA WHERE NumeroRecibo LIKE @Condicion+'%'
GO
CREATE PROC ConsultarVenta
@FechaVenta DATE,
@NumeroCaja INT
AS
SELECT NumeroRecibo AS 'Numero de venta',
Subtotal ,
Total ,
FechaVenta  AS 'Fecha de venta',
NumeroCaja  AS Caja,
Cambio,
NotaCredito_ID
FROM VENTA WHERE FechaVenta = @FechaVenta AND NumeroCaja = @NumeroCaja
GO
CREATE PROC InsertarVenta
@NumeroRecibo VARCHAR(5),
@Subtotal FLOAT,
@Total FLOAT,
@FechaVenta DATE,
@NumeroCaja INT,
@Cambio FLOAT,
@NotaCredito_ID VARCHAR(5)
AS
BEGIN
INSERT INTO VENTA(NumeroRecibo,Subtotal,Total,FechaVenta,NumeroCaja,Cambio,NotaCredito_ID)
VALUES (@NumeroRecibo,@Subtotal,@Total,@FechaVenta,@NumeroCaja,@Cambio,@NotaCredito_ID)
END
GO
CREATE PROC ActualizarVentas
@NumeroRecibo VARCHAR(5),
@NotaCredito_ID VARCHAR(5)
AS
BEGIN
UPDATE VENTA
SET NotaCredito_ID=@NotaCredito_ID
WHERE NumeroRecibo=@NumeroRecibo
END
GO
/*DELETE FROM NOTACREDITO where NotaCredito_ID='59410'
DELETE FROM PRODUCTO_NOTACREDITO where NotaCredito_ID='59410'
TRUNCATE TABLE VENTA_METODOPAGO
TRUNCATE TABLE PRODUCTO_VENTA

DELETE FROM VENTA WHERE NumeroRecibo='77572'
GO*/

CREATE PROC Buscar_PRODUCTO_VENTA
@NumeroRecibo VARCHAR(5)
AS
SELECT Cantidad ,
Subtotal ,
CodigoProducto AS 'Codigo de producto'
FROM PRODUCTO_VENTA WHERE NumeroRecibo = @NumeroRecibo
GO
CREATE PROC Buscar_PRODUCTO_NOTACREDITO
@NotaCredito_ID VARCHAR(5)
AS
SELECT CodigoProducto,
Merma,
Cantidad
FROM PRODUCTO_NOTACREDITO WHERE NotaCredito_ID = @NotaCredito_ID
GO
CREATE PROC Insertar_VENTA_METODOPAGO
@CantidadTotal FLOAT,
@NumeroRecibo VARCHAR(5),
@Pago_ID INT
AS
BEGIN
INSERT INTO VENTA_METODOPAGO(CantidadTotal,NumeroRecibo,Pago_ID)
VALUES (@CantidadTotal,@NumeroRecibo,@Pago_ID)
END
GO
CREATE PROC Insertar_PRODUCTO_VENTA
@Cantidad INT,
@Subtotal FLOAT,
@CodigoProducto VARCHAR(5),
@NumeroRecibo VARCHAR(5)
AS
BEGIN
INSERT INTO PRODUCTO_VENTA(Cantidad,Subtotal,CodigoProducto,NumeroRecibo)
VALUES (@Cantidad,@Subtotal,@CodigoProducto,@NumeroRecibo)
END
GO
CREATE PROC Insertar_PRODUCTO_NOTACREDITO
@CodigoProducto VARCHAR(5),
@NotaCredito_ID VARCHAR(5),
@Merma INT,
@Cantidad INT
AS
BEGIN
INSERT INTO PRODUCTO_NOTACREDITO(CodigoProducto,NotaCredito_ID,Merma,Cantidad)
VALUES (@CodigoProducto,@NotaCredito_ID,@Merma,@Cantidad)
END
GO
CREATE PROC PRODUCTO_CAJERO_HISTORIAL
@CodigoProducto VARCHAR(5),
@ClaveUsuario VARCHAR(5)
AS
BEGIN
INSERT INTO PRODUCTO_CAJERO(FechaCambio, ClaveUsuario, CodigoProducto)
VALUES (GETDATE(),@ClaveUsuario,@CodigoProducto)
END
GO
/*SELECT * FROM PRODUCTO_CAJERO
GO
TRUNCATE TABLE PRODUCTO_CAJERO
GO*/


CREATE PROC ConsultarNotas
AS
SELECT NotaCredito_ID AS 'Numero de nota',
Subtotal ,
Total,
FechaCreacion AS 'Fecha de creacion',
NumeroCaja AS Caja
FROM NOTACREDITO
GO
CREATE PROC BuscarNota
@Condicion VARCHAR(100)
AS
SELECT NotaCredito_ID AS 'Numero de nota',
Subtotal ,
Total,
FechaCreacion AS 'Fecha de creacion',
NumeroCaja AS Caja
FROM NOTACREDITO WHERE NotaCredito_ID LIKE @Condicion+'%'
GO
CREATE PROC BuscarNota2
@FechaCreacion DATE,
@NumeroCaja INT
AS
SELECT NotaCredito_ID AS 'Numero de nota',
Subtotal ,
Total,
FechaCreacion AS 'Fecha de creacion',
NumeroCaja AS Caja
FROM NOTACREDITO WHERE FechaCreacion = @FechaCreacion AND NumeroCaja = @NumeroCaja
GO
CREATE PROC InsertarNotas
@NotaCredito_ID VARCHAR(5),
@Subtotal FLOAT,
@Total FLOAT,
@FechaCreacion DATE,
@NumeroCaja INT
AS
BEGIN
INSERT INTO NOTACREDITO(NotaCredito_ID,Subtotal,Total,FechaCreacion,NumeroCaja)
VALUES (@NotaCredito_ID,@Subtotal,@Total,@FechaCreacion,@NumeroCaja)
END
GO


CREATE PROCEDURE Principal
AS
BEGIN
SELECT CodigoProducto AS Codigo,
Nombre,
Existencia,
PuntoReorden AS 'Punto de reorden'
FROM PRODUCTO WHERE Existencia<=PuntoReorden
END
GO
CREATE PROCEDURE ConsultarInventario
@ClaveDepartamento VARCHAR(5),
@Existencia INT,
@Agotados INT,
@ConMerma INT,
@Merma INT
AS
IF(@Agotados=1)
	IF(@ConMerma=1)
	BEGIN
	SELECT CodigoProducto AS Codigo,Nombre,Descripcion,UnidadMedida AS 'Unidad de medida',Costo,PrecioUnitario AS 'Precio unitario',FechaAlta AS 'Fecha de Alta',Existencia,
	PuntoReorden AS 'Punto de reorden',UnidadesVendidas AS 'Unidades vendidas',Merma,ClaveDepartamento AS Departamento
	FROM PRODUCTO WHERE ClaveDepartamento=@ClaveDepartamento 
	AND Existencia = 0
	AND Merma = @Merma
	END
	ELSE
		BEGIN
		SELECT CodigoProducto AS Codigo,Nombre,Descripcion,UnidadMedida AS 'Unidad de medida',Costo,PrecioUnitario AS 'Precio unitario',FechaAlta AS 'Fecha de Alta',Existencia,
		PuntoReorden AS 'Punto de reorden',UnidadesVendidas AS 'Unidades vendidas',Merma,ClaveDepartamento AS Departamento
		FROM PRODUCTO WHERE ClaveDepartamento=@ClaveDepartamento 
		AND Existencia = 0
		END
ELSE
	IF(@ConMerma=1)
	BEGIN
	SELECT CodigoProducto AS Codigo,Nombre,Descripcion,UnidadMedida AS 'Unidad de medida',Costo,PrecioUnitario AS 'Precio unitario',FechaAlta AS 'Fecha de Alta',Existencia,
	PuntoReorden AS 'Punto de reorden',UnidadesVendidas AS 'Unidades vendidas',Merma,ClaveDepartamento AS Departamento
	FROM PRODUCTO WHERE ClaveDepartamento=@ClaveDepartamento 
	AND Existencia >= @Existencia
	AND Merma = @Merma
	END
	ELSE
		BEGIN
		SELECT CodigoProducto AS Codigo,Nombre,Descripcion,UnidadMedida AS 'Unidad de medida',Costo,PrecioUnitario AS 'Precio unitario',FechaAlta AS 'Fecha de Alta',Existencia,
		PuntoReorden AS 'Punto de reorden',UnidadesVendidas AS 'Unidades vendidas',Merma,ClaveDepartamento AS Departamento
		FROM PRODUCTO WHERE ClaveDepartamento=@ClaveDepartamento 
		AND Existencia >= @Existencia
		END
GO

exec ConsultarCajero; 
exec InsertarCajero 'U1000','aaa','Jose Eduardo Perez Ramirez' , 'PEREOHNL080202', '20020208', '007867080202','eddy080202@gmail.com', '20151005',1
exec InsertarCajero 'U2000','123','Juan' , 'JUREOHNL080202', '20020802', '107867080202','eddy080202@gmail.com', '20150510',0
exec InsertarCajero 'U3000','123','Pepe' , 'ROREOHNL080202', '20020802', '307867080202','eddy080202@gmail.com', '20150510',1
exec EliminarCajero 'U1000'
exec ActualizarCajero 'U1000','aaa','Jose Eduardo Perez Ramirez' , 'PEREOHNL080202', '20020802', '007867080202','eddy080202@gmail.com', '20150510',1
exec BuscarCajero ''

exec InsertarCaja 1,1
exec InsertarCaja 2,1
exec InsertarCaja 3,1
exec InsertarCaja 4,1
exec InsertarCaja 5,1

exec InsertarProducto 'P00','Jamon FUD','Muy rico :P','gramos',43.00,43.00,'20221206',50,10,0,0,'D002'
exec InsertarProducto 'P01','Salchicha FUD','Muy rico :P','gramos',43.00,43.00,'20221206',50,10,0,0,'D002'
exec InsertarProducto 'P02','Queso FUD','Muy rico :P','gramos',43.00,43.00,'20221206',50,10,0,0,'D002'
exec InsertarProducto 'P03','Pan con queso','Es pan pero con queso','gramos',30.00,35.00,'20221206',50,10,0,0,'D001'
exec InsertarProducto 'P05','Cocacola','Es pan pero con queso','gramos',30.00,35.00,'20221206',50,10,0,0,'D001'
exec ActualizarProducto 'P05','CocacolaLight','Es pan pero con queso','gramos',30.00,35.00,'20221206',50,10,0,0,'D001'
exec BuscarProducto ''
exec EliminarProducto 'P05'

exec PRODUCTO_CAJERO_HISTORIAL 'P05','U1000'

exec InsertarDepartamento 'D000', 'Bebidas'
exec InsertarDepartamento 'D002', 'Carniceria'
exec InsertarNotas '-1',0,0,'20000101',1
exec BuscarNota ''

exec BuscarDepartamento ''

exec BuscarMetodoPago ''

exec BuscarVenta ''

GO