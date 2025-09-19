using System;
using System.Collections.Generic;

namespace OpticaIRIS.Models;

public partial class Ojo
{
    public int Id { get; set; }

    public ulong IdLado { get; set; }

    public int IdRegistro { get; set; }

    public string? Ad { get; set; }

    public string? Adicion { get; set; }

    public string? Ap { get; set; }

    public string? Cilindrico { get; set; }

    public string? Di { get; set; }

    public string? Eje { get; set; }

    public string? Esferico { get; set; }

    public virtual Registro IdRegistroNavigation { get; set; } = null!;
}
