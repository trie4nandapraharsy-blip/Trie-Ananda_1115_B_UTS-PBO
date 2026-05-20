using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ConsoleApp6
{
 internal class PesanKopi
   abstract class PesanKopi
    private string namaPelanggan;
    private string nomorAntrian;
    private string menuKopi;

 public PesanKopi(string namaPelanggan, string nomorAntrian, string menuKopi) }
       this.namaPelanggan = namaPelanggan;
       this.nomorAntrian = nomorAntriab;
       this.menuKopi = menuKopi;
}

    public string getNamaPelanggan() {
    return namaPelanggan;
    public void setNamaPelanggan(string namaPelanggan) {
    this.namaPelanggan = namaPelanggan;


    public string getNomorAntrian() {
    return nomorAntrian; 
    public void setNomorAntrian(string nomorAntrian) {
    this.nomorAntrian = nomorAntriab;

    public string getNamaMenu() {
    return namaMenu;
    public void setMenuKopi(string menuKopi) {
    this.menuKopi = menuKopi;
    }

    public void tampilInfo() { 
    System.out.printin("nama:" + namaPelanggan);
    System.out.pritnin("no: " + nomorAntrian);
    System.out. printout("menu: " + menuKopi);

    abstract double hitungTotalBayar();
}