using System;
using System.Collections.Generic;

namespace AkilliAtikSistemi.Models;

public partial class RotaDetay
{
    public int RotaDetayId { get; set; }

    public int RotaId { get; set; }

    public int KonteynerId { get; set; }

    public int ToplamaSirasi { get; set; }

    public bool? ToplandiMi { get; set; }

    public virtual Konteynerler Konteyner { get; set; } = null!;

    public virtual Rotalar Rota { get; set; } = null!;
}
