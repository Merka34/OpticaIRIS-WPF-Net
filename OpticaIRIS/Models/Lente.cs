using System;
using System.Collections.Generic;

namespace OpticaIRIS.Models;

public partial class Lente
{
    public int Id { get; set; }

    public ulong IdLado { get; set; }

    public int IdRegistro { get; set; }

    public ulong IdTipo { get; set; }

    public string? Adicion { get; set; }

    public string? Cb { get; set; }

    public string? Cilindrico { get; set; }

    public string? Dia { get; set; }

    public string? Eje { get; set; }

    public string? Esferico { get; set; }

    public virtual Registro IdRegistroNavigation { get; set; } = null!;
}
