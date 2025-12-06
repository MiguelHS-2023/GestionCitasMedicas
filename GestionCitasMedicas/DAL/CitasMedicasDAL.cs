using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using GestionCitasMedicas.Models;

namespace GestionCitasMedicas.DAL
{
    public class CitasMedicasDAL
    {
        private string connectionString;

        public CitasMedicasDAL()
        {
            connectionString = ConfigurationManager.ConnectionStrings["CitasMedicasConnection"].ConnectionString;
        }

        // ===== MÉTODOS DE USUARIO =====

        public Usuario ValidarUsuario(string username, string password)
        {
            Usuario usuario = null;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT UsuarioId, Username, Rol, Email FROM Usuario WHERE Username = @Username AND Password = @Password";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    usuario = new Usuario
                    {
                        UsuarioId = (int)reader["UsuarioId"],
                        Username = reader["Username"].ToString(),
                        Rol = reader["Rol"].ToString(),
                        Email = reader["Email"].ToString()
                    };
                }
            }
            return usuario;
        }

        public bool CrearUsuario(Usuario usuario)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Usuario (Username, Password, Rol, Email) VALUES (@Username, @Password, @Rol, @Email)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", usuario.Username);
                cmd.Parameters.AddWithValue("@Password", usuario.Password);
                cmd.Parameters.AddWithValue("@Rol", usuario.Rol);
                cmd.Parameters.AddWithValue("@Email", usuario.Email);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public int ObtenerUltimoUsuarioId()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MAX(UsuarioId) FROM Usuario";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
        }

        // ===== MÉTODOS DE DOCTOR =====

        public bool CrearDoctor(Doctor doctor)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Doctor (UsuarioId, Nombre, Especialidad, Edad, Correo, Telefono, Estado) 
                                 VALUES (@UsuarioId, @Nombre, @Especialidad, @Edad, @Correo, @Telefono, @Estado)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UsuarioId", doctor.UsuarioId);
                cmd.Parameters.AddWithValue("@Nombre", doctor.Nombre);
                cmd.Parameters.AddWithValue("@Especialidad", doctor.Especialidad);
                cmd.Parameters.AddWithValue("@Edad", doctor.Edad);
                cmd.Parameters.AddWithValue("@Correo", doctor.Correo);
                cmd.Parameters.AddWithValue("@Telefono", (object)doctor.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", doctor.Estado ?? "Activo");

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Doctor> ObtenerDoctores()
        {
            List<Doctor> doctores = new List<Doctor>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Doctor WHERE Estado = 'Activo'";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    doctores.Add(new Doctor
                    {
                        DoctorId = (int)reader["DoctorId"],
                        UsuarioId = (int)reader["UsuarioId"],
                        Nombre = reader["Nombre"].ToString(),
                        Especialidad = reader["Especialidad"].ToString(),
                        Edad = (int)reader["Edad"],
                        Correo = reader["Correo"].ToString(),
                        Telefono = reader["Telefono"].ToString(),
                        Estado = reader["Estado"].ToString()
                    });
                }
            }
            return doctores;
        }

        public Doctor ObtenerDoctorPorUsuarioId(int usuarioId)
        {
            Doctor doctor = null;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Doctor WHERE UsuarioId = @UsuarioId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    doctor = new Doctor
                    {
                        DoctorId = (int)reader["DoctorId"],
                        UsuarioId = (int)reader["UsuarioId"],
                        Nombre = reader["Nombre"].ToString(),
                        Especialidad = reader["Especialidad"].ToString(),
                        Edad = (int)reader["Edad"],
                        Correo = reader["Correo"].ToString(),
                        Telefono = reader["Telefono"].ToString(),
                        Estado = reader["Estado"].ToString()
                    };
                }
            }
            return doctor;
        }

        // ===== MÉTODOS DE PACIENTE =====

        public bool CrearPaciente(Paciente paciente)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Paciente (UsuarioId, Nombre, Edad, Direccion, Correo, Telefono) 
                                 VALUES (@UsuarioId, @Nombre, @Edad, @Direccion, @Correo, @Telefono)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UsuarioId", paciente.UsuarioId);
                cmd.Parameters.AddWithValue("@Nombre", paciente.Nombre);
                cmd.Parameters.AddWithValue("@Edad", paciente.Edad);
                cmd.Parameters.AddWithValue("@Direccion", (object)paciente.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Correo", paciente.Correo);
                cmd.Parameters.AddWithValue("@Telefono", (object)paciente.Telefono ?? DBNull.Value);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Paciente> ObtenerPacientes()
        {
            List<Paciente> pacientes = new List<Paciente>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Paciente";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    pacientes.Add(new Paciente
                    {
                        PacienteId = (int)reader["PacienteId"],
                        UsuarioId = (int)reader["UsuarioId"],
                        Nombre = reader["Nombre"].ToString(),
                        Edad = (int)reader["Edad"],
                        Direccion = reader["Direccion"].ToString(),
                        Correo = reader["Correo"].ToString(),
                        Telefono = reader["Telefono"].ToString()
                    });
                }
            }
            return pacientes;
        }

        public Paciente ObtenerPacientePorUsuarioId(int usuarioId)
        {
            Paciente paciente = null;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Paciente WHERE UsuarioId = @UsuarioId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    paciente = new Paciente
                    {
                        PacienteId = (int)reader["PacienteId"],
                        UsuarioId = (int)reader["UsuarioId"],
                        Nombre = reader["Nombre"].ToString(),
                        Edad = (int)reader["Edad"],
                        Direccion = reader["Direccion"].ToString(),
                        Correo = reader["Correo"].ToString(),
                        Telefono = reader["Telefono"].ToString()
                    };
                }
            }
            return paciente;
        }

        // ===== MÉTODOS DE CITA =====

        public bool CrearCita(Cita cita)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Cita (PacienteId, DoctorId, FechaHora, Motivo, Estado, MontoPagar, Pagada) 
                                 VALUES (@PacienteId, @DoctorId, @FechaHora, @Motivo, @Estado, @MontoPagar, @Pagada)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PacienteId", cita.PacienteId);
                cmd.Parameters.AddWithValue("@DoctorId", cita.DoctorId);
                cmd.Parameters.AddWithValue("@FechaHora", cita.FechaHora);
                cmd.Parameters.AddWithValue("@Motivo", (object)cita.Motivo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", cita.Estado ?? "Programada");
                cmd.Parameters.AddWithValue("@MontoPagar", (object)cita.MontoPagar ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Pagada", cita.Pagada);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Cita> ObtenerCitasPorPaciente(int pacienteId)
        {
            List<Cita> citas = new List<Cita>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT C.*, D.Nombre AS NombreDoctor, D.Especialidad, P.Nombre AS NombrePaciente 
                                 FROM Cita C 
                                 INNER JOIN Doctor D ON C.DoctorId = D.DoctorId 
                                 INNER JOIN Paciente P ON C.PacienteId = P.PacienteId 
                                 WHERE C.PacienteId = @PacienteId 
                                 ORDER BY C.FechaHora DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PacienteId", pacienteId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    citas.Add(new Cita
                    {
                        CitaId = (int)reader["CitaId"],
                        PacienteId = (int)reader["PacienteId"],
                        DoctorId = (int)reader["DoctorId"],
                        FechaHora = (DateTime)reader["FechaHora"],
                        Motivo = reader["Motivo"].ToString(),
                        Estado = reader["Estado"].ToString(),
                        MontoPagar = reader["MontoPagar"] != DBNull.Value ? (decimal)reader["MontoPagar"] : 0,
                        Pagada = (bool)reader["Pagada"],
                        NombreDoctor = reader["NombreDoctor"].ToString(),
                        EspecialidadDoctor = reader["Especialidad"].ToString(),
                        NombrePaciente = reader["NombrePaciente"].ToString()
                    });
                }
            }
            return citas;
        }

        public List<Cita> ObtenerCitasPorDoctor(int doctorId)
        {
            List<Cita> citas = new List<Cita>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT C.*, D.Nombre AS NombreDoctor, D.Especialidad, P.Nombre AS NombrePaciente 
                                 FROM Cita C 
                                 INNER JOIN Doctor D ON C.DoctorId = D.DoctorId 
                                 INNER JOIN Paciente P ON C.PacienteId = P.PacienteId 
                                 WHERE C.DoctorId = @DoctorId 
                                 ORDER BY C.FechaHora DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@DoctorId", doctorId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    citas.Add(new Cita
                    {
                        CitaId = (int)reader["CitaId"],
                        PacienteId = (int)reader["PacienteId"],
                        DoctorId = (int)reader["DoctorId"],
                        FechaHora = (DateTime)reader["FechaHora"],
                        Motivo = reader["Motivo"].ToString(),
                        Estado = reader["Estado"].ToString(),
                        MontoPagar = reader["MontoPagar"] != DBNull.Value ? (decimal)reader["MontoPagar"] : 0,
                        Pagada = (bool)reader["Pagada"],
                        NombreDoctor = reader["NombreDoctor"].ToString(),
                        EspecialidadDoctor = reader["Especialidad"].ToString(),
                        NombrePaciente = reader["NombrePaciente"].ToString()
                    });
                }
            }
            return citas;
        }

        public List<Cita> ObtenerTodasLasCitas()
        {
            List<Cita> citas = new List<Cita>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT C.*, D.Nombre AS NombreDoctor, D.Especialidad, P.Nombre AS NombrePaciente 
                                 FROM Cita C 
                                 INNER JOIN Doctor D ON C.DoctorId = D.DoctorId 
                                 INNER JOIN Paciente P ON C.PacienteId = P.PacienteId 
                                 ORDER BY C.FechaHora DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    citas.Add(new Cita
                    {
                        CitaId = (int)reader["CitaId"],
                        PacienteId = (int)reader["PacienteId"],
                        DoctorId = (int)reader["DoctorId"],
                        FechaHora = (DateTime)reader["FechaHora"],
                        Motivo = reader["Motivo"].ToString(),
                        Estado = reader["Estado"].ToString(),
                        MontoPagar = reader["MontoPagar"] != DBNull.Value ? (decimal)reader["MontoPagar"] : 0,
                        Pagada = (bool)reader["Pagada"],
                        NombreDoctor = reader["NombreDoctor"].ToString(),
                        EspecialidadDoctor = reader["Especialidad"].ToString(),
                        NombrePaciente = reader["NombrePaciente"].ToString()
                    });
                }
            }
            return citas;
        }

        public Cita ObtenerCitaPorId(int citaId)
        {
            Cita cita = null;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT C.*, D.Nombre AS NombreDoctor, D.Especialidad, P.Nombre AS NombrePaciente 
                                 FROM Cita C 
                                 INNER JOIN Doctor D ON C.DoctorId = D.DoctorId 
                                 INNER JOIN Paciente P ON C.PacienteId = P.PacienteId 
                                 WHERE C.CitaId = @CitaId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CitaId", citaId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    cita = new Cita
                    {
                        CitaId = (int)reader["CitaId"],
                        PacienteId = (int)reader["PacienteId"],
                        DoctorId = (int)reader["DoctorId"],
                        FechaHora = (DateTime)reader["FechaHora"],
                        Motivo = reader["Motivo"].ToString(),
                        Estado = reader["Estado"].ToString(),
                        MontoPagar = reader["MontoPagar"] != DBNull.Value ? (decimal)reader["MontoPagar"] : 0,
                        Pagada = (bool)reader["Pagada"],
                        NombreDoctor = reader["NombreDoctor"].ToString(),
                        EspecialidadDoctor = reader["Especialidad"].ToString(),
                        NombrePaciente = reader["NombrePaciente"].ToString()
                    };
                }
            }
            return cita;
        }

        public bool ActualizarEstadoCita(int citaId, string estado)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Cita SET Estado = @Estado WHERE CitaId = @CitaId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Estado", estado);
                cmd.Parameters.AddWithValue("@CitaId", citaId);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarCita(Cita cita)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Cita SET DoctorId = @DoctorId, FechaHora = @FechaHora, 
                             Motivo = @Motivo WHERE CitaId = @CitaId AND Estado = 'Programada'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@DoctorId", cita.DoctorId);
                cmd.Parameters.AddWithValue("@FechaHora", cita.FechaHora);
                cmd.Parameters.AddWithValue("@Motivo", (object)cita.Motivo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CitaId", cita.CitaId);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool MarcarCitaComoPagada(int citaId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Cita SET Pagada = 1 WHERE CitaId = @CitaId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CitaId", citaId);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}