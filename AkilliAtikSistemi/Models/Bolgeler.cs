using System;
using System.Collections.Generic;

namespace AkilliAtikSistemi.Models;

public partial class Bolgeler
{
    public int BolgeId { get; set; }

    public string BolgeAdi { get; set; } = null!;

    public string? PostaKodu { get; set; }

    public virtual ICollection<Konteynerler> Konteynerlers { get; set; } = new List<Konteynerler>();
}
