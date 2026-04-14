using System;
using System.Collections.Generic;
using System.Text;

namespace ArbolesAVL
{
    public class NodoAVL
    {
        public int dato;
        public NodoAVL izquierdo, derecho;
        public int altura;

        public NodoAVL(int d)
        {
            dato = d;
            altura = 1;
        }
    }
}
