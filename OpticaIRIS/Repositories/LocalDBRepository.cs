using OpticaIRIS.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpticaIRIS.Repositories
{
    public class LocalDBRepository
    {
        private PacientesRepository reposPacientes = new PacientesRepository();

        public List<Paciente> GetAll()
        {
            List<Paciente> pacientes = new List<Paciente>();
            SQLiteConnection con = new SQLiteConnection("Data Source=PacientesDb.db;Version=3;");
            SQLiteCommand com = con.CreateCommand();
            com.CommandText = "Select * From paciente";
            con.Open();
            using (SQLiteDataReader reader = com.ExecuteReader())
            {
                while (reader.Read())
                {
                    pacientes.Add(new Paciente
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Edad = reader.GetInt32(2),
                        Direccion = reader.GetString(3),
                        Cp = reader.GetString(4),
                        Telefono = reader.GetString(5),
                        Fecha = new DateTime(2023, 7, 28).AddSeconds(reader.GetDouble(6))
                    });
                }
            }
            con.Close();
            return pacientes;
        }

        public Paciente GetById(int id)
        {
            return reposPacientes.GetPacienteById(id);
        }

        public void updateAgregarDBLocalById(int id)
        {
            Paciente Paciente = reposPacientes.GetPacienteById(id);
            if (Paciente == null)
            {
                return;
            }
            SQLiteConnection con = new SQLiteConnection("Data Source=PacientesDb.db;Version=3;");
            SQLiteCommand cmd = new SQLiteCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = $"INSERT INTO paciente(id, nombre, edad, direccion, cp, telefono, fecha) VALUES({Paciente.Id},'{Paciente.Nombre}',{Paciente.Edad},'{Paciente.Direccion}','{Paciente.Cp}','{Paciente.Telefono}',{Paciente.Fecha.Value.Subtract(new DateTime(2023, 7, 28)).TotalSeconds})";
            cmd.ExecuteNonQuery();
            foreach (Registro reg in Paciente.Registro)
            {
                cmd.CommandText = $"INSERT INTO registro(id, idPaciente, observaciones) VALUES({reg.Id},{reg.IdPaciente},'{reg.Observaciones}')";
                cmd.ExecuteNonQuery();
                if (reg.Ojo.Count != 0)
                {
                    foreach (Ojo ojo in reg.Ojo)
                    {
                        cmd.CommandText = $"INSERT INTO ojo(id, idRegistro, idLado, esferico, cilindrico, eje, adicion, ap, di, ad) VALUES({ojo.Id},{ojo.IdRegistro},{ojo.IdLado},'{ojo.Esferico}','{ojo.Cilindrico}','{ojo.Eje}','{ojo.Adicion}','{ojo.Ap}','{ojo.Di}','{ojo.Ad}')";
                        cmd.ExecuteNonQuery();
                    }
                    continue;
                }
                foreach (Lente lente in reg.Lente)
                {
                    cmd.CommandText = $"INSERT INTO lente(id, idRegistro, idLado, esferico, cilindrico, eje, adicion, dia, cb) VALUES({lente.Id},{lente.IdRegistro},{lente.IdLado},'{lente.Esferico}','{lente.Cilindrico}','{lente.Eje}','{lente.Adicion}','{lente.Dia}','{lente.Cb}')";
                    cmd.ExecuteNonQuery();
                }
            }
            con.Close();
        }

        public void AgregarPaciente(Paciente paciente)
        {
            try
            {
                if (paciente != null)
                {
                    SQLiteConnection con = new SQLiteConnection("Data Source=PacientesDb.db;Version=3;");
                    SQLiteCommand cmd = new SQLiteCommand();
                    con.Open();
                    cmd.Connection = con;
                    cmd.CommandText = $"INSERT INTO paciente(id, nombre, edad, direccion, cp, telefono, fecha) VALUES({paciente.Id},'{paciente.Nombre}',{paciente.Edad},'{paciente.Direccion}','{paciente.Cp}','{paciente.Telefono}',{paciente.Fecha.Value.Subtract(new DateTime(2023, 7, 28)).TotalSeconds})";
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception)
            {
                ActualizarPaciente(paciente);
            }
        }

        public void ActualizarPaciente(Paciente paciente)
        {
            try
            {
                if (paciente != null)
                {
                    SQLiteConnection con = new SQLiteConnection("Data Source=PacientesDb.db;Version=3;");
                    SQLiteCommand cmd = new SQLiteCommand();
                    con.Open();
                    cmd.Connection = con;
                    cmd.CommandText = $"UPDATE paciente SET nombre='{paciente.Nombre}', edad={paciente.Edad}, direccion='{paciente.Direccion}', cp='{paciente.Cp}', telefono='{paciente.Telefono}', fecha={paciente.Fecha.Value.Subtract(new DateTime(2023, 7, 28)).TotalSeconds} WHERE id={paciente.Id};";
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception)
            {
            }
        }

        public IEnumerable<Paciente> sincronizar()
        {
            FileStream fileStreamUpdate;
            if (!File.Exists("lastUpdate.dt"))
            {
                fileStreamUpdate = new FileStream("lastUpdate.dt", FileMode.Create);
                fileStreamUpdate.Close();
            }
            fileStreamUpdate = new FileStream("lastUpdate.dt", FileMode.Open, FileAccess.Read);
            int length = (int)fileStreamUpdate.Length;
            if (length != 0)
            {
                byte[] buffer = new byte[length];
                int sum = 0;
                int count;
                while ((count = fileStreamUpdate.Read(buffer, sum, length - sum)) > 0)
                {
                    sum += count;
                }
                fileStreamUpdate.Close();
                string date = Encoding.UTF8.GetString(buffer);
                double segundos = double.Parse(date) - 3.0;
                DateTime lastUpdate = new DateTime(2023, 7, 28).AddSeconds(segundos);
                IEnumerable<Paciente> pacientes2 = reposPacientes.GetPacientesSinceDate(lastUpdate);
                foreach (Paciente paciente2 in pacientes2)
                {
                    AgregarPaciente(paciente2);
                }
                IEnumerable<Paciente> pacientesEliminar = reposPacientes.GetPacientesEliminados();
                foreach (Paciente pac in pacientesEliminar)
                {
                    EliminarPaciente(pac);
                }
                ulong sec2 = (ulong)DateTime.Now.Subtract(new DateTime(2023, 7, 28)).TotalSeconds;
                byte[] bytes2 = Encoding.UTF8.GetBytes(sec2.ToString());
                using (FileStream fs = new FileStream("lastUpdate.dt", FileMode.Open))
                {
                    fs.Write(bytes2, 0, bytes2.Length);
                    fs.Close();
                }
                return pacientes2;
            }
            fileStreamUpdate.Close();
            double sec = DateTime.Now.Subtract(new DateTime(2023, 7, 28)).TotalSeconds;
            byte[] bytes = Encoding.UTF8.GetBytes(sec.ToString());
            using (fileStreamUpdate = new FileStream("lastUpdate.dt", FileMode.Open))
            {
                fileStreamUpdate.Write(bytes, 0, bytes.Length);
                fileStreamUpdate.Close();
            }
            IEnumerable<Paciente> pacientes = reposPacientes.GetPacientes();
            foreach (Paciente paciente in pacientes)
            {
                AgregarPaciente(paciente);
            }
            return pacientes;
        }

        public void EliminarPaciente(Paciente paciente)
        {
            try
            {
                if (paciente != null)
                {
                    SQLiteConnection con = new SQLiteConnection("Data Source=PacientesDb.db;Version=3;");
                    SQLiteCommand cmd = new SQLiteCommand();
                    con.Open();
                    cmd.Connection = con;
                    cmd.CommandText = $"DELETE FROM paciente WHERE id={paciente.Id};";
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception)
            {
            }
        }
    }
}
