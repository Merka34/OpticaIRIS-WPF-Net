using OpticaIRIS.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpticaIRIS.Repositories
{
    public class LocalDB_bufferRepository
    {
        private PacientesRepository reposPacientes = new PacientesRepository();

        public void updateAgregarDBLocalById(int id)
        {
            Paciente Paciente = reposPacientes.GetPacienteById(id);
            if (Paciente == null)
            {
                return;
            }
            SQLiteConnection con = new SQLiteConnection("Data Source=PacientesDb_buffer.db;Version=3;");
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

        public void updateAgregarDBLocalByPaciente(Paciente paciente)
        {
            if (paciente == null)
            {
                return;
            }
            SQLiteConnection con = new SQLiteConnection("Data Source=PacientesDb_buffer.db;Version=3;");
            SQLiteCommand cmd = new SQLiteCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = $"INSERT INTO paciente(nombre, edad, direccion, cp, telefono, fecha) VALUES('{paciente.Nombre}',{paciente.Edad},'{paciente.Direccion}','{paciente.Cp}','{paciente.Telefono}',{paciente.Fecha.Value.Subtract(new DateTime(2023, 7, 28)).TotalSeconds})";
            cmd.ExecuteNonQuery();
            foreach (Registro reg in paciente.Registro)
            {
                cmd.CommandText = $"INSERT INTO registro(idPaciente, observaciones) VALUES({reg.IdPaciente},'{reg.Observaciones}')";
                cmd.ExecuteNonQuery();
                if (reg.Ojo.Count != 0)
                {
                    foreach (Ojo ojo in reg.Ojo)
                    {
                        cmd.CommandText = $"INSERT INTO ojo(idRegistro, idLado, esferico, cilindrico, eje, adicion, ap, di, ad) VALUES({ojo.IdRegistro},{ojo.IdLado},'{ojo.Esferico}','{ojo.Cilindrico}','{ojo.Eje}','{ojo.Adicion}','{ojo.Ap}','{ojo.Di}','{ojo.Ad}')";
                        cmd.ExecuteNonQuery();
                    }
                    continue;
                }
                foreach (Lente lente in reg.Lente)
                {
                    cmd.CommandText = $"INSERT INTO lente(idRegistro, idLado, esferico, cilindrico, eje, adicion, dia, cb) VALUES({lente.IdRegistro},{lente.IdLado},'{lente.Esferico}','{lente.Cilindrico}','{lente.Eje}','{lente.Adicion}','{lente.Dia}','{lente.Cb}')";
                    cmd.ExecuteNonQuery();
                }
            }
            con.Close();
        }

        public void updateEliminarDBLocalByPaciente(Paciente paciente)
        {
            if (paciente == null)
            {
                return;
            }
            SQLiteConnection con = new SQLiteConnection("Data Source=PacientesDb_buffer.db;Version=3;");
            SQLiteCommand cmd = new SQLiteCommand();
            con.Open();
            cmd.Connection = con;
            foreach (Registro reg in paciente.Registro)
            {
                if (reg.Ojo.Count != 0)
                {
                    foreach (Ojo ojo in reg.Ojo)
                    {
                        cmd.CommandText = $"DELETE FROM ojo WHERE id == {ojo.Id})";
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    foreach (Lente lente in reg.Lente)
                    {
                        cmd.CommandText = $"DELETE FROM lente WHERE id == {lente.Id})";
                        cmd.ExecuteNonQuery();
                    }
                }
                cmd.CommandText = $"DELETE FROM registro WHERE id=={reg.Id})";
                cmd.ExecuteNonQuery();
            }
            cmd.CommandText = $"DELETE FROM paciente WHERE id == {paciente.Id})";
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}
