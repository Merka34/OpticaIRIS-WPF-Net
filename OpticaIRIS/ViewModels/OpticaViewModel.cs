using CommunityToolkit.Mvvm.Input;
using Microsoft.Reporting.WinForms;
using OpticaIRIS.Models;
using OpticaIRIS.Repositories;
using OpticaIRIS.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Threading;
using Newtonsoft.Json;

namespace OpticaIRIS.ViewModels
{
    public class OpticaViewModel : INotifyPropertyChanged
    {
        private PacientesRepository reposPacientes = new PacientesRepository();
        private LocalDBRepository reposLocalDB = new LocalDBRepository();
        private Dispatcher dispatcher;
        private List<Paciente> _pacientes;
        private ObservableCollection<Paciente> _pacientesView;
        private bool _isGeneradoRecibo;
        private bool _isConnectionDB;
        private Vista _vista;
        private bool _isLentesConvencionales;
        private bool _isLentesContacto;
        private bool _isSending;
        private DateTime _buscarFecha = DateTime.Now;
        private string _buscar;
        private string _message;
        private int _idMensaje;
        private Paciente _paciente;
        private Registro _registroOjos;
        private Ojo _ojoIzquierdo;
        private Ojo _ojoDerecho;
        private Registro _registroLentesConvencionales;
        private Lente _lenteConvencionalIzq;
        private Lente _lenteConvencionalDer;
        private Registro _registroLentesContacto;
        private Lente _lenteContactoIzq;
        private Lente _lenteContactoDer;
        private int _buscarID = 1;
        private Dictionary<string, string> parametros = new Dictionary<string, string>();
        private Ajuste _ajuste;
        private BaseDatos _baseDatos;
        UdpClient server = new UdpClient() { EnableBroadcast = true };
        UdpClient listener;

        public ICommand VerNuevoPacienteCommand { get; set; }
        public ICommand VerMainDesdePacientesCommand { get; set; }
        public ICommand VerAcercaDeCommand { get; set; }
        public ICommand VerMainDesdeAgregarCommand { get; set; }
        public ICommand VerPacientesDesdePacienteCommand { get; set; }
        public ICommand VerPacientesCommand { get; set; }
        public ICommand VerAjustesCommand { get; set; }
        public ICommand GuardarPacienteCommand { get; set; }
        public ICommand GuardarEImprimirPacienteCommand { get; set; }
        public ICommand ActualizarPacienteCommand { get; set; }
        public ICommand EliminarPacienteCommand { get; set; }
        public ICommand VerEliminarPacienteCommand { get; set; }
        public ICommand VerPacienteCommand { get; set; }
        public ICommand ImprimirCommand { get; set; }
        public ICommand CerrarMensajeCommand { get; set; }
        public ICommand MensajePausarCommand { get; set; }
        public ICommand MensajeBorrarCommand { get; set; }
        public ICommand BuscarNombreCategoriaCommand { get; set; }
        public ICommand BuscarEdadCategoriaCommand { get; set; }
        public ICommand BuscarDireccionCategoriaCommand { get; set; }
        public ICommand BuscarTelefonoCategoriaCommand { get; set; }
        public ICommand BuscarFechaCategoriaCommand { get; set; }
        public ICommand VerRecibosCommand { get; set; }
        public ICommand UpdateCommand { get; set; }

        public Ajuste Ajustes
        {
            get { return _ajuste; }
            set { _ajuste = value; }
        }

        public BaseDatos BaseDeDatos
        {
            get { return _baseDatos; }
            set { _baseDatos = value; }
        }

        public List<Paciente> Pacientes
        {
            get { return _pacientes; }
            set { _pacientes = value; }
        }

        public ObservableCollection<Paciente> PacientesView
        {
            get { return _pacientesView; }
            set { _pacientesView = value; OnPropertyChanged("PacientesView"); }
        }

        public bool IsGenerandoRecibo
        {
            get { return _isGeneradoRecibo; }
            set { _isGeneradoRecibo = value; OnPropertyChanged("IsGenerandoRecibo"); }
        }

        public bool IsSending
        {
            get { return _isSending; }
            set { _isSending = value; OnPropertyChanged("IsSending"); }
        }

        public bool IsConnectionDB
        {
            get { return _isConnectionDB; }
            set { _isConnectionDB = value; OnPropertyChanged("IsConnectionDB"); }
        }

        public Vista Ventana
        {
            get { return _vista; }
            set { _vista = value; OnPropertyChanged("Ventana"); }
        }

        public bool Consultado { get; set; } = false;

        public bool IsLentesConvencionales
        {
            get { return _isLentesConvencionales; }
            set { _isLentesConvencionales = value; OnPropertyChanged("IsLentesConvencionales");
                if (value)
                {
                    LenteConvencionalDer = new Lente();
                    LenteConvencionalIzq = new Lente();
                    RegistroLentesConvencionales = new Registro();
                }
                else
                {
                    LenteConvencionalDer = null;
                    LenteConvencionalIzq = null;
                    RegistroLentesConvencionales = null;
                }
            }
        }

        public bool IsLentesContacto
        {
            get { return _isLentesContacto; }
            set { _isLentesContacto = value; OnPropertyChanged("IsLentesContacto");
                if (value)
                {
                    LenteContactoDer = new Lente();
                    LenteContactoIzq = new Lente();
                    RegistroLentesContacto = new Registro();
                }
                else
                {
                    LenteContactoDer = null;
                    LenteContactoIzq = null;
                    RegistroLentesContacto = null;
                }
            }
        }

        public DateTime BuscarFecha
        {
            get { return _buscarFecha; }
            set { _buscarFecha = value; OnPropertyChanged("BuscarFecha");
                if (Cronometro.IsRunning) { Cronometro.Restart(); return; }
                Task.Run(BuscarPacientes);
                Cronometro.Start();
            }
        }

        public string Buscar
        {
            get { return _buscar; }
            set { _buscar = value; OnPropertyChanged("Buscar");
                if (Cronometro.IsRunning) { Cronometro.Restart(); return; }
                Task.Run(BuscarPacientes);
                Cronometro.Start();
            }
        }

