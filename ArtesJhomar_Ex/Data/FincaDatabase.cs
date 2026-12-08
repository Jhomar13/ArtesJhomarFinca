using ArtesJhomar_Ex.Models;
using Dapper;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtesJhomar_Ex.Data
{
    public class FincaDatabase
    {
        private readonly string _connectionString;

        public FincaDatabase()
        {
            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "finca.db"
            );

            _connectionString = $"Data Source={dbPath};Foreign Keys=True";

            CrearTablas();
        }

        private SqliteConnection ObtenerConexion()
        {
            return new SqliteConnection(_connectionString);
        }

        private void CrearTablas()
        {
            using var conexion = ObtenerConexion();
            conexion.Open();

            string sqlVariedad = @"
                CREATE TABLE IF NOT EXISTS Variedad (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre TEXT NOT NULL,
                    Color TEXT NOT NULL,
                    LongitudMinCm REAL NOT NULL,
                    LongitudMaxCm REAL NOT NULL
                );";

            string sqlCaja = @"
                CREATE TABLE IF NOT EXISTS Caja (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Cliente TEXT NOT NULL,
                    TipoCaja TEXT NOT NULL CHECK (TipoCaja IN ('QB', 'HB')),
                    CodigoEtiqueta TEXT NOT NULL UNIQUE,
                    Estado TEXT NOT NULL DEFAULT 'Armando'
                        CHECK (Estado IN ('Armando', 'Cerrada')),
                    FechaCierre TEXT NULL
                );";

            string sqlBonche = @"
                CREATE TABLE IF NOT EXISTS Bonche (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CajaId INTEGER NOT NULL,
                    VariedadId INTEGER NOT NULL,
                    Bloque TEXT NOT NULL,
                    Cosechador TEXT NOT NULL,
                    Tallos INTEGER NOT NULL,
                    LongitudCm REAL NOT NULL,
                    Rechazado INTEGER NOT NULL DEFAULT 0,
                    CausaRechazo TEXT,
                    FOREIGN KEY (CajaId) REFERENCES Caja(Id),
                    FOREIGN KEY (VariedadId) REFERENCES Variedad(Id)
                );";

            conexion.Execute(sqlVariedad);
            conexion.Execute(sqlCaja);
            conexion.Execute(sqlBonche);

            string sqlHistorial = @"
            CREATE TABLE IF NOT EXISTS HistorialReapertura (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CajaId INTEGER NOT NULL,
                Motivo TEXT NOT NULL,
                FechaReapertura TEXT NOT NULL,
                FOREIGN KEY (CajaId) REFERENCES Caja(Id)
            );";

            conexion.Execute(sqlHistorial);

        }

        // CREAR VARIEDAD
        public int InsertarVariedad(Variedad variedad)
        {
            using var conexion = ObtenerConexion();

            string sql = @"
                INSERT INTO Variedad
                (Nombre, Color, LongitudMinCm, LongitudMaxCm)
                VALUES
                (@Nombre, @Color, @LongitudMinCm, @LongitudMaxCm);

                SELECT last_insert_rowid();";

            return conexion.ExecuteScalar<int>(sql, variedad);
        }

        // LEER TODAS LAS VARIEDADES
        public List<Variedad> LeerVariedades()
        {
            using var conexion = ObtenerConexion();

            string sql = "SELECT * FROM Variedad ORDER BY Nombre";

            return conexion.Query<Variedad>(sql).ToList();
        }

        // LEER VARIEDAD POR ID
        public Variedad LeerVariedadPorId(int id)
        {
            using var conexion = ObtenerConexion();

            string sql = "SELECT * FROM Variedad WHERE Id = @Id";

            return conexion.QueryFirstOrDefault<Variedad>(
                sql, new { Id = id }
            );
        }

        // ACTUALIZAR VARIEDAD
        public bool ActualizarVariedad(Variedad variedad)
        {
            using var conexion = ObtenerConexion();

            string sql = @"
                UPDATE Variedad SET
                    Nombre = @Nombre,
                    Color = @Color,
                    LongitudMinCm = @LongitudMinCm,
                    LongitudMaxCm = @LongitudMaxCm
                WHERE Id = @Id";

            return conexion.Execute(sql, variedad) > 0;
        }

        // ELIMINAR VARIEDAD
        public bool EliminarVariedad(int id)
        {
            using var conexion = ObtenerConexion();

            string sql = "DELETE FROM Variedad WHERE Id = @Id";

            return conexion.Execute(sql, new { Id = id }) > 0;
        }

        // ===============================
        // CRUD DE CAJAS
        // ===============================

        // CREAR CAJA
        public int InsertarCaja(Caja caja)
        {
            using var conexion = ObtenerConexion();

            string sql = @"
        INSERT INTO Caja
        (Cliente, TipoCaja, CodigoEtiqueta, Estado, FechaCierre)
        VALUES
        (@Cliente, @TipoCaja, @CodigoEtiqueta, @Estado, @FechaCierre);

        SELECT last_insert_rowid();";

            return conexion.ExecuteScalar<int>(sql, caja);
        }

        // LEER TODAS LAS CAJAS
        public List<Caja> LeerCajas()
        {
            using var conexion = ObtenerConexion();

            string sql = "SELECT * FROM Caja ORDER BY Id DESC";

            return conexion.Query<Caja>(sql).ToList();
        }

        // LEER CAJA POR ID
        public Caja LeerCajaPorId(int id)
        {
            using var conexion = ObtenerConexion();

            string sql = "SELECT * FROM Caja WHERE Id = @Id";

            return conexion.QueryFirstOrDefault<Caja>(
                sql, new { Id = id }
            );
        }

        // ACTUALIZAR CAJA
        // Solo permite modificar cajas que estén armándose
        public bool ActualizarCaja(Caja caja)
        {
            using var conexion = ObtenerConexion();

            string sql = @"
        UPDATE Caja SET
            Cliente = @Cliente,
            TipoCaja = @TipoCaja,
            CodigoEtiqueta = @CodigoEtiqueta
        WHERE Id = @Id AND Estado = 'Armando'";

            return conexion.Execute(sql, caja) > 0;
        }

        // ELIMINAR CAJA
        public bool EliminarCaja(int id)
        {
            using var conexion = ObtenerConexion();

            string sql = @"
        DELETE FROM Caja
        WHERE Id = @Id AND Estado = 'Armando'
        AND NOT EXISTS (
            SELECT 1 FROM Bonche WHERE CajaId = @Id
        )";

            return conexion.Execute(sql, new { Id = id }) > 0;
        }
        // LEER BONCHES POR CAJA
        public List<Bonche> LeerBonchesPorCaja(int cajaId)
        {
            using var conexion = ObtenerConexion();

            string sql = @"
        SELECT *
        FROM Bonche
        WHERE CajaId = @CajaId
        ORDER BY Id DESC";

            return conexion.Query<Bonche>(
                sql, new { CajaId = cajaId }
            ).ToList();
        }

        // =========================
        // CRUD DE BONCHES
        // =========================

        // INSERTAR BONCHE
        public int InsertarBonche(Bonche bonche)
        {
            using var conexion = ObtenerConexion();

            string sql = @"
                INSERT INTO Bonche
                (CajaId, VariedadId, Bloque, Cosechador,
                 Tallos, LongitudCm, Rechazado, CausaRechazo)
                VALUES
                (@CajaId, @VariedadId, @Bloque, @Cosechador,
                 @Tallos, @LongitudCm, @Rechazado, @CausaRechazo);

                SELECT last_insert_rowid();";

            return conexion.ExecuteScalar<int>(sql, bonche);
        }

        // LEER BONCHE POR ID
        public Bonche LeerBonchePorId(int id)
        {
            using var conexion = ObtenerConexion();

            string sql = "SELECT * FROM Bonche WHERE Id = @Id";

            return conexion.QueryFirstOrDefault<Bonche>(
                sql, new { Id = id }
            );
        }

        // ACTUALIZAR BONCHE
        public bool ActualizarBonche(Bonche bonche)
        {
            using var conexion = ObtenerConexion();

            string sql = @"
                UPDATE Bonche SET
                    VariedadId = @VariedadId,
                    Bloque = @Bloque,
                    Cosechador = @Cosechador,
                    Tallos = @Tallos,
                    LongitudCm = @LongitudCm,
                    Rechazado = @Rechazado,
                    CausaRechazo = @CausaRechazo
                WHERE Id = @Id
                AND CajaId = @CajaId";

            return conexion.Execute(sql, bonche) > 0;
        }

        // ELIMINAR BONCHE
        public bool EliminarBonche(int id)
        {
            using var conexion = ObtenerConexion();

            string sql = @"
                DELETE FROM Bonche
                WHERE Id = @Id";

            return conexion.Execute(sql, new { Id = id }) > 0;
        }

        // CONTAR BONCHES ACEPTADOS
        public int ContarBonchesAceptados(
            int cajaId, int? excluirBoncheId = null)
        {
            using var conexion = ObtenerConexion();

            string sql = @"
                SELECT COUNT(*)
                FROM Bonche
                WHERE CajaId = @CajaId
                AND Rechazado = 0
                AND (@ExcluirId IS NULL OR Id != @ExcluirId)";

            return conexion.ExecuteScalar<int>(sql, new
            {
                CajaId = cajaId,
                ExcluirId = excluirBoncheId
            });
        }

        public void InsertarHistorialReapertura(
            int cajaId, string motivo)
        {
            using var conexion = ObtenerConexion();

            string sql = @"
        INSERT INTO HistorialReapertura
        (CajaId, Motivo, FechaReapertura)
        VALUES
        (@CajaId, @Motivo, @FechaReapertura);";

            conexion.Execute(sql, new
            {
                CajaId = cajaId,
                Motivo = motivo,
                FechaReapertura = DateTime.Now
            });
        }

        public List<dynamic> LeerReporteRechazos()
        {
            using var conexion = ObtenerConexion();

            string sql = @"
        SELECT
            B.Id,
            C.CodigoEtiqueta,
            C.Cliente,
            C.TipoCaja,
            B.VariedadId,
            B.Bloque,
            B.Cosechador,
            B.Tallos,
            B.LongitudCm,
            B.CausaRechazo
        FROM Bonche B
        INNER JOIN Caja C ON B.CajaId = C.Id
        WHERE B.Rechazado = 1
        ORDER BY B.Id DESC;";

            return conexion.Query<dynamic>(sql).ToList();
        }



    }

}
