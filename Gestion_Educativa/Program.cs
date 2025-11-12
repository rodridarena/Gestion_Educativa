namespace Gestion_Educativa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Persona> personas = new List<Persona>();

            personas.Add(new Alumno(1, "rodrigo", 35, 1234, 8.5));
            personas.Add(new Profesor(2, "lautaro", 30, "POO", 900000m));

            Console.WriteLine("listado general");
            foreach (Persona p in personas)
            {
                p.mostrar();
                Console.WriteLine();
            }

            AgregarPersona(new Alumno(3, "pepita", 20, 5678, 6.0));

            Console.WriteLine("listado general despues de agregar");
            foreach (Persona p in personas)
            {
                p.mostrar();
                Console.WriteLine();
            }

            ModificarPersona(1, 21); 

            Console.WriteLine("listado general despues de modificar");
            foreach (Persona p in personas)
            {
                p.mostrar();
                Console.WriteLine();
            }

            EliminarPersona(2);

            Console.WriteLine("listado general despues de eliminar");
            foreach (Persona p in personas)
            {
                p.mostrar();
                Console.WriteLine();
            }

            void AgregarPersona(Persona per)
            {
                personas.Add(per);
            }

            void ModificarPersona(int id, int nuevaEdad)
            {
                foreach (Persona p in personas)
                {
                    if (p.Id == id)
                    {
                        p.Edad = nuevaEdad;
                    }
                }
            }

            void EliminarPersona(int id)
            {
                Persona aEliminar = null;
                foreach (Persona p in personas)
                {
                    if (p.Id == id) aEliminar = p;
                }
                if (aEliminar != null) personas.Remove(aEliminar);
            }
        }
    }
}
