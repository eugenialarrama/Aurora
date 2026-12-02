/* ==========================================================
   Obligatorio Programacion II - AURORA (alquiler de equipamiento audiovisual)
   Script de creacion de la base de datos, tablas, restricciones y datos de prueba.
   Motor: SQL Server (LocalDB: (localdb)\MSSQLLocalDB)
   Ejecutar completo, una sola vez, sobre un servidor donde NO exista la base Aurora.
   ========================================================== */
IF DB_ID('Aurora') IS NULL
    CREATE DATABASE [Aurora]
GO
USE [Aurora]
GO
/****** Objeto: Table [dbo].[AsignacionUnidad] Fecha de script: 2/12/2026 14:49:23 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AsignacionUnidad](
	[idLineaContratacion] [int] NOT NULL,
	[idUnidad] [int] NOT NULL,
 CONSTRAINT [PK_AsignacionUnidad] PRIMARY KEY CLUSTERED 
(
	[idLineaContratacion] ASC,
	[idUnidad] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Cliente] Fecha de script: 2/12/2026 14:49:23 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Cliente](
	[id] [int] NOT NULL,
	[tipo] [varchar](20) NOT NULL,
	[nombre] [varchar](100) NOT NULL,
	[documento] [varchar](20) NOT NULL,
	[telefono] [varchar](30) NOT NULL,
	[email] [varchar](100) NOT NULL,
	[direccion] [varchar](150) NOT NULL,
	[activo] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Contratacion] Fecha de script: 2/12/2026 14:49:23 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Contratacion](
	[id] [int] NOT NULL,
	[fecha] [date] NOT NULL,
	[fechaInicio] [datetime] NOT NULL,
	[fechaFin] [datetime] NOT NULL,
	[importeTotal] [decimal](11, 2) NOT NULL,
	[idSolicitud] [int] NOT NULL,
 CONSTRAINT [PK_Contratacion] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Deposito] Fecha de script: 2/12/2026 14:49:23 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Deposito](
	[id] [int] NOT NULL,
	[nombre] [varchar](100) NOT NULL,
	[direccion] [varchar](150) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[DetalleDevolucion] Fecha de script: 2/12/2026 14:49:23 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DetalleDevolucion](
	[id] [int] NOT NULL,
	[idDevolucion] [int] NOT NULL,
	[idUnidad] [int] NOT NULL,
	[estado] [varchar](30) NOT NULL,
	[cargoAdicional] [decimal](11, 2) NOT NULL,
	[observacion] [varchar](200) NULL,
 CONSTRAINT [PK_DetalleDevolucion] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Devolucion] Fecha de script: 2/12/2026 14:49:23 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Devolucion](
	[id] [int] NOT NULL,
	[fecha] [date] NOT NULL,
	[idContratacion] [int] NOT NULL,
 CONSTRAINT [PK_Devolucion] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Evento] Fecha de script: 2/12/2026 14:49:23 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Evento](
	[id] [int] NOT NULL,
	[nombre] [varchar](100) NOT NULL,
	[fecha] [date] NOT NULL,
	[ubicacion] [varchar](150) NOT NULL,
	[horaInicio] [time](7) NOT NULL,
	[horaFin] [time](7) NOT NULL,
	[cantAsistentes] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[LineaContratacion] Fecha de script: 2/12/2026 14:49:23 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LineaContratacion](
	[id] [int] NOT NULL,
	[idContratacion] [int] NOT NULL,
	[idTipo] [int] NOT NULL,
	[cantidad] [int] NOT NULL,
	[importe] [decimal](11, 2) NOT NULL,
 CONSTRAINT [PK_LineaContratacion] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[LineaSolicitud] Fecha de script: 2/12/2026 14:49:23 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LineaSolicitud](
	[id] [int] NOT NULL,
	[idSolicitud] [int] NOT NULL,
	[idTipo] [int] NOT NULL,
	[cantidad] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Pago] Fecha de script: 2/12/2026 14:49:23 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Pago](
	[id] [int] NOT NULL,
	[fecha] [date] NOT NULL,
	[importe] [decimal](11, 2) NOT NULL,
	[idContratacion] [int] NOT NULL,
 CONSTRAINT [PK_Pago] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[SolicitudAlquiler] Fecha de script: 2/12/2026 14:49:23 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SolicitudAlquiler](
	[id] [int] NOT NULL,
	[fecha] [date] NOT NULL,
	[estado] [varchar](20) NOT NULL,
	[idCliente] [int] NOT NULL,
	[idEvento] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[TipoEquipamiento] Fecha de script: 2/12/2026 14:49:23 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TipoEquipamiento](
	[id] [int] NOT NULL,
	[nombre] [varchar](100) NOT NULL,
	[descripcion] [varchar](200) NOT NULL,
	[caracteristicas] [varchar](300) NOT NULL,
	[precioAlquiler] [decimal](10, 2) NOT NULL,
	[idDeposito] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[UnidadEquipamiento] Fecha de script: 2/12/2026 14:49:23 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UnidadEquipamiento](
	[id] [int] NOT NULL,
	[identificador] [varchar](50) NOT NULL,
	[estado] [varchar](30) NOT NULL,
	[idTipo] [int] NOT NULL,
	[idDeposito] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
INSERT [dbo].[AsignacionUnidad] ([idLineaContratacion], [idUnidad]) VALUES (1, 1)
INSERT [dbo].[AsignacionUnidad] ([idLineaContratacion], [idUnidad]) VALUES (2, 8)
INSERT [dbo].[AsignacionUnidad] ([idLineaContratacion], [idUnidad]) VALUES (3, 6)
INSERT [dbo].[AsignacionUnidad] ([idLineaContratacion], [idUnidad]) VALUES (4, 4)
INSERT [dbo].[AsignacionUnidad] ([idLineaContratacion], [idUnidad]) VALUES (5, 6)
INSERT [dbo].[AsignacionUnidad] ([idLineaContratacion], [idUnidad]) VALUES (6, 11)
INSERT [dbo].[AsignacionUnidad] ([idLineaContratacion], [idUnidad]) VALUES (6, 12)
INSERT [dbo].[AsignacionUnidad] ([idLineaContratacion], [idUnidad]) VALUES (7, 9)
GO
INSERT [dbo].[Cliente] ([id], [tipo], [nombre], [documento], [telefono], [email], [direccion], [activo]) VALUES (1, N'Particular', N'Eugenia Larrama', N'77657443', N'093478578', N'eugenialarrama@prueba.com', N'Juan Lacaze', 1)
INSERT [dbo].[Cliente] ([id], [tipo], [nombre], [documento], [telefono], [email], [direccion], [activo]) VALUES (2, N'Particular', N'Juan Gomez', N'54832748', N'09089837', N'juangomez13@gmail.com', N'Defensa 345', 0)
INSERT [dbo].[Cliente] ([id], [tipo], [nombre], [documento], [telefono], [email], [direccion], [activo]) VALUES (3, N'Empresa', N'Teleton', N'93854974867873', N'4555 8999', N'teleton@gmail.com', N'Montevideo', 1)
INSERT [dbo].[Cliente] ([id], [tipo], [nombre], [documento], [telefono], [email], [direccion], [activo]) VALUES (4, N'Empresa', N'CAMEC', N'948958778', N'093874578', N'camec@gmail.com', N'Ituzaingo 558', 1)
INSERT [dbo].[Cliente] ([id], [tipo], [nombre], [documento], [telefono], [email], [direccion], [activo]) VALUES (5, N'Organizacion', N'Municipio Rosario', N'974857875', N'093834757', N'municipiorosario@gmail.com', N'Sarandi 371', 1)
INSERT [dbo].[Cliente] ([id], [tipo], [nombre], [documento], [telefono], [email], [direccion], [activo]) VALUES (6, N'Empresa', N'CTC', N'287347458', N'45521865', N'ctcrosario@gmail.com', N'Rincon 232', 1)
INSERT [dbo].[Cliente] ([id], [tipo], [nombre], [documento], [telefono], [email], [direccion], [activo]) VALUES (7, N'Empresa', N'Genexus', N'98348575', N'092359856', N'genexus@gmail.com.uy', N'Av. Italia', 1)
INSERT [dbo].[Cliente] ([id], [tipo], [nombre], [documento], [telefono], [email], [direccion], [activo]) VALUES (8, N'Particular', N'Dua Lipa', N'985874874', N'09139548678', N'dualipa@gmail.com', N'EEUU', 1)
INSERT [dbo].[Cliente] ([id], [tipo], [nombre], [documento], [telefono], [email], [direccion], [activo]) VALUES (9, N'Particular', N'Jose Perez', N'42040942', N'099486735', N'joseperez@gmail.com.uy', N'Av. Artigas 234', 1)
INSERT [dbo].[Cliente] ([id], [tipo], [nombre], [documento], [telefono], [email], [direccion], [activo]) VALUES (10, N'Particular', N'Escuela 133', N'39845878', N'4555 8356', N'escuela133@gmail.com', N'Gral. Artigas 283', 1)
GO
INSERT [dbo].[Contratacion] ([id], [fecha], [fechaInicio], [fechaFin], [importeTotal], [idSolicitud]) VALUES (1, CAST(N'2026-11-27' AS Date), CAST(N'2026-12-06T18:00:00.000' AS DateTime), CAST(N'2026-12-06T23:30:00.000' AS DateTime), CAST(3000.00 AS Decimal(11, 2)), 8)
INSERT [dbo].[Contratacion] ([id], [fecha], [fechaInicio], [fechaFin], [importeTotal], [idSolicitud]) VALUES (2, CAST(N'2026-11-28' AS Date), CAST(N'2026-12-17T19:00:00.000' AS DateTime), CAST(N'2026-12-17T22:15:00.000' AS DateTime), CAST(3000.00 AS Decimal(11, 2)), 9)
INSERT [dbo].[Contratacion] ([id], [fecha], [fechaInicio], [fechaFin], [importeTotal], [idSolicitud]) VALUES (3, CAST(N'2026-11-28' AS Date), CAST(N'2026-12-20T18:00:00.000' AS DateTime), CAST(N'2026-12-20T23:59:00.000' AS DateTime), CAST(2500.00 AS Decimal(11, 2)), 10)
INSERT [dbo].[Contratacion] ([id], [fecha], [fechaInicio], [fechaFin], [importeTotal], [idSolicitud]) VALUES (4, CAST(N'2026-11-28' AS Date), CAST(N'2026-12-19T19:00:00.000' AS DateTime), CAST(N'2026-12-19T23:30:00.000' AS DateTime), CAST(5000.00 AS Decimal(11, 2)), 11)
INSERT [dbo].[Contratacion] ([id], [fecha], [fechaInicio], [fechaFin], [importeTotal], [idSolicitud]) VALUES (5, CAST(N'2026-12-02' AS Date), CAST(N'2026-12-10T20:00:00.000' AS DateTime), CAST(N'2026-12-11T05:00:00.000' AS DateTime), CAST(3400.00 AS Decimal(11, 2)), 13)
GO
INSERT [dbo].[Deposito] ([id], [nombre], [direccion]) VALUES (1, N'Deposito 1', N'Rosario')
INSERT [dbo].[Deposito] ([id], [nombre], [direccion]) VALUES (2, N'Deposito 2', N'Juan Lacaze')
INSERT [dbo].[Deposito] ([id], [nombre], [direccion]) VALUES (3, N'Deposito 3', N'Montevideo')
INSERT [dbo].[Deposito] ([id], [nombre], [direccion]) VALUES (4, N'Deposito 4', N'Colonia')
GO
INSERT [dbo].[DetalleDevolucion] ([id], [idDevolucion], [idUnidad], [estado], [cargoAdicional], [observacion]) VALUES (1, 1, 8, N'Con daños', CAST(500.00 AS Decimal(11, 2)), N'Lente roto')
INSERT [dbo].[DetalleDevolucion] ([id], [idDevolucion], [idUnidad], [estado], [cargoAdicional], [observacion]) VALUES (2, 2, 4, N'Con daños', CAST(500.00 AS Decimal(11, 2)), N'Luz no funciona')
INSERT [dbo].[DetalleDevolucion] ([id], [idDevolucion], [idUnidad], [estado], [cargoAdicional], [observacion]) VALUES (3, 2, 6, N'Correcta', CAST(0.00 AS Decimal(11, 2)), N'Funciona bien')
GO
INSERT [dbo].[Devolucion] ([id], [fecha], [idContratacion]) VALUES (1, CAST(N'2026-11-28' AS Date), 2)
INSERT [dbo].[Devolucion] ([id], [fecha], [idContratacion]) VALUES (2, CAST(N'2026-11-28' AS Date), 4)
GO
INSERT [dbo].[Evento] ([id], [nombre], [fecha], [ubicacion], [horaInicio], [horaFin], [cantAsistentes]) VALUES (1, N'Graduacion', CAST(N'2026-11-25' AS Date), N'Juan Lacaze', CAST(N'20:00:00' AS Time), CAST(N'22:00:00' AS Time), 200)
INSERT [dbo].[Evento] ([id], [nombre], [fecha], [ubicacion], [horaInicio], [horaFin], [cantAsistentes]) VALUES (2, N'Teleton 2026', CAST(N'2026-12-05' AS Date), N'Montevideo', CAST(N'12:00:00' AS Time), CAST(N'22:00:00' AS Time), 200)
INSERT [dbo].[Evento] ([id], [nombre], [fecha], [ubicacion], [horaInicio], [horaFin], [cantAsistentes]) VALUES (3, N'Recibimiento ', CAST(N'2026-12-19' AS Date), N'Rosario', CAST(N'19:00:00' AS Time), CAST(N'23:00:00' AS Time), 50)
INSERT [dbo].[Evento] ([id], [nombre], [fecha], [ubicacion], [horaInicio], [horaFin], [cantAsistentes]) VALUES (4, N'Fiesta de Camec', CAST(N'2026-12-18' AS Date), N'Cafe Fomento', CAST(N'20:00:00' AS Time), CAST(N'23:30:00' AS Time), 300)
INSERT [dbo].[Evento] ([id], [nombre], [fecha], [ubicacion], [horaInicio], [horaFin], [cantAsistentes]) VALUES (5, N'LucyAccesorios', CAST(N'2026-12-04' AS Date), N'Juan Lacaze', CAST(N'10:00:00' AS Time), CAST(N'14:00:00' AS Time), 11)
INSERT [dbo].[Evento] ([id], [nombre], [fecha], [ubicacion], [horaInicio], [horaFin], [cantAsistentes]) VALUES (6, N'Fiesta de la primavera', CAST(N'2026-12-04' AS Date), N'Rosario', CAST(N'12:00:00' AS Time), CAST(N'16:00:00' AS Time), 78)
INSERT [dbo].[Evento] ([id], [nombre], [fecha], [ubicacion], [horaInicio], [horaFin], [cantAsistentes]) VALUES (7, N'Fiesta de la primavera', CAST(N'2026-12-04' AS Date), N'Rosario', CAST(N'12:00:00' AS Time), CAST(N'16:00:00' AS Time), 100)
INSERT [dbo].[Evento] ([id], [nombre], [fecha], [ubicacion], [horaInicio], [horaFin], [cantAsistentes]) VALUES (8, N'Mi cumple', CAST(N'2026-12-06' AS Date), N'Juan Lacaze', CAST(N'18:00:00' AS Time), CAST(N'23:30:00' AS Time), 10)
INSERT [dbo].[Evento] ([id], [nombre], [fecha], [ubicacion], [horaInicio], [horaFin], [cantAsistentes]) VALUES (9, N'Fin de curso', CAST(N'2026-12-17' AS Date), N'Rosario', CAST(N'19:00:00' AS Time), CAST(N'22:15:00' AS Time), 10)
INSERT [dbo].[Evento] ([id], [nombre], [fecha], [ubicacion], [horaInicio], [horaFin], [cantAsistentes]) VALUES (10, N'Fiesta de navidad', CAST(N'2026-12-20' AS Date), N'Juan Lacaze', CAST(N'18:00:00' AS Time), CAST(N'23:59:00' AS Time), 250)
INSERT [dbo].[Evento] ([id], [nombre], [fecha], [ubicacion], [horaInicio], [horaFin], [cantAsistentes]) VALUES (11, N'Despedida fin de año', CAST(N'2026-12-19' AS Date), N'Montevideo', CAST(N'19:00:00' AS Time), CAST(N'23:30:00' AS Time), 30)
INSERT [dbo].[Evento] ([id], [nombre], [fecha], [ubicacion], [horaInicio], [horaFin], [cantAsistentes]) VALUES (12, N'Concierto Antel Arena', CAST(N'2027-01-15' AS Date), N'Montevideo', CAST(N'21:00:00' AS Time), CAST(N'01:00:00' AS Time), 10000)
INSERT [dbo].[Evento] ([id], [nombre], [fecha], [ubicacion], [horaInicio], [horaFin], [cantAsistentes]) VALUES (13, N'Juntada con amigos', CAST(N'2026-12-10' AS Date), N'Bar Zabala', CAST(N'20:00:00' AS Time), CAST(N'05:00:00' AS Time), 20)
INSERT [dbo].[Evento] ([id], [nombre], [fecha], [ubicacion], [horaInicio], [horaFin], [cantAsistentes]) VALUES (14, N'Fin de curso', CAST(N'2026-12-18' AS Date), N'Rosario', CAST(N'18:00:00' AS Time), CAST(N'00:00:00' AS Time), 20)
INSERT [dbo].[Evento] ([id], [nombre], [fecha], [ubicacion], [horaInicio], [horaFin], [cantAsistentes]) VALUES (15, N'Fiesta fin de curso', CAST(N'2026-12-11' AS Date), N'Rosario', CAST(N'19:00:00' AS Time), CAST(N'21:00:00' AS Time), 150)
GO
INSERT [dbo].[LineaContratacion] ([id], [idContratacion], [idTipo], [cantidad], [importe]) VALUES (1, 1, 1, 1, CAST(3000.00 AS Decimal(11, 2)))
INSERT [dbo].[LineaContratacion] ([id], [idContratacion], [idTipo], [cantidad], [importe]) VALUES (2, 2, 1, 1, CAST(3000.00 AS Decimal(11, 2)))
INSERT [dbo].[LineaContratacion] ([id], [idContratacion], [idTipo], [cantidad], [importe]) VALUES (3, 3, 3, 1, CAST(2500.00 AS Decimal(11, 2)))
INSERT [dbo].[LineaContratacion] ([id], [idContratacion], [idTipo], [cantidad], [importe]) VALUES (4, 4, 2, 1, CAST(2500.00 AS Decimal(11, 2)))
INSERT [dbo].[LineaContratacion] ([id], [idContratacion], [idTipo], [cantidad], [importe]) VALUES (5, 4, 3, 1, CAST(2500.00 AS Decimal(11, 2)))
INSERT [dbo].[LineaContratacion] ([id], [idContratacion], [idTipo], [cantidad], [importe]) VALUES (6, 5, 4, 2, CAST(400.00 AS Decimal(11, 2)))
INSERT [dbo].[LineaContratacion] ([id], [idContratacion], [idTipo], [cantidad], [importe]) VALUES (7, 5, 1, 1, CAST(3000.00 AS Decimal(11, 2)))
GO
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (1, 2, 1, 3)
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (2, 3, 2, 1)
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (3, 4, 1, 5)
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (4, 5, 3, 2)
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (5, 6, 3, 2)
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (6, 7, 2, 1)
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (7, 8, 1, 1)
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (8, 9, 1, 1)
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (9, 10, 3, 1)
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (10, 11, 2, 1)
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (11, 11, 3, 1)
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (12, 12, 3, 1)
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (13, 13, 4, 2)
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (14, 13, 1, 1)
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (15, 12, 5, 1)
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (16, 14, 3, 1)
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (17, 14, 2, 1)
INSERT [dbo].[LineaSolicitud] ([id], [idSolicitud], [idTipo], [cantidad]) VALUES (18, 15, 2, 1)
GO
INSERT [dbo].[Pago] ([id], [fecha], [importe], [idContratacion]) VALUES (1, CAST(N'2026-11-28' AS Date), CAST(5500.00 AS Decimal(11, 2)), 4)
GO
INSERT [dbo].[SolicitudAlquiler] ([id], [fecha], [estado], [idCliente], [idEvento]) VALUES (1, CAST(N'2026-11-21' AS Date), N'Rechazada', 1, 1)
INSERT [dbo].[SolicitudAlquiler] ([id], [fecha], [estado], [idCliente], [idEvento]) VALUES (2, CAST(N'2026-11-27' AS Date), N'Aceptada', 3, 2)
INSERT [dbo].[SolicitudAlquiler] ([id], [fecha], [estado], [idCliente], [idEvento]) VALUES (3, CAST(N'2026-11-27' AS Date), N'Cancelada', 1, 3)
INSERT [dbo].[SolicitudAlquiler] ([id], [fecha], [estado], [idCliente], [idEvento]) VALUES (4, CAST(N'2026-11-27' AS Date), N'Rechazada', 4, 4)
INSERT [dbo].[SolicitudAlquiler] ([id], [fecha], [estado], [idCliente], [idEvento]) VALUES (5, CAST(N'2026-11-27' AS Date), N'Cancelada', 1, 5)
INSERT [dbo].[SolicitudAlquiler] ([id], [fecha], [estado], [idCliente], [idEvento]) VALUES (6, CAST(N'2026-11-27' AS Date), N'Aceptada', 5, 6)
INSERT [dbo].[SolicitudAlquiler] ([id], [fecha], [estado], [idCliente], [idEvento]) VALUES (7, CAST(N'2026-11-27' AS Date), N'Cancelada', 5, 7)
INSERT [dbo].[SolicitudAlquiler] ([id], [fecha], [estado], [idCliente], [idEvento]) VALUES (8, CAST(N'2026-11-27' AS Date), N'Cancelada', 1, 8)
INSERT [dbo].[SolicitudAlquiler] ([id], [fecha], [estado], [idCliente], [idEvento]) VALUES (9, CAST(N'2026-11-28' AS Date), N'Finalizada', 6, 9)
INSERT [dbo].[SolicitudAlquiler] ([id], [fecha], [estado], [idCliente], [idEvento]) VALUES (10, CAST(N'2026-11-28' AS Date), N'Aceptada', 7, 10)
INSERT [dbo].[SolicitudAlquiler] ([id], [fecha], [estado], [idCliente], [idEvento]) VALUES (11, CAST(N'2026-11-28' AS Date), N'Finalizada', 7, 11)
INSERT [dbo].[SolicitudAlquiler] ([id], [fecha], [estado], [idCliente], [idEvento]) VALUES (12, CAST(N'2026-11-30' AS Date), N'Pendiente', 8, 12)
INSERT [dbo].[SolicitudAlquiler] ([id], [fecha], [estado], [idCliente], [idEvento]) VALUES (13, CAST(N'2026-12-02' AS Date), N'Aceptada', 9, 13)
INSERT [dbo].[SolicitudAlquiler] ([id], [fecha], [estado], [idCliente], [idEvento]) VALUES (14, CAST(N'2026-12-02' AS Date), N'Pendiente', 6, 14)
INSERT [dbo].[SolicitudAlquiler] ([id], [fecha], [estado], [idCliente], [idEvento]) VALUES (15, CAST(N'2026-12-02' AS Date), N'Pendiente', 10, 15)
GO
INSERT [dbo].[TipoEquipamiento] ([id], [nombre], [descripcion], [caracteristicas], [precioAlquiler], [idDeposito]) VALUES (1, N'Cámaras de video y fotografía', N'Captura de imágenes y video para eventos, transmisiones en vivo, grabaciones y producciones audiovisuales', N'Resolución HD, Full HD o 4K', CAST(3000.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[TipoEquipamiento] ([id], [nombre], [descripcion], [caracteristicas], [precioAlquiler], [idDeposito]) VALUES (2, N'Iluminación', N'Permite ambientar espacios, iluminar escenarios, destacar personas y generar efectos visuales', N'Luces LED, RGB/RGBW, focos PAR, moving heads, intensidad regulable, cambios de color y control DMX', CAST(2500.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[TipoEquipamiento] ([id], [nombre], [descripcion], [caracteristicas], [precioAlquiler], [idDeposito]) VALUES (3, N'Proyectores', N'Equipos de proyección para presentaciones, aulas o auditorios', N'DLP, 3LCD, LED, láser o LCOS', CAST(2500.00 AS Decimal(10, 2)), 3)
INSERT [dbo].[TipoEquipamiento] ([id], [nombre], [descripcion], [caracteristicas], [precioAlquiler], [idDeposito]) VALUES (4, N'Cables', N'Estandares, analogicos, digitales', N'Cables HDMI, XLR, RCA, USB-C, VGA, DisplayPort', CAST(200.00 AS Decimal(10, 2)), 2)
INSERT [dbo].[TipoEquipamiento] ([id], [nombre], [descripcion], [caracteristicas], [precioAlquiler], [idDeposito]) VALUES (5, N'Micrófonos', N'De mano, inalámbricos, cañón', N'Con cable, inalámbricos, de sobremesa', CAST(360.00 AS Decimal(10, 2)), 1)
INSERT [dbo].[TipoEquipamiento] ([id], [nombre], [descripcion], [caracteristicas], [precioAlquiler], [idDeposito]) VALUES (6, N'Tripodes', N'Para fotografia, video y viajes', N'De aluminio, maxima estabilidad', CAST(500.00 AS Decimal(10, 2)), 2)
INSERT [dbo].[TipoEquipamiento] ([id], [nombre], [descripcion], [caracteristicas], [precioAlquiler], [idDeposito]) VALUES (7, N'Altavoces y sistemas de sonido', N'Equipos para reforzar la voz o la música en salas, aulas o eventos.', N'Portátiles, inalámbricos, barras de sonido, de torre', CAST(8000.00 AS Decimal(10, 2)), 4)
GO
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (0, N'Proyector1', N'Disponible', 3, 1)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (1, N'Camara1', N'Fuera de servicio', 1, 1)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (4, N'LuzLed1', N'Fuera de servicio', 2, 1)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (6, N'ProyectorDLP', N'Disponible', 3, 2)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (7, N'ProyectorLCD', N'Disponible', 3, 2)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (8, N'Camara2', N'Fuera de servicio', 1, 2)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (9, N'Camara3', N'Disponible', 1, 2)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (10, N'LuzLed2', N'Disponible', 2, 2)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (11, N'CableHDMI1', N'Disponible', 4, 3)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (12, N'CableHDMI2', N'Disponible', 4, 1)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (13, N'Parlante1', N'Disponible', 7, 4)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (14, N'Parlante2', N'Disponible', 7, 4)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (15, N'Camara4', N'Disponible', 1, 4)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (16, N'Microfono1', N'Disponible', 5, 3)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (17, N'Microfono2', N'Disponible', 5, 1)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (18, N'CableLargo1', N'Disponible', 4, 2)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (19, N'Cablecorto1', N'Disponible', 4, 1)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (20, N'CableLargo2', N'Disponible', 4, 2)
INSERT [dbo].[UnidadEquipamiento] ([id], [identificador], [estado], [idTipo], [idDeposito]) VALUES (21, N'LuzColor1', N'Disponible', 2, 2)
GO
/****** Objeto: Index [UQ_Contratacion_Solicitud] Fecha de script: 2/12/2026 14:49:23 ******/
ALTER TABLE [dbo].[Contratacion] ADD  CONSTRAINT [UQ_Contratacion_Solicitud] UNIQUE NONCLUSTERED 
(
	[idSolicitud] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Objeto: Index [UQ_Devolucion_Contratacion] Fecha de script: 2/12/2026 14:49:23 ******/
ALTER TABLE [dbo].[Devolucion] ADD  CONSTRAINT [UQ_Devolucion_Contratacion] UNIQUE NONCLUSTERED 
(
	[idContratacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Objeto: Index [UQ_Pago_Contratacion] Fecha de script: 2/12/2026 14:49:23 ******/
ALTER TABLE [dbo].[Pago] ADD  CONSTRAINT [UQ_Pago_Contratacion] UNIQUE NONCLUSTERED 
(
	[idContratacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Objeto: Index [UQ__UnidadEq__C83612B07602591B] Fecha de script: 2/12/2026 14:49:23 ******/
ALTER TABLE [dbo].[UnidadEquipamiento] ADD UNIQUE NONCLUSTERED 
(
	[identificador] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[AsignacionUnidad]  WITH CHECK ADD  CONSTRAINT [FK_Asignacion_Linea] FOREIGN KEY([idLineaContratacion])
REFERENCES [dbo].[LineaContratacion] ([id])
GO
ALTER TABLE [dbo].[AsignacionUnidad] CHECK CONSTRAINT [FK_Asignacion_Linea]
GO
ALTER TABLE [dbo].[AsignacionUnidad]  WITH CHECK ADD  CONSTRAINT [FK_Asignacion_Unidad] FOREIGN KEY([idUnidad])
REFERENCES [dbo].[UnidadEquipamiento] ([id])
GO
ALTER TABLE [dbo].[AsignacionUnidad] CHECK CONSTRAINT [FK_Asignacion_Unidad]
GO
ALTER TABLE [dbo].[Contratacion]  WITH CHECK ADD  CONSTRAINT [FK_Contratacion_Solicitud] FOREIGN KEY([idSolicitud])
REFERENCES [dbo].[SolicitudAlquiler] ([id])
GO
ALTER TABLE [dbo].[Contratacion] CHECK CONSTRAINT [FK_Contratacion_Solicitud]
GO
ALTER TABLE [dbo].[DetalleDevolucion]  WITH CHECK ADD  CONSTRAINT [FK_Detalle_Devolucion] FOREIGN KEY([idDevolucion])
REFERENCES [dbo].[Devolucion] ([id])
GO
ALTER TABLE [dbo].[DetalleDevolucion] CHECK CONSTRAINT [FK_Detalle_Devolucion]
GO
ALTER TABLE [dbo].[DetalleDevolucion]  WITH CHECK ADD  CONSTRAINT [FK_Detalle_Unidad] FOREIGN KEY([idUnidad])
REFERENCES [dbo].[UnidadEquipamiento] ([id])
GO
ALTER TABLE [dbo].[DetalleDevolucion] CHECK CONSTRAINT [FK_Detalle_Unidad]
GO
ALTER TABLE [dbo].[Devolucion]  WITH CHECK ADD  CONSTRAINT [FK_Devolucion_Contratacion] FOREIGN KEY([idContratacion])
REFERENCES [dbo].[Contratacion] ([id])
GO
ALTER TABLE [dbo].[Devolucion] CHECK CONSTRAINT [FK_Devolucion_Contratacion]
GO
ALTER TABLE [dbo].[LineaContratacion]  WITH CHECK ADD  CONSTRAINT [FK_LineaContratacion_Contratacion] FOREIGN KEY([idContratacion])
REFERENCES [dbo].[Contratacion] ([id])
GO
ALTER TABLE [dbo].[LineaContratacion] CHECK CONSTRAINT [FK_LineaContratacion_Contratacion]
GO
ALTER TABLE [dbo].[LineaContratacion]  WITH CHECK ADD  CONSTRAINT [FK_LineaContratacion_Tipo] FOREIGN KEY([idTipo])
REFERENCES [dbo].[TipoEquipamiento] ([id])
GO
ALTER TABLE [dbo].[LineaContratacion] CHECK CONSTRAINT [FK_LineaContratacion_Tipo]
GO
ALTER TABLE [dbo].[LineaSolicitud]  WITH CHECK ADD FOREIGN KEY([idSolicitud])
REFERENCES [dbo].[SolicitudAlquiler] ([id])
GO
ALTER TABLE [dbo].[LineaSolicitud]  WITH CHECK ADD FOREIGN KEY([idTipo])
REFERENCES [dbo].[TipoEquipamiento] ([id])
GO
ALTER TABLE [dbo].[Pago]  WITH CHECK ADD  CONSTRAINT [FK_Pago_Contratacion] FOREIGN KEY([idContratacion])
REFERENCES [dbo].[Contratacion] ([id])
GO
ALTER TABLE [dbo].[Pago] CHECK CONSTRAINT [FK_Pago_Contratacion]
GO
ALTER TABLE [dbo].[SolicitudAlquiler]  WITH CHECK ADD FOREIGN KEY([idCliente])
REFERENCES [dbo].[Cliente] ([id])
GO
ALTER TABLE [dbo].[SolicitudAlquiler]  WITH CHECK ADD FOREIGN KEY([idEvento])
REFERENCES [dbo].[Evento] ([id])
GO
ALTER TABLE [dbo].[TipoEquipamiento]  WITH CHECK ADD FOREIGN KEY([idDeposito])
REFERENCES [dbo].[Deposito] ([id])
GO
ALTER TABLE [dbo].[UnidadEquipamiento]  WITH CHECK ADD FOREIGN KEY([idDeposito])
REFERENCES [dbo].[Deposito] ([id])
GO
ALTER TABLE [dbo].[UnidadEquipamiento]  WITH CHECK ADD FOREIGN KEY([idTipo])
REFERENCES [dbo].[TipoEquipamiento] ([id])
GO
ALTER TABLE [dbo].[Contratacion]  WITH CHECK ADD  CONSTRAINT [CK_Contratacion_Fechas] CHECK  (([fechaFin]>[fechaInicio]))
GO
ALTER TABLE [dbo].[Contratacion] CHECK CONSTRAINT [CK_Contratacion_Fechas]
GO
ALTER TABLE [dbo].[Contratacion]  WITH CHECK ADD  CONSTRAINT [CK_Contratacion_Importe] CHECK  (([importeTotal]>=(0)))
GO
ALTER TABLE [dbo].[Contratacion] CHECK CONSTRAINT [CK_Contratacion_Importe]
GO
ALTER TABLE [dbo].[DetalleDevolucion]  WITH CHECK ADD  CONSTRAINT [CK_Detalle_Cargo] CHECK  (([cargoAdicional]>=(0)))
GO
ALTER TABLE [dbo].[DetalleDevolucion] CHECK CONSTRAINT [CK_Detalle_Cargo]
GO
ALTER TABLE [dbo].[DetalleDevolucion]  WITH CHECK ADD  CONSTRAINT [CK_Detalle_Estado] CHECK  (([estado]='Requiere mantenimiento' OR [estado]='Faltante' OR [estado]='Con daños' OR [estado]='Correcta'))
GO
ALTER TABLE [dbo].[DetalleDevolucion] CHECK CONSTRAINT [CK_Detalle_Estado]
GO
ALTER TABLE [dbo].[LineaContratacion]  WITH CHECK ADD  CONSTRAINT [CK_LineaContratacion_Cantidad] CHECK  (([cantidad]>(0)))
GO
ALTER TABLE [dbo].[LineaContratacion] CHECK CONSTRAINT [CK_LineaContratacion_Cantidad]
GO
ALTER TABLE [dbo].[Pago]  WITH CHECK ADD  CONSTRAINT [CK_Pago_Importe] CHECK  (([importe]>=(0)))
GO
ALTER TABLE [dbo].[Pago] CHECK CONSTRAINT [CK_Pago_Importe]
GO