        public string Mensaje
        {
            get { return _message; }
            set { _message = value; OnPropertyChanged("Mensaje"); }
        }

        public int idMensaje
        {
            get { return _idMensaje; }
            set { _idMensaje = value; OnPropertyChanged("idMensaje"); }
        }

        public Stopwatch Cronometro { get; set; } = new Stopwatch();
        public Stopwatch TimerMensaje { get; set; } = new Stopwatch();
        public Paciente Paciente
        {
            get { return _paciente; }
            set { _paciente = value; OnPropertyChanged("Paciente"); }
        }

        public Registro RegistroOjos
        {
            get { return _registroOjos; }
            set { _registroOjos = value; OnPropertyChanged("RegistroOjos"); }
        }

        public Ojo OjoIzquierdo
        {
            get { return _ojoIzquierdo; }
            set { _ojoIzquierdo = value; OnPropertyChanged("OjoIzquierdo"); }
        }

        public Ojo OjoDerecho
        {
            get { return _ojoDerecho; }
            set { _ojoDerecho = value; OnPropertyChanged("OjoDerecho"); }
        }

        public Registro RegistroLentesConvencionales
        {
            get { return _registroLentesConvencionales; }
            set { _registroLentesConvencionales = value; OnPropertyChanged("RegistroLentesConvencionales"); }
        }

        public Lente LenteConvencionalIzq
        {
            get { return _lenteConvencionalIzq; }
            set { _lenteConvencionalIzq = value; OnPropertyChanged("LenteConvencionalIzq"); }
        }

        public Lente LenteConvencionalDer
        {
            get { return _lenteConvencionalDer; }
            set { _lenteConvencionalDer = value; OnPropertyChanged("LenteConvencionalDer"); }
        }

        public Registro RegistroLentesContacto
        {
            get { return _registroLentesContacto; }
            set { _registroLentesContacto = value; OnPropertyChanged("RegistroLentesContacto"); }
        }

        public Lente LenteContactoIzq
        {
            get { return _lenteContactoIzq; }
            set { _lenteContactoIzq = value; OnPropertyChanged("LenteContactoIzq"); }
        }

        public Lente LenteContactoDer
        {
            get { return _lenteContactoDer; }
            set { _lenteContactoDer = value; OnPropertyChanged("LenteContactoDer"); }
        }

        public int BuscarID
        {
            get { return _buscarID; }
            set { _buscarID = value; OnPropertyChanged("BuscarID"); }
        }

