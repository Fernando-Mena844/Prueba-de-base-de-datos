create database Prueba_Banco
go
use Prueba_Banco
go

create table Cliente(
idCliente int identity (1,1) primary key,
nombreCliente varchar (70) not null,
direccionCliente varchar (100) not null,
telefonoCliente char (9) not null)
go

create table Cuenta(
idCuenta int identity (1,1) primary key,
cliente_id int not null,
foreign key (cliente_id) references Cliente(idCliente),
tipoCuenta varchar (30) not null,
saldoCuenta decimal (10,2) not null)
go

create table Transaccion(
idTransaccion int identity (1,1) primary key,
cuenta_id int not null,
foreign key (cuenta_id) references Cuenta(idCuenta),
montoTransaccion decimal (10,2) not null,
fechaTransacción date default getdate(),
tipoTransaccion varchar (50) not null)
go

select idCliente, nombreCliente, direccionCliente, telefonoCliente from Cliente
select *froM Cuenta
insert into Cliente values ('Fernando Mena', 'Santísima Trinidad, San Salvador', '0000-0000'), ('Betty Carranza', 'Santísima Trinidad, San Salvador', '0000-0001'), ('Teresa de Carranza', 'Col. 14 de Diciembre, Sonsonate', '0000-0002')

insert into Cuenta values (1, 'Ahorro', 500.00), (2, 'Corriente', 600.00), (3, 'Inversión', 10000.00)

select c.idCuenta, cl.nombreCliente as Cliente, c.tipoCuenta as [Tipo de cuenta], c.saldoCuenta [Saldo de la cuenta] from Cuenta c
inner join Cliente cl on c.cliente_id=cl.idCliente
SELECT * FROM Cliente;


select c.idCuenta, cl.nombreCliente, c.tipoCuenta, c.saldoCuenta from Cuenta c inner join Cliente cl on c.cliente_id=cl.idCliente
select *from Transaccion
insert into Transaccion values (1, 50.00, getdate(), 'Retiro'), (2, 20.00, getdate(), 'Depósito'), (3, 200.00, getdate(), 'Transferencia')

select cl.nombreCliente as Cliente, t.montoTransaccion as [Monto de la transacción], t.tipoTransaccion as [Tipo de transacción], t.fechaTransacción as [Fecha de la transacción ]from  Transaccion T inner join Cuenta c on c.idCuenta=t.cuenta_id inner join Cliente cl on cl.idCliente=c.cliente_id