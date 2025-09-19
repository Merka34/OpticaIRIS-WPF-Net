using System;
using System.Collections.Generic;

namespace OpticaIRIS.Models;

public partial class Paciente
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public int Edad { get; set; }

    public string Direccion { get; set; } = null!;

    public string Cp { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public DateTime? Fecha { get; set; }

    public ulong? Eliminado { get; set; }

    public DateTime? Timestamp { get; set; }

    public virtual ICollection<Registro> Registro { get; set; } = new List<Registro>();
}
