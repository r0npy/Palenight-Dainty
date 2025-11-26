using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Palenight_Dainty
{
    // Atributos
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class MyCustomAttribute : Attribute
    {
        public string Name { get; }

        public MyCustomAttribute(string name)
        {
            Name = name;
        }
    }

    // Enum
    public enum OperationStatus
    {
        Pending,
        Completed,
        Failed
    }

    // Interface
    public interface IService<T>
    {
        T Execute(T input);
    }

    // Clase principal para probar colores
    [MyCustomAttribute("DemoClass")]
    public class Test : IService<int>
    {
        private readonly List<string> _items = new List<string>();

        public int Value { get; private set; }

        public Test(int initialValue)
        {
            Value = initialValue;
        }

        // Método con async/await + excepción + logging simulado
        public async Task<string> ProcessAsync(int number)
        {
            try
            {
                await Task.Delay(100);

                if (number < 0)
                    throw new ArgumentException("El número no puede ser negativo.");

                Value += number;

                return $"Resultado procesado: {Value}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return "Error procesando el valor.";
            }
        }

        // Implementación de la interfaz
        public int Execute(int input) => input * 2;

        // Método con LINQ para probar resaltado
        public IEnumerable<string> FilterItems(string contains)
        {
            return _items
                .Where(x => x != null && x.IndexOf(contains, StringComparison.OrdinalIgnoreCase) >= 0)
                .Select(x => $"Item: {x}");
        }

        // Método con patrones
        public string AnalyzeStatus(OperationStatus status)
        {
            if (status == OperationStatus.Pending)
                return "Pendiente";
            else if (status == OperationStatus.Completed)
                return "Completado";
            else if (status == OperationStatus.Failed)
                return "Falló";
            else
                return "Desconocido";
        }

        // Agregar elementos
        public void AddItem(string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
                _items.Add(value);
        }

        // Método main para ejecutar como prueba
        public static async Task Main()
        {
            var demo = new Test(10);

            demo.AddItem("Alpha");
            demo.AddItem("Beta");
            demo.AddItem("Gamma");

            Console.WriteLine(demo.Execute(5)); // Prueba de interfaz
            Console.WriteLine(await demo.ProcessAsync(15));

            foreach (var item in demo.FilterItems("a"))
                Console.WriteLine(item);

            Console.WriteLine(demo.AnalyzeStatus(OperationStatus.Completed));
        }
    }
}
