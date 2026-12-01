using System;
using System.Collections.Generic;
using System.Text;

namespace KonyvtariBeiratkozas
{
    internal class Olvaso
    {
        private string nev;
        private int kor;
        private string kedvMufaj;
        private bool feliratkoz;
        private string tipus;

        public Olvaso(string nev, int kor, string kedvMufaj, bool feliratkoz, string tipus)
        {
            this.nev = nev;
            this.kor = kor;
            this.kedvMufaj = kedvMufaj;
            this.feliratkoz = feliratkoz;
            this.tipus = tipus;
        }

        public string Nev { get => nev; set => nev = value; }
        public int Kor { get => kor; set => kor = value; }
        public string KedvMufaj { get => kedvMufaj; set => kedvMufaj = value; }
        public bool Feliratkoz { get => feliratkoz; set => feliratkoz = value; }
        public string Tipus { get => tipus; set => tipus = value; }

        public override string ToString()
        {
            return $"{nev} ({kor} éves) tagság típus: {tipus}, Kedvenc műfaj: {kedvMufaj}, {(feliratkoz == false ? "Nem" : "")} iratkozott fel a hírlevélre";
        }
    }
}
