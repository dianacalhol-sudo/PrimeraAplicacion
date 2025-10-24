using FirstTestProyect.Entidades;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FirstTestProyect.Contratos;
using FirstTestProyect.Entidades;
using Newtonsoft.Json;

namespace FirstTestProyect.Repositorio
{
    public class RangeRepositorio : IRangeRepository 
    {
        private readonly List<Range> _ranges;

        public RangeRepositorio()
        {
            //paquete que instalado para utilizar json
            string jsonFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "range.json");
            _ranges = JsonConvert.DeserializeObject<List<Range>>(File.ReadAllText(jsonFile, Encoding.UTF8)); // con esto carga el archivo json y lo convierte en una lista de rangos
        }

        public Range GetRange(decimal grossSalary)//irpf según salario
        {
            var resul = _ranges.FirstOrDefault(r => (grossSalary >= (decimal)r.InclusiveMinValue) && (grossSalary <= (decimal)r.InclusiveMaxValue));
            
            return resul;
        }
    }
}
