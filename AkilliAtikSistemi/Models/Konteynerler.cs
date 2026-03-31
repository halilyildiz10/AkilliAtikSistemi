using System;
using System.Collections.Generic;

namespace AkilliAtikSistemi.Models;

public partial class Konteynerler
{
    public int KonteynerId { get; set; }

    public int BolgeId { get; set; }

    public decimal Kapasite { get; set; }

    public byte? DolulukOrani { get; set; }

    public string? KordinatX { get; set; }

    public string? KordinatY { get; set; }

    public DateTime? SonBosaltilmaTarihi { get; set; }

    public virtual Bolgeler Bolge { get; set; } = null!;

    public virtual ICollection<RotaDetay> RotaDetays { get; set; } = new List<RotaDetay>();
}
