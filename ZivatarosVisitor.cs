using System;
using System.Collections.Generic;
using System.Text;

namespace legkori_retegek
{
    internal class ZivatarosVisitor : IdojarasVisitor
    {
        public Legreteg Visit(Ozon l)
        {
            return null;
        }
        public Legreteg Visit(Oxigen l)
        {
            double csokkenes = 0.5;
            double eredeti = l.Vastagsag;
            l.Csokkent(csokkenes);
            return new Ozon(eredeti * csokkenes);
        }
        public Legreteg Visit(Szendioxid l)
        {
            return null;
        }
    }
}
