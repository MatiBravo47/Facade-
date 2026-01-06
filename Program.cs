using System;

namespace Facade 
{
    /*
     * La clase Facade proporciona una interfaz sencilla para la
     * lógica compleja de uno o varios subsistemas. Facade 
     * delega las solicitudes del cliente a los objetos 
     * correspondientes dentro del subsistema. Facade también 
     * es responsable de gestionar su ciclo de vida. Todo esto 
     * protege al cliente de la complejidad no deseada del 
     * subsistema.
    */
    public class CompraFacade 
    {
        private SistemaStock _stock;
        private SistemaPago _pago;
        private SistemaEnvio _envio;

        public CompraFacade()
        {
            _stock = new SistemaStock();
            _pago = new SistemaPago();
            _envio = new SistemaEnvio();
        }
        //Metodo simple que oculta toda la complejidad
        public void RealizarCompra() 
        {
            Console.WriteLine("Iniciando proceso de compra");

            _stock.VerificarStock();
            _pago.ProcesarPago();
            _envio.EnviarPedido();

            Console.WriteLine("Compra realizada con exito");
        }
    }

    //Subsistema 1
    public class SistemaStock
    {
        public void VerificarStock() 
        {
            Console.WriteLine("Stock verificado");
        }
    }

    //Subsistema 2
    public class SistemaPago
    {
        public void ProcesarPago() 
        {
            Console.WriteLine(" Pago procesado ");
        }
    }

    //Subsistema 3 
    public class SistemaEnvio 
    {
        public void EnviarPedido() 
        {
            Console.WriteLine("Pedido enviado");
        }
    }
    class Program 
    {
        static void Main(string[] args)
        {
            //El cliente solo conoce la fachada
            
            CompraFacade compra = new CompraFacade();
            compra.RealizarCompra();
        }
    }
}
