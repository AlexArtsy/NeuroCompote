using Microsoft.Extensions.DependencyInjection;
using NeuroCompote.Activation;
using NeuroCompote.Layer;
using NeuroCompote.Network;
using NeuroCompote.Neuron;
using NeuroCompote.Synapse;

namespace NetworkUser
{
    public static class NeuralNetworkServiceCollectionExtensions
    {
        public static IServiceCollection AddNeuralNetworkServices(this IServiceCollection services)
        {
            services.AddTransient<IActivation>(provider =>
            {
                double sigma = 0.5; // или любое другое значение по умолчанию
                return new Sigmoid(sigma);
            });
            services.AddTransient<ILayerFactory, LayerFactory>();
            services.AddTransient<INeuronFactory, NeuronFactory>();
            services.AddTransient<ISynapseFactory, SynapseFactory>();
            services.AddTransient<IWeightFactory, WeightFactory>();
            services.AddTransient<INeuralNetworkFactory, NeuralNetworkFactory>();

            return services;
        }
    }
}
