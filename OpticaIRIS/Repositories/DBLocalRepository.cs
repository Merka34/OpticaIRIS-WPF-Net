using OpticaIRIS.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace OpticaIRIS.Repositories
{
    public class DBLocalRepository
    {
        public SQLiteConnection Connection { get; set; }

        public DBLocalRepository()
        {
            string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "/Registros.db3";
            Connection.CreateTable<Paciente>();
            Connection.CreateTable<Registro>();
            Connection.CreateTable<Ojo>();
            Connection.CreateTable<Lente>();
        }

        public IEnumerable<Paciente> GetAll()
        {
            return Connection.Table<Paciente>().ToList();
        }

        public Paciente Get(Paciente p)
        {
            Paciente paciente = new Paciente();
            paciente.Registro = Connection.Query<Registro>("SELECT * FROM registro Where idPaciente = ?", new object[1] { p.Id });
            //paciente.Registro = Connection.Get<Registro>(p.Id);
            foreach (Registro reg in paciente.Registro)
            {
                reg.Ojo = Connection.Query<Ojo>("SELECT * FROM ojo Where idRegistro = ?", new object[1] { reg.Id });
                reg.Lente = Connection.Query<Lente>("SELECT * FROM lente Where idRegsitro = ?", new object[1] { reg.Id });
            }
            return paciente;
        }

        public void Editar(Paciente p)
        {
        }

        public void Eliminar(Paciente p)
        {
        }
    }
}
