using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace senai_200526.models5
{
    public class PedidoInternacional
    {
          public class PedidoInternacional : Pedido
    {
             public void CalcularEntrega() {
            int entrega = 50;

            Console.WriteLine($"O Total de sua entrega ficou: {ValorTotal + entrega}");
        }
    }
    }
}