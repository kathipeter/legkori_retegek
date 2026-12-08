using System;
using System.Collections.Generic;
using System.Text;

namespace beadando
{
    internal interface IdojarasVisitor
    {
        public Legreteg Visit(Ozon l);
        public Legreteg Visit(Oxigen l);
        public Legreteg Visit(Szendioxid l);
    }
}