        public Dictionary<string, string> Parametros
        {
            get { return parametros; }
            set { parametros = value; OnPropertyChanged("Parametros"); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string propertyname = null)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyname));
            }
        }

        public void VerMain()
        {
            Ventana = Vista.Main;
            if (IsLentesContacto)
            {
                IsLentesContacto = false;
            }
            if (IsLentesConvencionales)
            {
                IsLentesConvencionales = false;
            }
        }

        public void VerNuevoPaciente()
        {
            Paciente = new Paciente
            {
                Fecha = DateTime.Now
            };
            OjoIzquierdo = new Ojo();
            OjoDerecho = new Ojo();
            RegistroOjos = new Registro();
            IsLentesContacto = false;
            IsLentesConvencionales = false;
            Ventana = Vista.AgregarPaciente;
        }

        public void BorrarMensaje()
        {
            TimerMensaje.Start();
            while ((double)TimerMensaje.ElapsedMilliseconds < TimeSpan.FromSeconds(5.0).TotalMilliseconds)
            {
            }
            TimerMensaje.Stop();
            TimerMensaje.Reset();
            idMensaje = 0;
            Mensaje = "";
        }

        public void GuardarPaciente()
        {
            if (Validate())
            {
                OjoIzquierdo.IdLado = 0uL;
                OjoDerecho.IdLado = 1uL;
                RegistroOjos.Ojo.Add(OjoIzquierdo);
                RegistroOjos.Ojo.Add(OjoDerecho);
                Paciente.Registro.Add(RegistroOjos);
                if (IsLentesConvencionales)
                {
                    LenteConvencionalIzq.IdLado = 0uL;
                    LenteConvencionalDer.IdLado = 1uL;
                    LenteConvencionalIzq.IdTipo = 0uL;
                    LenteConvencionalDer.IdTipo = 0uL;
                    RegistroLentesConvencionales.Lente.Add(LenteConvencionalIzq);
                    RegistroLentesConvencionales.Lente.Add(LenteConvencionalDer);
                    Paciente.Registro.Add(RegistroLentesConvencionales);
                }
                if (IsLentesContacto)
                {
                    LenteContactoIzq.IdLado = 0uL;
                    LenteContactoDer.IdLado = 1uL;
                    LenteContactoIzq.IdTipo = 1uL;
                    LenteContactoDer.IdTipo = 1uL;
                    RegistroLentesContacto.Lente.Add(LenteContactoIzq);
                    RegistroLentesContacto.Lente.Add(LenteContactoDer);
                    Paciente.Registro.Add(RegistroLentesContacto);
                }
                try
                {
                    Paciente pac = reposPacientes.AgregarPaciente(Paciente);
                    Mensaje = "Paciente " + pac.Nombre + " registrado correctamente";
                    string datos = JsonConvert.SerializeObject(pac, Formatting.None,
                                    new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    byte[] buffer = Encoding.UTF8.GetBytes(datos);
                    IsSending = true;
                    server.Send(buffer, buffer.Length, new IPEndPoint(IPAddress.Broadcast, 35002));
                    idMensaje = 1;
                    Ventana = Vista.Main;
                    Task.Run(delegate
                    {
                        BorrarMensaje();
                    });
                    return;
                }
                catch (Exception ex)
                {
                    Mensaje = ex.Message;
                    idMensaje = 2;
                    Ventana = Vista.Main;
                    return;
                }
            }
            Task.Run(delegate
            {
                BorrarMensaje();
            });
            idMensaje = 2;
        }

        public void ActualizarPaciente()
        {
            if (!Validate())
            {
                return;
            }
            RegistroOjos.Ojo.Clear();
            if (RegistroLentesContacto != null)
            {
                RegistroLentesContacto.Lente.Clear();
            }
            else
            {
                RegistroLentesContacto = new Registro();
            }
            if (RegistroLentesConvencionales != null)
            {
                RegistroLentesConvencionales.Lente.Clear();
            }
            else
            {
                RegistroLentesConvencionales = new Registro();
            }
            RegistroOjos.Ojo.Add(OjoIzquierdo);
            RegistroOjos.Ojo.Add(OjoDerecho);
            Paciente.Registro.Add(RegistroOjos);
            if (IsLentesConvencionales)
            {
                LenteConvencionalIzq.IdLado = 0uL;
                LenteConvencionalDer.IdLado = 1uL;
                LenteConvencionalIzq.IdTipo = 0uL;
                LenteConvencionalDer.IdTipo = 0uL;
                RegistroLentesConvencionales.Lente.Add(LenteConvencionalIzq);
                RegistroLentesConvencionales.Lente.Add(LenteConvencionalDer);
                Paciente.Registro.Add(RegistroLentesConvencionales);
            }
            if (IsLentesContacto)
            {
                LenteContactoIzq.IdLado = 0uL;
                LenteContactoDer.IdLado = 1uL;
                LenteContactoIzq.IdTipo = 1uL;
                LenteContactoDer.IdTipo = 1uL;
                RegistroLentesContacto.Lente.Add(LenteContactoIzq);
                RegistroLentesContacto.Lente.Add(LenteContactoDer);
                Paciente.Registro.Add(RegistroLentesContacto);
            }
            try
            {
                reposPacientes.ActualizarPaciente(Paciente);
                if (!Consultado)
                {
                    Consultado = true;
                    reposLocalDB.sincronizar();
                    Pacientes = new List<Paciente>(reposLocalDB.GetAll());
                    PacientesView = new ObservableCollection<Paciente>(Pacientes.OrderByDescending((Paciente x) => x.Fecha));
                    Consultado = false;
                }
                Mensaje = "Paciente " + Paciente.Nombre + " actualizado correctamente";
                idMensaje = 1;
                Ventana = Vista.VerPacientes;
                BuscarID = 0;
                Task.Run(BorrarMensaje);
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
                idMensaje = 2;
                Ventana = Vista.Main;
            }
        }

        public void VerPacientes()
        {
            if (!Consultado)
            {
                Consultado = true;
                reposLocalDB.sincronizar();
                Pacientes = new List<Paciente>(reposLocalDB.GetAll());
                Consultado = false;
            }
            PacientesView = new ObservableCollection<Paciente>(Pacientes.OrderByDescending((Paciente x) => x.Fecha));
            Ventana = Vista.VerPacientes;
            BuscarID = 0;
        }

        public void VerPaciente()
        {
            if (!IsConnectionDB)
            {
                idMensaje = 2;
                Mensaje = "Ocurrio un problema, no se logro conectarse con la base de datos";
            }
            else
            {
                if (Paciente == null || Paciente == new Paciente())
                {
                    return;
                }
                Paciente p = reposPacientes.GetPacienteById(Paciente.Id);
                if (p != null && p.Eliminado == 0)
                {
                    Paciente.Nombre = p.Nombre;
                    Paciente.Edad = p.Edad;
                    Paciente.Direccion = p.Direccion;
                    Paciente.Cp = p.Cp;
                    Paciente.Fecha = p.Fecha;
                    Paciente.Telefono = p.Telefono;
                    foreach (Registro registro in p.Registro)
                    {
                        if (registro.Ojo.Count != 0)
                        {
                            RegistroOjos = registro;
                            foreach (Ojo ojo in registro.Ojo)
                            {
                                if (ojo.IdLado == 0)
                                {
                                    OjoIzquierdo = ojo;
                                }
                                else if (ojo.IdLado == 1)
                                {
                                    OjoDerecho = ojo;
                                }
                            }
                        }
                        else
                        {
                            if (registro.Lente.Count == 0)
                            {
                                continue;
                            }
                            if (registro.Lente.First().IdTipo == 1)
                            {
                                IsLentesContacto = true;
                                RegistroLentesContacto = registro;
                                foreach (Lente lente2 in registro.Lente)
                                {
                                    if (lente2.IdLado == 0)
                                    {
                                        LenteContactoIzq = lente2;
                                    }
                                    else if (lente2.IdLado == 1)
                                    {
                                        LenteContactoDer = lente2;
                                    }
                                }
                            }
                            else
                            {
                                if (registro.Lente.First().IdTipo != 0)
                                {
                                    continue;
                                }
                                IsLentesConvencionales = true;
                                RegistroLentesConvencionales = registro;
                                foreach (Lente lente in registro.Lente)
                                {
                                    if (lente.IdLado == 0)
                                    {
                                        LenteConvencionalIzq = lente;
                                    }
                                    else if (lente.IdLado == 1)
                                    {
                                        LenteConvencionalDer = lente;
                                    }
                                }
                            }
                        }
                    }
                    if (RegistroOjos == null)
                    {
                        RegistroOjos = new Registro();
                    }
                    if (OjoDerecho == null)
                    {
                        OjoDerecho = new Ojo { IdLado = 1uL };
                    }
                    if (OjoIzquierdo == null)
                    {
                        OjoIzquierdo = new Ojo();
                    }
                    Ventana = Vista.VerPaciente;
                }
                else
                {
                    Mensaje = "El registro que intentaste ver, ya no existe en la base de datos";
                    idMensaje = 3;
                    Task.Run(BorrarMensaje);
                }
            }
        }

        private void VaciarTodoRegistros()
        {
            IsLentesConvencionales = false;
            IsLentesContacto = false;
            OjoDerecho = null;
            OjoIzquierdo = null;
            LenteContactoDer = null;
            LenteContactoIzq = null;
            LenteConvencionalDer = null;
            LenteConvencionalIzq = null;
            RegistroOjos = null;
            RegistroLentesContacto = null;
            RegistroLentesConvencionales = null;
        }

        public void VerMainDesdeAgregar()
        {
            VaciarTodoRegistros();
            Ventana = Vista.Main;
        }

        public void CerrarMensaje()
        {
            idMensaje = 0;
            Mensaje = "";
        }

        public void VerMainDesdePacientes()
        {
            Ventana = Vista.Main;
        }

        public void VerAjustes()
        {
            Ventana = Vista.Ajustes;
        }

        public void VerAcercaDe()
        {
            Ventana = Vista.AcercaDe;
        }

        public async void Imprimir()
        {
            IsGenerandoRecibo = true;
            Mensaje = "Generando recibo de " + Paciente.Nombre + ", por favor espere";
            idMensaje = 3;
            await Task.Run(() => Print());
        }

        public async Task Print()
        {
            List<ReportParameter> parameters = new List<ReportParameter>
        {
            new ReportParameter("isLentesContacto", "false"),
            new ReportParameter("isLentesConvencionales", "false"),
            new ReportParameter("nombre", Paciente.Nombre),
            new ReportParameter("edad", Paciente.Edad.ToString()),
            new ReportParameter("direccion", Paciente.Direccion),
            new ReportParameter("cp", Paciente.Cp),
            new ReportParameter("telefono", Paciente.Telefono),
            new ReportParameter("fecha", Paciente.Fecha.Value.Date.ToString("dddd, dd/MMMM/yyyy")),
            new ReportParameter("ojoIzqEsferico", OjoIzquierdo.Esferico),
            new ReportParameter("ojoIzqCilindrico", OjoIzquierdo.Cilindrico),
            new ReportParameter("ojoIzqEje", OjoIzquierdo.Eje),
            new ReportParameter("ojoIzqAdicion", OjoIzquierdo.Adicion),
            new ReportParameter("ojoIzqDi", OjoIzquierdo.Di),
            new ReportParameter("ojoIzqAd", OjoIzquierdo.Ad),
            new ReportParameter("ojoIzqAp", OjoIzquierdo.Ap),
            new ReportParameter("ojoDerEsferico", OjoDerecho.Esferico),
            new ReportParameter("ojoDerCilindrico", OjoDerecho.Cilindrico),
            new ReportParameter("ojoDerEje", OjoDerecho.Eje),
            new ReportParameter("ojoDerAdicion", OjoDerecho.Adicion),
            new ReportParameter("ojoDerDi", OjoDerecho.Di),
            new ReportParameter("ojoDerAd", OjoDerecho.Ad),
            new ReportParameter("ojoDerAp", OjoDerecho.Ap),
            new ReportParameter("regOjosObservaciones", RegistroOjos.Observaciones)
        };
            if (RegistroLentesContacto != null && LenteContactoIzq != null && LenteContactoDer != null)
            {
                parameters[0] = new ReportParameter("isLentesContacto", "true");
                parameters.Add(new ReportParameter("lenteContactoIzqEsferico", LenteContactoIzq.Esferico));
                parameters.Add(new ReportParameter("lenteContactoIzqCilindrico", LenteContactoIzq.Cilindrico));
                parameters.Add(new ReportParameter("lenteContactoIzqEje", LenteContactoIzq.Eje));
                parameters.Add(new ReportParameter("lenteContactoIzqAdicion", LenteContactoIzq.Adicion));
                parameters.Add(new ReportParameter("lenteContactoIzqDia", LenteContactoIzq.Dia));
                parameters.Add(new ReportParameter("lenteContactoIzqCb", LenteContactoIzq.Cb));
                parameters.Add(new ReportParameter("lenteContactoDerEsferico", LenteContactoDer.Esferico));
                parameters.Add(new ReportParameter("lenteContactoDerCilindrico", LenteContactoDer.Cilindrico));
                parameters.Add(new ReportParameter("lenteContactoDerEje", LenteContactoDer.Eje));
                parameters.Add(new ReportParameter("lenteContactoDerAdicion", LenteContactoDer.Adicion));
                parameters.Add(new ReportParameter("lenteContactoDerDia", LenteContactoDer.Dia));
                parameters.Add(new ReportParameter("lenteContactoDerCb", LenteContactoDer.Cb));
                parameters.Add(new ReportParameter("lenteContactosObservaciones", RegistroLentesContacto.Observaciones));
            }
            else
            {
                parameters.Add(new ReportParameter("lenteContactoIzqEsferico", " "));
                parameters.Add(new ReportParameter("lenteContactoIzqCilindrico", " "));
                parameters.Add(new ReportParameter("lenteContactoIzqEje", " "));
                parameters.Add(new ReportParameter("lenteContactoIzqAdicion", " "));
                parameters.Add(new ReportParameter("lenteContactoIzqDia", " "));
                parameters.Add(new ReportParameter("lenteContactoIzqCb", " "));
                parameters.Add(new ReportParameter("lenteContactoDerEsferico", " "));
                parameters.Add(new ReportParameter("lenteContactoDerCilindrico", " "));
                parameters.Add(new ReportParameter("lenteContactoDerEje", " "));
                parameters.Add(new ReportParameter("lenteContactoDerAdicion", " "));
                parameters.Add(new ReportParameter("lenteContactoDerDia", " "));
                parameters.Add(new ReportParameter("lenteContactoDerCb", " "));
                parameters.Add(new ReportParameter("lenteContactosObservaciones", " "));
            }
            if (RegistroLentesConvencionales != null && LenteConvencionalIzq != null && LenteConvencionalDer != null)
            {
                parameters[1] = new ReportParameter("isLentesConvencionales", "true");
                parameters.Add(new ReportParameter("lenteConvencionalIzqEsferico", LenteConvencionalIzq.Esferico));
                parameters.Add(new ReportParameter("lenteConvencionalIzqCilindrico", LenteConvencionalIzq.Cilindrico));
                parameters.Add(new ReportParameter("lenteConvencionalIzqEje", LenteConvencionalIzq.Eje));
                parameters.Add(new ReportParameter("lenteConvencionalIzqAdicion", LenteConvencionalIzq.Adicion));
                parameters.Add(new ReportParameter("lenteConvencionalIzqDia", LenteConvencionalIzq.Dia));
                parameters.Add(new ReportParameter("lenteConvencionalIzqCb", LenteConvencionalIzq.Cb));
                parameters.Add(new ReportParameter("lenteConvencionalDerEsferico", LenteConvencionalDer.Esferico));
                parameters.Add(new ReportParameter("lenteConvencionalDerCilindrico", LenteConvencionalDer.Cilindrico));
                parameters.Add(new ReportParameter("lenteConvencionalDerEje", LenteConvencionalDer.Eje));
                parameters.Add(new ReportParameter("lenteConvencionalDerAdicion", LenteConvencionalDer.Adicion));
                parameters.Add(new ReportParameter("lenteConvencionalDerDia", LenteConvencionalDer.Dia));
                parameters.Add(new ReportParameter("lenteConvencionalDerCb", LenteConvencionalDer.Cb));
                parameters.Add(new ReportParameter("lenteConvencionalesObservaciones", RegistroLentesConvencionales.Observaciones));
            }
            else
            {
                parameters.Add(new ReportParameter("lenteConvencionalIzqEsferico", " "));
                parameters.Add(new ReportParameter("lenteConvencionalIzqCilindrico", " "));
                parameters.Add(new ReportParameter("lenteConvencionalIzqEje", " "));
                parameters.Add(new ReportParameter("lenteConvencionalIzqAdicion", " "));
                parameters.Add(new ReportParameter("lenteConvencionalIzqDia", " "));
                parameters.Add(new ReportParameter("lenteConvencionalIzqCb", " "));
                parameters.Add(new ReportParameter("lenteConvencionalDerEsferico", " "));
                parameters.Add(new ReportParameter("lenteConvencionalDerCilindrico", " "));
                parameters.Add(new ReportParameter("lenteConvencionalDerEje", " "));
                parameters.Add(new ReportParameter("lenteConvencionalDerAdicion", " "));
                parameters.Add(new ReportParameter("lenteConvencionalDerDia", " "));
                parameters.Add(new ReportParameter("lenteConvencionalDerCb", " "));
                parameters.Add(new ReportParameter("lenteConvencionalesObservaciones", " "));
            }
            string ruta = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "\\Reports\\Recibo.rdlc";
            ReportViewer report = new ReportViewer();
            report.ProcessingMode = ProcessingMode.Local;
            report.LocalReport.ReportPath = ruta;
            report.LocalReport.SetParameters(parameters);
            Warning[] warnings = null;
            string[] streams = null;
            string deviceInfo = string.Empty;
            string mimeType = string.Empty;
            _ = string.Empty;
            _ = string.Empty;
            _ = string.Empty;
            string encoding;
            string fileNameExtension;
            byte[] bytes = report.LocalReport.Render("PDF", deviceInfo, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
            dispatcher.Invoke(delegate
            {
                Mensaje = "¡Recibo de " + Paciente.Nombre + " generado exitosamente!";
                idMensaje = 1;
                Task.Run(delegate
                {
                    BorrarMensaje();
                });
                string text = "";
                if (parametros["PDF_Output"] == "default")
                {
                    text = "RecibosGenerados/";
                }
                else
                {
                    text = parametros["PDF_Output"].Replace("\"", "");
                    if (text.Last() != '\\')
                    {
                        text += "\\";
                    }
                    if (text.IndexOfAny(Path.GetInvalidPathChars()) != -1)
                    {
                        idMensaje = 3;
                        Mensaje = "La ruta: '" + ruta + "' no es válida, se almaceno en default";
                        text = "RecibosGenerados/";
                    }
                    if (!Directory.Exists(text))
                    {
                        Directory.CreateDirectory(text);
                    }
                }
                string text2 = parametros["PDF_Name"].Replace("$nombre$", Paciente.Nombre ?? "").Replace("$edad$", $"{Paciente.Edad}").Replace("$id$", $"{Paciente.Id}")
                    .Replace("$cp$", Paciente.Cp ?? "")
                    .Replace("$direccion$", Paciente.Direccion ?? "")
                    .Replace("$fecha$", Paciente.Fecha.Value.Date.ToString(parametros["PDF_Fecha"].Remove(parametros["PDF_Fecha"].Length - 1).Remove(0) ?? "") ?? "");
                using (FileStream fileStream = new FileStream(text + text2.Replace("\"", "") + ".pdf", FileMode.Create))
                {
                    fileStream.Write(bytes, 0, bytes.Length);
                    Process.Start(new ProcessStartInfo(fileStream.Name)
                    {
                        UseShellExecute = true
                    });
                }
                IsGenerandoRecibo = false;
            });
        }

        public void BuscarPacientes()
        {
            while ((double)Cronometro.ElapsedMilliseconds < TimeSpan.FromSeconds(1.0).TotalMilliseconds)
            {
            }
            Cronometro.Stop();
            Cronometro.Reset();
            PacientesView = new ObservableCollection<Paciente>();
            if (string.IsNullOrWhiteSpace(Buscar))
            {
                PacientesView = new ObservableCollection<Paciente>(Pacientes.OrderByDescending((Paciente x) => x.Fecha));
                return;
            }
            string buscarLower = Buscar.ToLower();
            if (BuscarID == 0 || BuscarID == 1 || BuscarID == 2)
            {
                foreach (Paciente pa in Pacientes)
                {
                    if (pa.Nombre.ToLower().Contains(buscarLower))
                    {
                        PacientesView.Add(pa);
                    }
                }
                return;
            }
            if (BuscarID == 3 || BuscarID == 4)
            {
                int x2 = 0;
                if (int.TryParse(buscarLower, out x2))
                {
                    foreach (Paciente pa2 in Pacientes)
                    {
                        if (pa2.Edad == x2)
                        {
                            PacientesView.Add(pa2);
                        }
                    }
                    return;
                }
                Mensaje = "El valor " + buscarLower + " no es numérico";
                idMensaje = 1;
                Task.Run(delegate
                {
                    BorrarMensaje();
                });
                return;
            }
            if (BuscarID == 5 || BuscarID == 6)
            {
                foreach (Paciente pa3 in Pacientes)
                {
                    if (pa3.Direccion.ToLower().Contains(buscarLower))
                    {
                        PacientesView.Add(pa3);
                    }
                }
                return;
            }
            if (BuscarID == 7 || BuscarID == 8)
            {
                foreach (Paciente pa4 in Pacientes)
                {
                    if (pa4.Telefono.ToLower().Contains(buscarLower))
                    {
                        PacientesView.Add(pa4);
                    }
                }
                return;
            }
            if (BuscarID != 9 && BuscarID != 10)
            {
                return;
            }
            foreach (Paciente pa5 in Pacientes)
            {
                if (pa5.Nombre.ToLower().Contains(buscarLower))
                {
                    PacientesView.Add(pa5);
                }
            }
        }

        public void GuardareImprimirPaciente()
        {
            if (Validate())
            {
                OjoIzquierdo.IdLado = 0uL;
                OjoDerecho.IdLado = 1uL;
                RegistroOjos.Ojo.Add(OjoIzquierdo);
                RegistroOjos.Ojo.Add(OjoDerecho);
                Paciente.Registro.Add(RegistroOjos);
                if (IsLentesConvencionales)
                {
                    LenteConvencionalIzq.IdLado = 0uL;
                    LenteConvencionalDer.IdLado = 1uL;
                    LenteConvencionalIzq.IdTipo = 0uL;
                    LenteConvencionalDer.IdTipo = 0uL;
                    RegistroLentesConvencionales.Lente.Add(LenteConvencionalIzq);
                    RegistroLentesConvencionales.Lente.Add(LenteConvencionalDer);
                    Paciente.Registro.Add(RegistroLentesConvencionales);
                }
                if (IsLentesContacto)
                {
                    LenteContactoIzq.IdLado = 0uL;
                    LenteContactoDer.IdLado = 1uL;
                    LenteContactoIzq.IdTipo = 1uL;
                    LenteContactoDer.IdTipo = 1uL;
                    RegistroLentesContacto.Lente.Add(LenteContactoIzq);
                    RegistroLentesContacto.Lente.Add(LenteContactoDer);
                    Paciente.Registro.Add(RegistroLentesContacto);
                }
                try
                {
                    reposPacientes.AgregarPaciente(Paciente);
                    Mensaje = "Paciente " + Paciente.Nombre + " registrado correctamente";
                    idMensaje = 1;
                    Ventana = Vista.Main;
                    Imprimir();
                    return;
                }
                catch (Exception ex)
                {
                    Mensaje = ex.Message;
                    idMensaje = 2;
                    Ventana = Vista.Main;
                    return;
                }
            }
            idMensaje = 2;
            Task.Run(delegate
            {
                BorrarMensaje();
            });
        }

        public void AutoUpdate()
        {
            try
            {
                int puerto = 35002;
                IPEndPoint ep = new IPEndPoint(IPAddress.Any, puerto);
                listener = new UdpClient();
                listener.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                listener.Client.Bind(ep);
                reposLocalDB.sincronizar();
                Pacientes = new List<Paciente>(reposLocalDB.GetAll());
                IsConnectionDB = true;
                while (true)
                {
                    byte[] datos = listener.Receive(ref ep);
                    if (datos.Length > 0 && !IsSending)
                    {
                        string mensaje = Encoding.UTF8.GetString(datos);
                        Paciente pac = JsonConvert.DeserializeObject<Paciente>(mensaje);
                        dispatcher.Invoke(() =>
                        {
                            Paciente nuevoPac = reposPacientes.GetPacienteById(pac.Id);
                            if(nuevoPac != null)
                            {
                                if (reposLocalDB.GetById(nuevoPac.Id) != null)
                                {
                                    reposLocalDB.ActualizarPaciente(nuevoPac);
                                    Pacientes = new List<Paciente>(reposLocalDB.GetAll().OrderByDescending(x=>x.Fecha));
                                    PacientesView = new ObservableCollection<Paciente>(Pacientes);
                                }
                                else
                                {
                                    reposLocalDB.AgregarPaciente(nuevoPac);
                                    Pacientes.Add(nuevoPac);
                                    PacientesView.Add(nuevoPac);
                                }
                                
                            }
                            else
                            {
                                reposLocalDB.EliminarPaciente(pac);
                                Pacientes.Remove(pac);
                            }
                        });
                        /*
                        var infos = mensaje.Split('|');
                        Mensaje = infos[0];
                        Tipo = int.Parse(infos[1]);
                        ThreadSafeEventLaunch();
                        */
                    }
                    else
                    {
                        IsSending = false;
                    }
                }
                /*
                double seg = 10.0;
                if (parametros.ContainsKey("checkDB") && !double.TryParse(parametros["checkDB"], out seg))
                {
                    seg = 10.0;
                }
                while (true)
                {
                    if (!Consultado)
                    {
                        Consultado = true;
                        reposLocalDB.sincronizar();
                        Pacientes = new List<Paciente>(reposLocalDB.GetAll());
                        IsConnectionDB = true;
                        if (Ventana == Vista.VerPacientes)
                        {
                            if (Cronometro.IsRunning)
                            {
                                Cronometro.Restart();
                            }
                            else
                            {
                                Task.Run(delegate
                                {
                                    BuscarPacientes();
                                });
                                Cronometro.Start();
                            }
                        }
                        Consultado = false;
                    }
                    Thread.Sleep(TimeSpan.FromSeconds(seg));
                }*/


            }
            catch (Exception ex)
            {
                IsConnectionDB = false;
                idMensaje = 2;
                Mensaje = ex.Message;
                Task.Run(delegate
                {
                    BorrarMensaje();
                });
            }
        }

        /*
        void ThreadSafeEventLaunch()
        {
            if (MensajeRecibido != null)
            {
                foreach (var d in MensajeRecibido.GetInvocationList())
                {
                    ISynchronizeInvoke i = d.Target as ISynchronizeInvoke;
                    i.Invoke(MensajeRecibido, null);
                }
            }
        }*/

        public void VerPacientesDesdePaciente()
        {
            VaciarTodoRegistros();
            if (!Consultado)
            {
                Consultado = true;
                reposLocalDB.sincronizar();
                Pacientes = new List<Paciente>(reposLocalDB.GetAll());
                Consultado = false;
            }
            PacientesView = new ObservableCollection<Paciente>(Pacientes.OrderByDescending((Paciente x) => x.Fecha));
            Ventana = Vista.VerPacientes;
            BuscarID = 0;
        }

        public void VerEliminarPaciente()
        {
            Mensaje = "¿Seguro de eliminar a " + Paciente.Nombre + "?";
            idMensaje = 4;
            Task.Run(delegate
            {
                BorrarMensaje();
            });
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(Paciente.Nombre))
            {
                Mensaje = "Por favor proporcione el nombre";
                return false;
            }
            if (string.IsNullOrWhiteSpace(Paciente.Direccion))
            {
                Mensaje = "Por favor proporcione la direccion";
                return false;
            }
            if (Paciente.Direccion.Length >= 100)
            {
                Mensaje = "La direccion es muy extensa, por favor acortelo";
                return false;
            }
            if (Paciente.Nombre.Length >= 80)
            {
                Mensaje = "El nombre es muy extenso, por favor acortelo";
                return false;
            }
            if (Paciente.Edad == 0)
            {
                Mensaje = "Edad no es numerico";
                return false;
            }
            if (!string.IsNullOrWhiteSpace(Paciente.Cp) && Paciente.Cp.Length >= 8)
            {
                Mensaje = "El código postal es muy extenso, por favor acortelo";
                return false;
            }
            if (string.IsNullOrWhiteSpace(Paciente.Cp))
            {
                Mensaje = "Por favor proporcione el código postal";
                return false;
            }
            return true;
        }

        public void EliminarPaciente()
        {
            if (Paciente != null)
            {
                reposPacientes.EliminarPaciente(Paciente.Id);
                if (!Consultado)
                {
                    Consultado = true;
                    reposLocalDB.sincronizar();
                    Pacientes = new List<Paciente>(reposLocalDB.GetAll());
                    Consultado = false;
                }
                PacientesView = new ObservableCollection<Paciente>(Pacientes.OrderByDescending((Paciente x) => x.Fecha));
                Ventana = Vista.VerPacientes;
                BuscarID = 0;
                Mensaje = Paciente.Nombre + " ha sido eliminado";
                idMensaje = 1;
                Task.Run(delegate
                {
                    BorrarMensaje();
                });
            }
        }

        public void MensajePausar()
        {
            TimerMensaje.Stop();
        }

        public void MensajeBorrar()
        {
            TimerMensaje.Reset();
            TimerMensaje.Start();
        }

        public void BuscarNombreCategoria()
        {
            if (BuscarID != 1)
            {
                BuscarID = 1;
                PacientesView = new ObservableCollection<Paciente>(PacientesView.OrderBy((Paciente x) => x.Nombre));
            }
            else
            {
                BuscarID = 2;
                PacientesView = new ObservableCollection<Paciente>(PacientesView.OrderByDescending((Paciente x) => x.Nombre));
            }
        }

        public void BuscarEdadCategoria()
        {
            if (BuscarID != 3)
            {
                BuscarID = 3;
                PacientesView = new ObservableCollection<Paciente>(from x in PacientesView
                                                                   orderby x.Edad, x.Nombre
                                                                   select x);
            }
            else
            {
                BuscarID = 4;
                PacientesView = new ObservableCollection<Paciente>(from x in PacientesView
                                                                   orderby x.Edad descending, x.Nombre
                                                                   select x);
            }
        }

        public void BuscarDireccionCategoria()
        {
            if (BuscarID != 5)
            {
                BuscarID = 5;
                PacientesView = new ObservableCollection<Paciente>(from x in PacientesView
                                                                   orderby x.Direccion, x.Nombre
                                                                   select x);
            }
            else
            {
                BuscarID = 6;
                PacientesView = new ObservableCollection<Paciente>(from x in PacientesView
                                                                   orderby x.Direccion descending, x.Nombre
                                                                   select x);
            }
        }

        public void BuscarTelefonoCategoria()
        {
            if (BuscarID != 7)
            {
                BuscarID = 7;
                PacientesView = new ObservableCollection<Paciente>(from x in PacientesView
                                                                   orderby x.Telefono, x.Nombre
                                                                   select x);
            }
            else
            {
                BuscarID = 8;
                PacientesView = new ObservableCollection<Paciente>(from x in PacientesView
                                                                   orderby x.Telefono descending, x.Nombre
                                                                   select x);
            }
        }

        public void BuscarFechaCategoria()
        {
            if (BuscarID != 9)
            {
                BuscarID = 9;
                PacientesView = new ObservableCollection<Paciente>(from x in PacientesView
                                                                   orderby x.Fecha, x.Nombre
                                                                   select x);
            }
            else
            {
                BuscarID = 10;
                PacientesView = new ObservableCollection<Paciente>(from x in PacientesView
                                                                   orderby x.Fecha descending, x.Nombre
                                                                   select x);
            }
        }

        public void VerRecibos()
        {
            string Ruta = "";
            Ruta = ((!parametros["PDF_Output"].Contains("default")) ? parametros["PDF_Output"] : (Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "\\RecibosGenerados\\"));
            Process.Start("explorer.exe", Ruta);
        }

        private void readParameters()
        {
            if (!File.Exists("config.ini"))
            {
                FileStream fileStreamUpdate = new FileStream("config.ini", FileMode.Create);
                byte[] buffer = Encoding.UTF8.GetBytes(File.ReadAllText("./Assets/config.ini"));
                fileStreamUpdate.Write(buffer, 0, buffer.Length);
                fileStreamUpdate.Close();
            }
            string datos = File.ReadAllText("config.ini");
            if (datos.Length != 0)
            {
                string[] campos = datos.Split("\r\n");
                bool comenzarDB = false;
                bool comenzar = false;
                string[] array = campos;
                foreach (string item in array)
                {
                    if (item.Contains("###MySQL Connection###"))
                    {
                        comenzarDB = true;
                    }
                    else if (comenzarDB)
                    {
                        if (item.Contains("#end#"))
                        {
                            comenzarDB = false;
                        }
                        else
                        {
                            string[] itemSeparado = item.Split(": ");
                            parametros.Add(itemSeparado[0], itemSeparado[1]);
                        }
                    }
                    else if (item.Contains("###Settings###"))
                    {
                        comenzar = true;
                    }
                    else if (comenzar)
                    {
                        if (item.Contains("#end#"))
                        {
                            break;
                        }
                        else
                        {
                            string[] itemSeparado = item.Split(": ");
                            parametros.Add(itemSeparado[0], itemSeparado[1]);
                        }
                    }
                }
                Ajustes = new Ajuste
                {
                    PDF_Fecha = parametros.ContainsKey("PDF_Fecha") ? parametros["PDF_Fecha"].Remove(parametros["PDF_Fecha"].Length-1) : "",
                    PDF_Name = parametros.ContainsKey("PDF_Name") ? parametros["PDF_Name"] : "",
                    PDF_Output = parametros.ContainsKey("PDF_Output") ? parametros["PDF_Output"] : "",
                    Autoupdate = parametros.ContainsKey("autoupdate") ? parametros["autoupdate"] == "true" ? true : false : false,
                    CheckDB = parametros.ContainsKey("checkDB") ? int.TryParse(parametros["checkDB"], out int x) ? x : 0 : 0
                };
                BaseDeDatos = new BaseDatos
                {
                    Database = parametros.ContainsKey("database") ? parametros["database"] : "",
                    Server = parametros.ContainsKey("server") ? parametros["server"] : "",
                    Username = parametros.ContainsKey("user") ? parametros["user"] : "",
                    Password = parametros.ContainsKey("password") ? parametros["password"] : ""
                };
            }
            if (parametros.ContainsKey("autoupdate") && parametros["autoupdate"].Contains("true"))
            {
                Task.Run(AutoUpdate);
                return;
            }
            try
            {
                reposLocalDB.sincronizar();
                IsConnectionDB = true;
            }
            catch (Exception)
            {
                idMensaje = 2;
                Mensaje = "No se logro conectarse con la base de datos";
            }
        }

        public string RemoverPrimerYUltimo(string cadena)
        {
            string resultado = cadena.Remove(cadena.Length - 1).Remove(0);
            return resultado;
        }

        public void GuardarAjustes()
        {
            if (!File.Exists("config.ini"))
            {
                FileStream fileStreamUpdate = new FileStream("config.ini", FileMode.Create);
                byte[] buffer = Encoding.UTF8.GetBytes(File.ReadAllText("./Assets/config.ini"));
                fileStreamUpdate.Write(buffer, 0, buffer.Length);
                fileStreamUpdate.Close();
            }
            string datos = File.ReadAllText("config.ini");
            if (datos.Length != 0)
            {
                string[] campos = datos.Split("\r\n");
                bool comenzar = false;
                string[] array = campos;
                foreach (string item in array)
                {
                    if (item.Contains("###Settings###"))
                    {
                        comenzar = true;
                    }
                    else if (comenzar)
                    {
                        if (item.Contains("#end#"))
                        {
                            break;
                        }
                        string[] itemSeparado = item.Split(": ");
                        parametros.Add(itemSeparado[0], itemSeparado[1]);
                    }
                }
            }
        }

        public void Update()
        {
            if (!Consultado)
            {
                File.Delete("lastUpdate.dt");
                Consultado = true;
                reposLocalDB.sincronizar();
                Pacientes = new List<Paciente>(reposLocalDB.GetAll());
                Consultado = false;
            }
            PacientesView = new ObservableCollection<Paciente>(Pacientes.OrderByDescending((Paciente x) => x.Fecha));
            Ventana = Vista.VerPacientes;
            BuscarID = 0;
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        public OpticaViewModel()
        {
            try
            {
                dispatcher = Dispatcher.CurrentDispatcher;
                readParameters();
                Ventana = Vista.Main;
                Pacientes = reposLocalDB.GetAll();
                VerMainDesdeAgregarCommand = new RelayCommand(VerMainDesdeAgregar);
                VerNuevoPacienteCommand = new RelayCommand(VerNuevoPaciente);
                GuardarPacienteCommand = new RelayCommand(GuardarPaciente);
                VerPacientesCommand = new RelayCommand(VerPacientes);
                VerPacienteCommand = new RelayCommand(VerPaciente);
                VerAcercaDeCommand = new RelayCommand(VerAcercaDe);
                VerAjustesCommand = new RelayCommand(VerAjustes);
                VerPacientesDesdePacienteCommand = new RelayCommand(VerPacientesDesdePaciente);
                VerMainDesdePacientesCommand = new RelayCommand(VerMainDesdePacientes);
                ImprimirCommand = new RelayCommand(Imprimir);
                CerrarMensajeCommand = new RelayCommand(CerrarMensaje);
                ActualizarPacienteCommand = new RelayCommand(ActualizarPaciente);
                EliminarPacienteCommand = new RelayCommand(EliminarPaciente);
                VerEliminarPacienteCommand = new RelayCommand(VerEliminarPaciente);
                GuardarEImprimirPacienteCommand = new RelayCommand(GuardareImprimirPaciente);
                MensajePausarCommand = new RelayCommand(MensajePausar);
                MensajeBorrarCommand = new RelayCommand(MensajeBorrar);
                BuscarNombreCategoriaCommand = new RelayCommand(BuscarNombreCategoria);
                BuscarEdadCategoriaCommand = new RelayCommand(BuscarEdadCategoria);
                BuscarDireccionCategoriaCommand = new RelayCommand(BuscarDireccionCategoria);
                BuscarTelefonoCategoriaCommand = new RelayCommand(BuscarTelefonoCategoria);
                BuscarFechaCategoriaCommand = new RelayCommand(BuscarFechaCategoria);
                VerRecibosCommand = new RelayCommand(VerRecibos);
                UpdateCommand = new RelayCommand(Update);
            }
            catch (Exception ex)
            {
             //   MessageBox.Show("Error", ex.Message);
            }
        }
    }
    public class Ajuste
    {
        public string PDF_Output { get; set; }
        public string PDF_Name { get; set; }
        public string PDF_Fecha { get; set; }
        public bool Autoupdate { get; set; }
        public int CheckDB { get; set; }
    }
    public class BaseDatos
    {
        public string Server { get; set; }
        public string Database { get; set; }
        public string Password { get; set; }
        public string Username { get; set; }
    }
}
