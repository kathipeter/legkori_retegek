using System;
using System.Collections.Generic;
using System.Text;

namespace legkori_retegek
{
    internal class Idojaras
    {
        public IdojarasVisitor state { get; private set; }

        public void ChangeState(IdojarasVisitor state)
        {
            this.state = state;
        }
    }
}
