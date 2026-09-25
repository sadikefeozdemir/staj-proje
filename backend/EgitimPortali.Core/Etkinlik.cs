using System;
using System.Collections.Generic;
using System.Text;

namespace EgitimPortali.Core;

public class Etkinlik
{
    public int Id { get; set; }
    public string Baslik { get; set; }
    public DateTime Tarih { get; set; }
    public int Kontenjan { get; set; }
}