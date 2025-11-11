namespace ordenar_nombres
{
    public partial class Form1 : Form
    {
        // 🔹 Arreglos y variables globales
        string[] arregloNombres = new string[5327];//arreglo para almacenar los nombres generados

        string[] nombresMasculinos = new string[]
        {
            "Alejandro", "Carlos", "Daniel", "Eduardo", "Fernando", "Gabriel", "Héctor", "Iván", "Javier", "Kevin",
            "Luis", "Manuel", "Nicolás", "Oscar", "Pablo", "Quique", "Raúl", "Sergio", "Tomás", "Ulises",
            "Víctor", "William", "Xavier", "Yahir", "Zaid", "Adrián", "Bruno", "César", "Diego", "Emilio",
            "Fabián", "Gustavo", "Hugo", "Ismael", "Joel", "Kenny", "Leonardo", "Martín", "Nahuel", "Orlando",
            "Patricio", "Ramiro", "Samuel", "Thiago", "Uriel", "Valentín", "Walter", "Ximeno", "Yandel", "Zacarías",
            "Abel", "Benjamín", "Cristian", "Domingo", "Esteban", "Facundo", "Gerardo", "Horacio", "Ignacio", "Joaquín",
            "Kurt", "Lorenzo", "Mauricio", "Norberto", "Omar", "Pedro", "Quetzal", "Ricardo", "Sebastián", "Teodoro",
            "Ulric", "Vicente", "Wenceslao", "Xalvador", "Yago", "Zev", "Alonso", "Baltasar", "Camilo", "Damián",
            "Elías", "Felipe", "Gonzalo", "Homero", "Iker", "Jacobo", "Karlo", "Leandro", "Matías", "Néstor",
            "Octavio", "Pascual", "Quirino", "Rodrigo", "Silvio", "Tadeo", "Unai", "Vladimir", "Wilmer", "Xandro"
        };

        string[] nombresFemeninos = new string[]
        {
            "Alejandra", "Beatriz", "Carla", "Daniela", "Elena", "Fernanda", "Gabriela", "Helena", "Isabel", "Jimena",
            "Karla", "Laura", "María", "Natalia", "Olga", "Patricia", "Querétaro", "Rocío", "Sofía", "Tamara",
            "Úrsula", "Valeria", "Wendy", "Ximena", "Yolanda", "Zulema", "Ana", "Brenda", "Cecilia", "Diana",
            "Estefanía", "Fátima", "Graciela", "Hilda", "Inés", "Julieta", "Kassandra", "Luz", "Mónica", "Noemí",
            "Ofelia", "Paola", "Quetzalli", "Rebeca", "Sara", "Teresa", "Vanessa", "Wanda", "Xóchitl", "Yazmín",
            "Zara", "Alma", "Bianca", "Claudia", "Denisse", "Esmeralda", "Flor", "Guadalupe", "Haydee", "Irene",
            "Jazmín", "Kenia", "Liliana", "Marisol", "Nadia", "Oriana", "Perla", "Queren", "Renata", "Silvia",
            "Tatiana", "Ursina", "Verónica", "Wilma", "Xenia", "Yarely", "Zinnia", "Amalia", "Bárbara", "Camila", "Dafne",
            "Elsa", "Fiorella", "Gema", "Hermelinda", "Ivonne", "Josefina", "Karina", "Leticia", "Milagros", "Nuria",
            "Odette", "Pilar", "Quiana", "Romina", "Selena", "Trinidad", "Valentina", "Waleska", "Xara", "Yvette"
        };

        Random random = new Random(); // 🔸 Declarar Random una sola vez
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        public string generarNombreAleatorio()
        {
            int cantidadPalabras = random.Next(1, 4);
            string nombreCompleto = string.Empty;

            bool mujer = Convert.ToBoolean(random.Next(0, 2));

            for (int i = 0; i < cantidadPalabras; i++)
            {
                if (mujer)
                    nombreCompleto += nombresFemeninos[random.Next(nombresFemeninos.Length)];
                else
                    nombreCompleto += nombresMasculinos[random.Next(nombresMasculinos.Length)];

                if (i < cantidadPalabras - 1)
                    nombreCompleto += " ";
            }

            return nombreCompleto;
        }

        // 🔹 Ordenamiento burbuja
        public void ordenaArregloBurbuja()
        {
            int n = arregloNombres.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (string.Compare(arregloNombres[j], arregloNombres[j + 1], StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        string temp = arregloNombres[j];
                        arregloNombres[j] = arregloNombres[j + 1];
                        arregloNombres[j + 1] = temp;
                    }
                }
            }
        }

        // 🔹 Evento botón "Crear nombres"
        private void btnCrear_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < arregloNombres.Length; i++)
            {
                arregloNombres[i] = generarNombreAleatorio();
            }

            lstNombres.Items.Clear();
            for (int i = 0; i < arregloNombres.Length; i++)
            {
                // Agregar número al inicio → "1: Nombre"
                lstNombres.Items.Add($"{i + 1}: {arregloNombres[i]}");
            }
        }

        // 🔹 Evento botón "Ordenar nombres"
        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            ordenaArregloBurbuja();

            lstNombres.Items.Clear();
            for (int i = 0; i < arregloNombres.Length; i++)
            {
                // Mantener numeración después de ordenar
                lstNombres.Items.Add($"{i + 1}: {arregloNombres[i]}");
            }
        }
    }
}
