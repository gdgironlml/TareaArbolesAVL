using System;
using System.Collections.Generic;
using System.Text;

namespace ArbolesAVL
{
    public class ArbolAVL
    {
        private int ObtenerAltura(NodoAVL n)
        {
            return (n == null) ? 0 : n.altura;
        }

        public int GetFactorEquilibrio(NodoAVL n)
        {
            return (n == null) ? 0 : ObtenerAltura(n.derecho) - ObtenerAltura(n.izquierdo);
        }

        public NodoAVL RotacionDerecha(NodoAVL y)
        {
            NodoAVL x = y.izquierdo;
            NodoAVL T2 = x.derecho;

            x.derecho = y;
            y.izquierdo = T2;

            y.altura = Math.Max(ObtenerAltura(y.izquierdo), ObtenerAltura(y.derecho)) + 1;
            x.altura = Math.Max(ObtenerAltura(x.izquierdo), ObtenerAltura(x.derecho)) + 1;

            return x;
        }
    }
}
