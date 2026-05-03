using System;
using System.Collections.Generic;

namespace Aradf.Models;

public partial class Ogrencid
{
    public int Id { get; set; }

    public string Ad { get; set; } = null!;

    public string Soyad { get; set; } = null!;
}
