using System;
using System.Collections.Generic;
class RiwayatTransaksi
{
    private string jenisPesanan;
    private int jumlahCup;
    private DateTime tanggalBeli;
    public RiwayatTransaksi(string jenisPesanan, int jumlahCup, DateTime tanggalBeli)
    {
        this.jenisPesanan = jenisPesanan;
        this.jumlahCup = jumlahCup;
        this.tanggalBeli = tanggalBeli;
    }
    public string GetJenisPesanan() => jenisPesanan;
    public int GetJumlahCup() => jumlahCup;
    public DateTime GetTanggalBeli() => tanggalBeli;
}
abstract class PesananKopi
{
    private string namaPelanggan;
    private string nomorAntrian;
    private string menuKopi;
    private List<RiwayatTransaksi> daftarRiwayat = new List<RiwayatTransaksi>();
    public PesananKopi(string namaPelanggan, string nomorAntrian, string menuKopi)
    {
        this.namaPelanggan = namaPelanggan;
        this.nomorAntrian = nomorAntrian;
        this.menuKopi = menuKopi;
    }
    public string GetNamaPelanggan() => namaPelanggan;
    public void SetNamaPelanggan(string value) => namaPelanggan = value;

    public string GetNomorAntrian() => nomorAntrian;
    public void SetNomorAntrian(string value) => nomorAntrian = value;

    public string GetMenuKopi() => menuKopi;
    public void SetMenuKopi(string value) => menuKopi = value;

    public void TampilInfo()
    {
        Console.WriteLine($"Nama: {namaPelanggan} | No: {nomorAntrian} | Menu: {menuKopi}");
    }
    public abstract double HitungTotalBayar();
    public void TambahTransaksi(string jenisPesanan, int jumlahCup)
    {
        daftarRiwayat.Add(new RiwayatTransaksi(jenisPesanan, jumlahCup, DateTime.Now));
    }
    public void CetakRiwayat()
    {
        for (int i = 0; i < daftarRiwayat.Count; i++)
        {
            RiwayatTransaksi r = daftarRiwayat[i];
            string tanggal = r.GetTanggalBeli().ToString("dd-MM-yyyy");
            Console.WriteLine($"{i + 1}. {r.GetJenisPesanan()} | {r.GetJumlahCup()} cup | {tanggal}");
        }
    }
}
class PesananDineIn : PesananKopi
{
    private int jumlahCup;
    private double hargaPerCup;

    public PesananDineIn(string namaPelanggan, string nomorAntrian,
                         string menuKopi, int jumlahCup, double hargaPerCup)
        : base(namaPelanggan, nomorAntrian, menuKopi)
    {
        this.jumlahCup = jumlahCup;
        this.hargaPerCup = hargaPerCup;
    }
    public int GetJumlahCup() => jumlahCup;
    public void SetJumlahCup(int v) => jumlahCup = v;
    public double GetHargaPerCup() => hargaPerCup;
    public void SetHargaPerCup(double v) => hargaPerCup = v;
    public override double HitungTotalBayar()
    {
        return jumlahCup * hargaPerCup;
    }
    public void Proses()
    {
        TampilInfo();
        Console.WriteLine($"Total: Rp {HitungTotalBayar()}");
        TambahTransaksi("Dine In", jumlahCup);
        CetakRiwayat();
    }
}
class PesananTakeAway : PesananKopi
{
    private int jumlahCup;
    private double hargaPerCup;
    private double biayaKemasan;

    public PesananTakeAway(string namaPelanggan, string nomorAntrian,
                           string menuKopi, int jumlahCup,
                           double hargaPerCup, double biayaKemasan)
        : base(namaPelanggan, nomorAntrian, menuKopi)
    {
        this.jumlahCup = jumlahCup;
        this.hargaPerCup = hargaPerCup;
        this.biayaKemasan = biayaKemasan;
    }

    public int GetJumlahCup() => jumlahCup;
    public void SetJumlahCup(int v) => jumlahCup = v;
    public double GetHargaPerCup() => hargaPerCup;
    public void SetHargaPerCup(double v) => hargaPerCup = v;
    public double GetBiayaKemasan() => biayaKemasan;
    public void SetBiayaKemasan(double v) => biayaKemasan = v;
    public override double HitungTotalBayar()
    {
        return (jumlahCup * hargaPerCup) + biayaKemasan;
    }
    public void Proses()
    {
        TampilInfo();
        Console.WriteLine($"Total: Rp {HitungTotalBayar()}");
        TambahTransaksi("Take Away", jumlahCup);
        CetakRiwayat();
    }
}
class Program
{
    static void Main()
    {

        var pesanan = new PesananTakeAway(
            namaPelanggan: "Siti",
            nomorAntrian: "A01",
            menuKopi: "Latte",
            jumlahCup: 2,
            hargaPerCup: 25000,
            biayaKemasan: 3000
        );

        pesanan.Proses();
    }
}