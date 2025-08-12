// See https://aka.ms/new-console-template for more information
using Microsoft.Extensions.DependencyInjection;
using NetworkUser;
using NeuroCompote.Network;

// Настройка DI контейнера
var services = new ServiceCollection();
services.AddNeuralNetworkServices();
var serviceProvider = services.BuildServiceProvider();

// Создание экземпляра нейросети
var neuralNetworkFactory = serviceProvider.GetRequiredService<INeuralNetworkFactory>();
var neuralNetwork = neuralNetworkFactory.CreateNetwork(2, new int[] { 3, 2 });

while (true)
{
    Console.WriteLine("Write Inputs 1:");
    var input1 = Console.ReadLine();
    Console.WriteLine("Write Inputs 2:");
    var input2 = Console.ReadLine();

    var inputs = new double[]
    {
        double.Parse(input1),
        double.Parse(input2)
    };
    var result = neuralNetwork.Calculate(inputs);
    Console.WriteLine(string.Format("Output: {0}, {1}", result[0], result[1]));
    Console.WriteLine();
}



