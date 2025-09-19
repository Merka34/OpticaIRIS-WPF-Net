using Microsoft.EntityFrameworkCore;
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
    public class PacientesRepository
    {
        public OpticaContext context = new OpticaContext();

        public IEnumerable<Paciente> GetPacientes()
        {
            return context.Paciente.Where((Paciente x) => x.Eliminado == 0);
        }

        public IEnumerable<Paciente> GetPacientesEliminados()
        {
            return context.Paciente.Where((Paciente x) => x.Eliminado == 1);
        }

        public IEnumerable<Paciente> GetPacientesSinceDate(DateTime date)
        {
            context = new OpticaContext();
            return context.Paciente.Where((Paciente x) => x.Eliminado == 0 && x.Timestamp > date);
        }

        public Paciente GetPacienteById(int id)
        {
            return context.Paciente.Include((Paciente x) => x.Registro)!.Include((Paciente x) => x.Registro)!.ThenInclude((Registro x) => x.Ojo)!
                .Include((Paciente x) => x.Registro)!
                .ThenInclude((Registro x) => x.Lente)!
                .FirstOrDefault((Paciente x) => x.Id == id)!;
        }

        public Paciente AgregarPaciente(Paciente p)
        {
            p.Timestamp = DateTime.Now.AddSeconds(60.0);
            p.Eliminado = 0;
            context.Paciente.Add(p);
            context.SaveChanges();

            return p;
        }

        public void ActualizarPaciente(Paciente p)
        {
            Paciente paciente = context.Paciente.FirstOrDefault((Paciente x) => x.Id == p.Id)!;
            paciente.Nombre = p.Nombre;
            paciente.Direccion = p.Direccion;
            paciente.Cp = p.Cp;
            paciente.Edad = p.Edad;
            paciente.Fecha = p.Fecha;
            paciente.Telefono = p.Telefono;
            bool isRegistroReg = false;
            bool isOjoReg = false;
            bool isLenteReg = false;
            foreach (Registro re in p.Registro)
            {
                isRegistroReg = false;
                foreach (Registro registro3 in paciente.Registro)
                {
                    if (registro3 != null && registro3.Id == re.Id)
                    {
                        registro3.Observaciones = re.Observaciones;
                        isRegistroReg = true;
                    }
                }
                if (!isRegistroReg && re.Id == 0)
                {
                    re.IdPaciente = paciente.Id;
                    context.Registro.Add(re);
                }
            }
            if (!isRegistroReg)
            {
                context.SaveChanges();
                paciente = context.Paciente.FirstOrDefault((Paciente x) => x.Id == p.Id)!;
            }
            foreach (Registro re2 in p.Registro)
            {
                foreach (Ojo o in re2.Ojo)
                {
                    foreach (Registro registro4 in paciente.Registro)
                    {
                        isOjoReg = false;
                        foreach (Ojo ojo in registro4.Ojo)
                        {
                            if (ojo != null && ojo.Id == o.Id)
                            {
                                isOjoReg = true;
                                ojo.Ad = o.Ad;
                                ojo.Adicion = o.Adicion;
                                ojo.Ap = o.Ap;
                                ojo.Cilindrico = o.Cilindrico;
                                ojo.Di = o.Di;
                                ojo.Eje = o.Eje;
                                ojo.Esferico = o.Esferico;
                            }
                        }
                        if (!isOjoReg && o != null && o.Id == 0)
                        {
                            o.IdRegistro = registro4.Id;
                            context.Ojo.Add(o);
                        }
                    }
                }
                if (!isOjoReg)
                {
                    context.SaveChanges();
                }
                foreach (Lente le in re2.Lente)
                {
                    foreach (Registro registro2 in paciente.Registro)
                    {
                        isLenteReg = false;
                        foreach (Lente lente2 in registro2.Lente)
                        {
                            if (lente2 != null && lente2.Id == le.Id)
                            {
                                isLenteReg = true;
                                lente2.Adicion = le.Adicion;
                                lente2.Cb = le.Cb;
                                lente2.Cilindrico = le.Cilindrico;
                                lente2.Dia = le.Dia;
                                lente2.Eje = le.Eje;
                                lente2.Esferico = le.Esferico;
                            }
                        }
                        if (!isLenteReg && le != null && le.Id == 0)
                        {
                            le.IdRegistro = registro2.Id;
                            context.Lente.Add(le);
                        }
                    }
                }
            }
            bool registroExiste = false;
            foreach (Registro registro in paciente.Registro)
            {
                registroExiste = false;
                foreach (Registro reg in p.Registro)
                {
                    if (reg.Id == registro.Id)
                    {
                        registroExiste = true;
                    }
                }
                if (registroExiste)
                {
                    continue;
                }
                foreach (Lente lente in registro.Lente)
                {
                    context.Lente.Remove(lente);
                }
                context.Registro.Remove(registro);
                context.SaveChanges();
            }
            paciente.Timestamp = DateTime.Now.AddSeconds(60.0);
            context.Update(paciente);
            context.SaveChanges();
        }

        public void EliminarPaciente(int id)
        {
            Paciente p = context.Paciente.FirstOrDefault((Paciente x) => x.Id == id)!;
            p.Eliminado = 1uL;
            context.SaveChanges();
        }
    }
}
