using System;
using System.Collections.Generic;

namespace BlazorApp1.Models;

public partial class HoaDon
{
    public int MaHd { get; set; }

    public DateTime? NgayLap { get; set; }

    public decimal? TongTien { get; set; }

    public int? MaKh { get; set; }

    public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();

    public virtual KhachHang? MaKhNavigation { get; set; }
}
