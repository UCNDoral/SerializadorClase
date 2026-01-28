using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace SelrializadorEjemplo
{

    [Serializable]
    class Persona
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set;}


        public Persona(int id, string nombre,int edad)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.Edad = edad;
        }


        public void Mostrar()
        {
            Console.WriteLine($"{Id} - Nombre: {Nombre}, Edad: {Edad}");
        }


    }
    internal class Program
    {
        static void Main(string[] args)
        {

            Persona julito = new Persona(1, "Julito", 12);

            FileStream archivo = new FileStream("archivo.dat", FileMode.Create);
            
            BinaryFormatter formatter = new BinaryFormatter();

            formatter.Serialize(archivo, julito);
            archivo.Close();

            Console.WriteLine("Objeto guardado correctamente!!");

            FileStream archivoOpen = new FileStream("archivo.dat", FileMode.Open);
            BinaryFormatter formatterOpen = new BinaryFormatter();

            Persona JuliroOpen = (Persona)formatter.Deserialize(archivoOpen);
            archivoOpen.Close();


            JuliroOpen.Mostrar();
            
            Console.WriteLine("Objeto Leido correctamente!!");

            Console.ReadLine();


        }
    }
}
