using System;
using System.Collections.Generic;
using System.Text;

namespace ArbolesAVL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            NodoAVL nodoA = new NodoAVL(30);
            NodoAVL nodoB = new NodoAVL(20);
            NodoAVL nodoC = new NodoAVL(10);

            nodoA.izquierdo = nodoB;
            nodoB.izquierdo = nodoC;

            nodoB.altura = 2;
            nodoA.altura = 3;

            ArbolAVL logicaAVL = new ArbolAVL();

            Console.WriteLine("Estado inicial:");
            Console.WriteLine("Raíz: " + nodoA.dato);
            Console.WriteLine("Hijo Izquierdo de: " + nodoB.dato);
            Console.WriteLine("Nieto izquierdo: " + nodoC.dato);

            NodoAVL nuevaRaiz = logicaAVL.RotacionDerecha(nodoA);

            Console.WriteLine("\nSe realiza rotación simple a la derecha");
            Console.WriteLine("Nueva Raíz: " + nuevaRaiz.dato);
            Console.WriteLine("Hijo Izquierdo: " + nuevaRaiz.izquierdo.dato);
            Console.WriteLine("Hijo Derecho: " + nuevaRaiz.derecho.dato);

            Console.ReadKey();
        }
    }
}
