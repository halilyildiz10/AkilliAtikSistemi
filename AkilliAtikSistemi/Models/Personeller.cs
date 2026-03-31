using System;
using System.Collections.Generic;

namespace AkilliAtikSistemi.Models;

public partial class Personeller
{
    public int PersonelId { get; set; }

    public string Ad { get; set; } = null!;

    public string Soyad { get; set; } = null!;

    public string? Telefon { get; set; }

    public string? Rol { get; set; }

    public virtual ICollection<Rotalar> Rotalars { get; set; } = new List<Rotalar>();
}
