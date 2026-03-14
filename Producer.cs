using Azure.Storage.Queues;
 
class Producer
{
    // Cadena de conexion para Azurite (emulador local)
    private const string ConnectionString = "UseDevelopmentStorage=true";
    private const string QueueName = "mi-cola-pedidos";
 
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== PRODUCER: Azure Queue Storage ===\n");
 
        // 1. Crear cliente de la cola
        QueueClient queueClient = new QueueClient(ConnectionString, QueueName);
 
        // 2. Crear la cola si no existe
        await queueClient.CreateIfNotExistsAsync();
        Console.WriteLine($"Cola '{QueueName}' lista.\n");
 
        // 3. Enviar 5 mensajes
        for (int i = 1; i <= 5; i++)
        {
            string mensaje = $"Pedido #{i:D3} | Producto: Laptop | Hora: {DateTime.Now:HH:mm:ss}";
 
            await queueClient.SendMessageAsync(mensaje);
 
            Console.WriteLine($"✅ Enviado: {mensaje}");
            await Task.Delay(500); 
        }
 
        Console.WriteLine($"\n🎉 Se enviaron 5 mensajes a la cola '{QueueName}'.");
        Console.WriteLine("Ahora ejecuta Consumer.cs para procesarlos.\n");
    }
}