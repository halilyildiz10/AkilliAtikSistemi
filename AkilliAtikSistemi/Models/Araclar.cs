using System;
using System.Collections.Generic;

namespace AkilliAtikSistemi.Models;

public partial class Araclar
{
    public int AracId { get; set; }

    public string Plaka { get; set; } = null!;

    public int TasimaKapasitesi { get; set; }

    public bool? AktifMi { get; set; }

    public virtual ICollection<Rotalar> Rotalars { get; set; } = new List<Rotalar>();
}
