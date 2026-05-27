﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICA_CAFETERIA
{
    internal class Bebidas
    {
        //colocamos los atributos protegidos
        protected string Nombre;
        protected float Precio;
        protected string Tamaño;

        public string nombre
        {
            get { return Nombre; }
            set { Nombre = value; }
        }

        public string tamaño
        {
            get { return Tamaño; }
            set { Tamaño = value; }
        }

        public float precio
        {
            get { return Precio; }
            set
            {
                if (Precio > 0)
                {
                    Precio = value;
                }
                else
                {
                    Precio = -1;
                }
            }
        }

        //Constructor
        public Bebidas()
        {
            Precio = 0;
            Nombre = "";
            Tamaño = "";
        }
        //contructor parametrizado
        public Bebidas(string _nombre, string _tamaño, float _precio)
        {
            this.Nombre = _nombre;
            Precio = _precio;
            Tamaño = _tamaño;
        }

        //metodo preparar
        public virtual string Preparar()
        {
            return "Estamos preparando un : " + Nombre + " de tamaño " + Tamaño;
        }

        public void Descuento(float descuento)
        {
            Precio = Precio * (1 - (descuento / 100));
        }

    }

    //clase principal
    internal class Program
    {
        static void Main(string[] args)
        {
            //Arreglo de las bebidas
            Bebidas[] pedido =
            {
            new BebidaCaliente(
                "Café de olla",
                "Grande",
                90.5f,
                45.00f),

            new BebidaCaliente(
                "Chocolate",
                "Mediano",
                85.0f,
                90.00f),

            new BebidaCaliente(
                "Matcha Latte",
                "Chico",
                92.0f,
                35.00f),

            new BebidaFria(
                "Frappé de oreo",
                "Mediano",
                60.00f,
                11),

            new BebidaFria(
                "Horchata",
                "Grande",
                40.00f,
                3),
        };

            Console.WriteLine("      PREPARANDO EL PEDIDO ");
            Console.WriteLine("\n");

            //Recorremos el arreglo
            for (int i = 0; i < pedido.Length; i++)
            {
                //Mostramos la preparación
                Console.WriteLine(pedido[i].Preparar());

                //condicion para bebidas calientes
                if (pedido[i] is BebidaCaliente caliente)
                {
                    if (caliente.temperatura > 88)
                    {
                        Console.WriteLine("[!] ADVERTENCIA: ¡Cuidado, bebida muy caliente!");
                    }
                }

                Console.WriteLine();
            }

            //Acumulador
            float total = 0;

            //Sumamos precios
            for (int i = 0; i < pedido.Length; i++)
            {
                total = total + pedido[i].precio;
            }

            Console.WriteLine("-------------------------------");

            Console.WriteLine("El Total a pagar es: " + total.ToString("C"));

            Console.ReadKey();
        }
    }
}
