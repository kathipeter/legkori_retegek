using System;
using System.Collections.Generic;
using System.Text;

namespace legkori_retegek
{
    internal class NaposVisitor : IdojarasVisitor
    {
        public Legreteg Visit(Ozon l)
        {
            return null;
        }
        public Legreteg Visit(Oxigen l)
        {
            double csokkenes = 0.05;
            double eredeti = l.Vastagsag;
            l.Csokkent(csokkenes);
            return new Ozon(eredeti * csokkenes);
        }
        public Legreteg Visit(Szendioxid l)
        {
            double csokkenes = 0.05;
            double eredeti = l.Vastagsag;
            l.Csokkent(csokkenes);
            return new Oxigen(eredeti * csokkenes);
        }
    }
}
