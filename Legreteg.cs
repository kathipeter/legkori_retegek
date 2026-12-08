using System;
using System.Collections.Generic;
using System.Text;

namespace legkori_retegek
{
    internal abstract class Legreteg
    {
        public double Vastagsag { get; protected set; }

        public Legreteg(double vastagsag)
        {
            this.Vastagsag = vastagsag;
        }
        public void Csokkent(double csokkenes)
        {
            if (csokkenes < 0)
                return;
            Vastagsag = Vastagsag - (Vastagsag * csokkenes);
        }
        public void Hozzaad(double hozzaadas)
        {
            if (hozzaadas < 0)
                return;
            Vastagsag += hozzaadas;
        }

        public abstract Legreteg Accept(IdojarasVisitor v);
    }
}
