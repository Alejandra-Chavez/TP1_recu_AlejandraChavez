using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TP1_Recu_AlejandraChavez
{
    /*Definir una clase Configuracion que almacene los parámetros de la simulación, como la cantidad de filas, columnas, velocidad base del ascenso y cantidad máxima de burbujas permitidas.
Definir una clase Burbuja que modele el comportamiento de una burbuja. Cada burbuja debe tener una posición dentro de la consola, una velocidad propia y métodos para mostrarse, borrarse y desplazarse hacia arriba de manera irregular.
Usar una lista para administrar todas las burbujas activas durante la simulación.
Implementar una lógica que controle el ascenso de las burbujas, evitando que dos burbujas ocupen la misma posición tanto vertical como horizontalmente. 
Las burbujas deben mover­se de forma más natural: pueden ascender derecho, desviarse levemente hacia la izquierda o derecha, y deben hacerlo con velocidades diferentes entre sí.
Cuando una burbuja llegue a la fila superior, deberá eliminarse de la simulación para permitir la aparición de nuevas burbujas. Las burbujas deben aparecer de forma aleatoria, no constante, simulando un comportamiento más realista.
El programa debe ejecutarse en un ciclo continuo, generando una animación que simule burbujas ascendiendo dentro de un “acuario” en la consola.*/
    class Configuracion
    {
        private int filas;
        private int columnas;
        private int velocidadBase;
        private int maxBurbujas;

        public int Filas
        {
            get { return filas; }
        }

        public int Columnas
        {
            get { return columnas; }
        }

        public int VelocidadBase
        {
            get { return velocidadBase; }
        }

        public int MaxBurbujas
        {
            get { return maxBurbujas; }
        }

        public Configuracion(int fil, int col, int vel, int max)
        {
            filas = fil;
            columnas = col;
            velocidadBase = vel;
            maxBurbujas = max;
        }
    }

    class Burbuja
    {
        private int filaActual;
        private int columnaActual;
        private int nuevaFila;
        private int nuevaColumna;
        private int velocidad;
        private DateTime ultimoMovimiento;

        public int FilaActual
        {
            get { return filaActual; }
        }

        public int ColumnaActual
        {
            get { return columnaActual; }
        }

        public int NuevaFila
        {
            get { return nuevaFila; }
        }
        public int NuevaColumna
        {
            get { return nuevaColumna; }
        }

        public int Velocidad
        {
            get { return velocidad; }
        }

        public Burbuja(int fila, int columna, int vel)
        {
            filaActual = fila;
            columnaActual = columna;
            velocidad = vel;
            nuevaFila = fila;
            nuevaColumna = columna;
            ultimoMovimiento = DateTime.Now;
        }

        public void Mostrar()
        {
            Console.SetCursorPosition(columnaActual, filaActual);
            Console.Write("o");
        }
        public void Borrar()
        {
            Console.SetCursorPosition(columnaActual, filaActual);
            Console.Write(" ");
        }
        public bool PuedeMoverse(int velocidadBase)
        {
            TimeSpan tiempo = DateTime.Now - ultimoMovimiento;

            int tiempoNecesario = velocidadBase - (velocidad * 50);

            if (tiempo.TotalMilliseconds >= tiempoNecesario)
            {
                ultimoMovimiento = DateTime.Now;
                return true;
            }

            return false;
        }

        public void CalcularNuevaPosicion(Random random, int columnas)
        {
            nuevaFila = filaActual - 1;
            nuevaColumna = columnaActual;

            int movimiento = random.Next(0, 3);

            if (movimiento == 0)
            {
                nuevaColumna--;
            }
            else if (movimiento == 2)
            {
                nuevaColumna++;
            }

            if (nuevaColumna < 0)
            {
                nuevaColumna = 0;
            }

            if (nuevaColumna >= columnas)
            {
                nuevaColumna = columnas - 1;
            }
        }

        public bool PosicionOcupada(List<Burbuja> burbujas)
        {
            for (int i = 0; i < burbujas.Count; i++)
            {
                if (burbujas[i] != this)
                {
                    if (burbujas[i].FilaActual == nuevaFila &&
                        burbujas[i].ColumnaActual == nuevaColumna)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public void Mover()
        {
            filaActual = nuevaFila;
            columnaActual = nuevaColumna;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Configuracion configuracion = new Configuracion(
                25,
                70,
                2000,
                15
            );

            List<Burbuja> burbujas = new List<Burbuja>();

            Random random = new Random();

            Console.CursorVisible = false;
            Console.Clear();

            DateTime ultimaCreacion = DateTime.Now;

            int intervaloCreacion = 300;

            while (true)
            {

                for (int i = 0; i < burbujas.Count; i++)
                {
                    burbujas[i].Borrar();
                }

                for (int i = 0; i < burbujas.Count; i++)
                {
                    if (burbujas[i].PuedeMoverse(configuracion.VelocidadBase))
                    {
                        burbujas[i].CalcularNuevaPosicion(
                            random,
                            configuracion.Columnas
                        );

                        if (burbujas[i].PosicionOcupada(burbujas) == false)
                        {
                            burbujas[i].Mover();
                        }
                    }
                }
                for (int i = burbujas.Count - 1; i >= 0; i--)
                {
                    if (burbujas[i].FilaActual <= 0)
                    {
                        burbujas.RemoveAt(i);
                    }
                }

                TimeSpan tiempoDesdeCreacion =
                    DateTime.Now - ultimaCreacion;

                if (tiempoDesdeCreacion.TotalMilliseconds >= intervaloCreacion &&
                    burbujas.Count < configuracion.MaxBurbujas)
                {
                    ultimaCreacion = DateTime.Now;

                    int crear = random.Next(0, 4);

                    if (crear == 0)
                    {
                        int filaNueva = configuracion.Filas - 1;

                        int columnaNueva = random.Next(
                            0,
                            configuracion.Columnas
                        );

                        bool ocupada = false;

                        for (int i = 0; i < burbujas.Count; i++)
                        {
                            if (burbujas[i].FilaActual == filaNueva &&
                                burbujas[i].ColumnaActual == columnaNueva)
                            {
                                ocupada = true;
                                break;
                            }
                        }

                        if (ocupada == false)
                        {
                            int velocidadNueva = random.Next(1, 4);


                            Burbuja nuevaBurbuja = new Burbuja(
                                filaNueva,
                                columnaNueva,
                                velocidadNueva
                            );

                            burbujas.Add(nuevaBurbuja);
                        }
                    }
                }

                for (int i = 0; i < burbujas.Count; i++)
                {
                    burbujas[i].Mostrar();
                }
            }
        }
    }