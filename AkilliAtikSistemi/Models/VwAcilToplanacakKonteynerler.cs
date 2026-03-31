using System;
using System.Collections.Generic;

namespace AkilliAtikSistemi.Models;

public partial class VwAcilToplanacakKonteynerler
{
    public int KonteynerId { get; set; }

    public string Mahalle { get; set; } = null!;

    public decimal Kapasite { get; set; }

    public byte? DolulukOrani { get; set; }

    public string? KordinatX { get; set; }

    public string? KordinatY { get; set; }
}
