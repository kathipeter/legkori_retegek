using System;
using System.Collections.Generic;
using System.Text;

namespace legkori_retegek
{
    internal interface IdojarasVisitor
    {
        public Legreteg Visit(Ozon l);
        public Legreteg Visit(Oxigen l);
        public Legreteg Visit(Szendioxid l);
    }
}
