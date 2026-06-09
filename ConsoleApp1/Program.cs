using System;

abstract class ReservasiKamar
{
    private string namaTamu;
    private string idBooking;
    private string tipeKamar;

    public string NamaTamu
    {
        get { return namaTamu; }
        set { namaTamu = value; }
    }

    public string IdBooking
    {
        get { return idBooking; }
        set { idBooking = value; }
    }

    public string TipeKamar
    {
        get { return tipeKamar; }
        set { tipeKamar = value; }
    }

    public ReservasiKamar(string nama, string id, string tipe)
    {
        NamaTamu = nama;
        IdBooking = id;
        TipeKamar = tipe;
    }

    public void TampilInfo()
    {
        Console.WriteLine($"Tamu: {NamaTamu} | Booking: {IdBooking} | Kamar: {TipeKamar}");
    }

    public abstract int HitungTotalBilling(int lamaMalam);
}

class KamarSuite : ReservasiKamar
{
    private int hargaPerMalam;
    private int biayaVIP;

    public KamarSuite(string nama, string id, string tipe,
        int harga, int vip)
        : base(nama, id, tipe)
    {
        hargaPerMalam = harga;
        biayaVIP = vip;
    }

    public override int HitungTotalBilling(int lamaMalam)
    {
        return (lamaMalam * hargaPerMalam) + biayaVIP;
    }
}

class RiwayatReservasi
{
    public string jenisKamar;
    public int lamaMalam;
    public string tanggalCheckIn;

    public RiwayatReservasi(string jenis, int lama, string tanggal)
    {
        jenisKamar = jenis;
        lamaMalam = lama;
        tanggalCheckIn = tanggal;
    }

    public void CetakRiwayat()
    {
        Console.WriteLine($"1. {jenisKamar} | {lamaMalam} malam | {tanggalCheckIn}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        KamarSuite suite = new KamarSuite(
            "Kevin",
            "HTL09",
            "Suite Room",
            800000,
            400000);

        suite.TampilInfo();

        Console.WriteLine("Total Billing: Rp " +
            suite.HitungTotalBilling(2));

        RiwayatReservasi riwayat = new RiwayatReservasi(
            "Suite",
            2,
            "17-10-2025");

        riwayat.CetakRiwayat();

        Console.ReadKey();
    }
}