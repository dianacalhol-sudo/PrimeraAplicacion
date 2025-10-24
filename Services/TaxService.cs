using FirstTestProyect.Contratos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstTestProyect.Services
{
    public class TaxService
    {
        private IRangeRepository _rangeRepository;

        public TaxService(IRangeRepository rangeRepository)//la inyeccion de dependencias de forma manual
        {
            _rangeRepository = rangeRepository;
        }

        public Decimal GetImpuesto(Decimal Salario)
        {
            var porcentaje = _rangeRepository.GetRange(Salario).Percentage;
            return (Salario * porcentaje) / 100;

        }
    }
}