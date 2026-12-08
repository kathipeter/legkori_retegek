using System;
using System.Collections.Generic;
using System.Text;

namespace legkori_retegek
{
    internal class MasVisitor : IdojarasVisitor
    {
        public Legreteg Visit(Ozon l)
        {
            double csokkenes = 0.05;
            double eredeti = l.Vastagsag;
            l.Csokkent(csokkenes);
            return new Oxigen(eredeti * csokkenes);
        }
        public Legreteg Visit(Oxigen l)
        {
            double csokkenes = 0.15;
            double eredeti = l.Vastagsag;
            l.Csokkent(csokkenes);
            return new Szendioxid(eredeti * csokkenes);
        }
        public Legreteg Visit(Szendioxid l)
        {
            return null;
        }
    }
}
