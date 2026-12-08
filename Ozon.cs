using System;
using System.Collections.Generic;
using System.Text;

namespace legkori_retegek
{
    internal class Ozon : Legreteg
    {
        public Ozon(double vastagsag) : base(vastagsag)
        {
        }
        public override Legreteg Accept(IdojarasVisitor v)
        {
            return v.Visit(this);
        }
    }
}
