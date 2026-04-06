using System;
using System.Collections.Generic;

namespace BlazorApp1.Models;

public partial class SanPham
{
    public int MaSp { get; set; }

    public string TenSp { get; set; } = null!;

    public decimal? GiaBan { get; set; }

    public int? SoLuongTon { get; set; }

    public int? MaLoai { get; set; }

    public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();

    public virtual LoaiSanPham? MaLoaiNavigation { get; set; }
}
