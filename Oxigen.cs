using System;
using System.Collections.Generic;
using System.Text;

namespace beadando
{
    internal class Oxigen : Legreteg
    {
        public Oxigen(double vastagsag) : base(vastagsag)
        {
        }
        public override Legreteg Accept(IdojarasVisitor v)
        {
            return v.Visit(this);
        }
    }
}
