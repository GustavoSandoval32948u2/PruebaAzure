using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;

class Consumer
{
    private const string ConnectionString = "UseDevelopmentStorage=true";
    private const string QueueName = "mi-cola-pedidos";

    static async Task Main(string[] args)
    {
        Console.WriteLine("=== CONSUMER: Azure Queue Storage ===\n");

        QueueClient queueClient = new QueueClient(ConnectionString, QueueName);

        if (!await queueClient.ExistsAsync())
        {
            Console.WriteLine("La cola no existe. Ejecuta Producer primero.");
            return;
        }

        int procesados = 0;
        Console.WriteLine("Esperando mensajes...\n");

        while (true)
        {
            QueueMessage[] mensajes = await queueClient.ReceiveMessagesAsync(
                maxMessages: 1,
                visibilityTimeout: TimeSpan.FromSeconds(30)
            );

            if (mensajes.Length == 0)
            {
                Console.WriteLine("\nNo hay más mensajes en la cola.");
                break;
            }

            QueueMessage msg = mensajes[0];

            Console.WriteLine($"Recibido (intento #{msg.DequeueCount}): {msg.MessageText}");
            Console.WriteLine($"   ID: {msg.MessageId}");

            await Task.Delay(300);

            await queueClient.DeleteMessageAsync(msg.MessageId, msg.PopReceipt);

            procesados++;
            Console.WriteLine($"Procesado y eliminado de la cola.\n");
        }

        Console.WriteLine($"Total procesados: {procesados} mensajes.");
    }
}