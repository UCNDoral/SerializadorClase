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


            List<Persona> personas = new List<Persona> { 
            
                new Persona(2,"Carlos", 15),
                new Persona(3,"Maria", 18)

            };

            FileStream archivo = new FileStream("lista.dat", FileMode.Create);
            
            BinaryFormatter formatter = new BinaryFormatter();

            formatter.Serialize(archivo, personas);
            archivo.Close();

            Console.WriteLine("Lista de Objetos guardado correctamente!!");

            FileStream archivoOpen = new FileStream("lista.dat", FileMode.Open);
            BinaryFormatter formatterOpen = new BinaryFormatter();


            Console.ReadLine();


        }
    }
}
