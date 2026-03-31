using System;
using System.Collections.Generic;

namespace AkilliAtikSistemi.Models;

public partial class Rotalar
{
    public int RotaId { get; set; }

    public int AracId { get; set; }

    public int PersonelId { get; set; }

    public DateOnly Tarih { get; set; }

    public string? Durum { get; set; }

    public virtual Araclar Arac { get; set; } = null!;

    public virtual Personeller Personel { get; set; } = null!;

    public virtual ICollection<RotaDetay> RotaDetays { get; set; } = new List<RotaDetay>();
}
