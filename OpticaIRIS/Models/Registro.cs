using System;
using System.Collections.Generic;

namespace OpticaIRIS.Models;

public partial class Registro
{
    public int Id { get; set; }

    public int IdPaciente { get; set; }

    public string? Observaciones { get; set; }

    public string? Notas { get; set; }

    public virtual Paciente IdPacienteNavigation { get; set; } = null!;

    public virtual ICollection<Lente> Lente { get; set; } = new List<Lente>();

    public virtual ICollection<Ojo> Ojo { get; set; } = new List<Ojo>();
}
