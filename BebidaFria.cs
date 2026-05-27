using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICA_CAFETERIA
{
    internal class BebidaFria : Bebidas
    {
        //colocamos el atributo privado
        private int CantHielo;

        //propiedad encapsulada
        public int canthielo
        {
            get { return CantHielo; }
            set { CantHielo = value; }
        }

        //creamos el constructor con parametro
        public BebidaFria(string _nombre, string _tamaño, float _precio, int _canthielo) : base(_nombre, _tamaño, _precio)
        {
            CantHielo = _canthielo;
        }

        public override string Preparar()
        {
            return "Preparando un : " + Nombre + " Helado " + " con:" + CantHielo + " cubos de hielo " + "tamaño:" + tamaño;
        }
    }
}
