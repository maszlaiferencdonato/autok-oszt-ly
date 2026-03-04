using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    public class Auto
    {
        string rendszam;
        string tipusNev;
        double fogyasztas;
        int kmOra;
        int eloirtSzervizkm;
        int utolsoSzervizOtakm;
        double eddigiFogyasztas;

        public Auto(string rendszam, string tipusNev, double fogyasztas, int szervizkm, int kmOra = 0)
        {
            this.rendszam = rendszam;
            this.tipusNev = tipusNev;
            this.fogyasztas = fogyasztas;
            this.kmOra = kmOra;
            this.eloirtSzervizkm = szervizkm;
            this.utolsoSzervizOtakm = 0;
            this.eddigiFogyasztas = 0;
        }
        public bool KellSzervizelni()
        {
            return utolsoSzervizOtakm > eloirtSzervizkm - 500;
        }
        public void SzervizElvegzese()
        {
            this.utolsoSzervizOtakm = 0;
        }
        public double FelhasznaltUzemanyag()
        {
            return eddigiFogyasztas;
        }

        public string Rendszam { get => rendszam; }
        public string TipusNev { get => tipusNev; }
        public double Fogyasztas { get => fogyasztas; }
        public int KmOra { get => kmOra; }
        public int EloirtSzervizkm { get => eloirtSzervizkm; }
        public int UtolsoSzervizOtakm { get => utolsoSzervizOtakm; }
        public double EddigiFogyasztas { get => eddigiFogyasztas; }


        public override string ToString()
        {
            return $"Rendszám: {this.rendszam}, Típus: {this.tipusNev}, Fogyasztás: {this.fogyasztas:F1}l/100km, km óra állása: {this.kmOra}, eddigi fogyasztas: {this.eddigiFogyasztas}";
        }

        public void Menj(int mennyit)
        {
            if (this.utolsoSzervizOtakm > eloirtSzervizkm+100)
            {
                throw new Exception("Szerviz kell");
            }
            this.kmOra += mennyit;
            this.utolsoSzervizOtakm += mennyit;
            this.eddigiFogyasztas += mennyit / 100 * fogyasztas;
        }
    }
}
