using NeuroCompote.Layer;
using NeuroCompote.Neuron;
using NeuroCompote.Synapse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Network
{
    public class NeuralNetworkFactory : INeuralNetworkFactory
    {
        public INeuronFactory neuronFactory;
        public ILayerFactory layerFactory;
        public ISynapseFactory synapseFactory;
        public IWeightFactory weightFactory;

        private ILayer CreateLayer(ILayer prevLayer, int neuronCount)
        {
            var neurons = new List<Neuron.INeuron>();
            

            for (int i = 0; i < neuronCount; i++)
            {
                var synapses = new List<ISynapse>();

                for (int j = 0; j < prevLayer.Neurons.Count; j++)
                {
                    var synapse = synapseFactory.CreateSynapse(prevLayer.Neurons[j], weightFactory);
                    synapses.Add(synapse);
                }

                var neuron = neuronFactory.CreateNeuron(NeuronType.Real, synapses);
                neurons.Add(neuron);
            }

            return layerFactory.CreateLayer(neurons);
        }

        public INeuron CreateNetwork(int inputsCount, int[] layersConfig)
        {
            var inputs = new List<Neuron.INeuron>();
            var layers = new List<ILayer>();

            for (int i = 0; i < inputsCount; i++)
            {
                var neuron = neuronFactory.CreateNeuron(NeuronType.Input, new List<ISynapse>());
                inputs.Add(neuron);
            }
            
            var networkInputs = layerFactory.CreateLayer(inputs);

            var firstLayer = CreateLayer(networkInputs, layersConfig[0]);
            layers.Add(firstLayer);

            for (int i = 1; i < layersConfig.LongLength; i++)
            {
                layers.Add(CreateLayer(layers[i - 1], layersConfig[i]));
            }

            return new NeuralNetwork(layers, inputs);
        }

        public NeuralNetworkFactory(ISynapseFactory synapseFactory, INeuronFactory neuronFactory, ILayerFactory layerFactory, IWeightFactory weightFactory)
        {
            this.synapseFactory = synapseFactory;
            this.neuronFactory = neuronFactory;
            this.layerFactory = layerFactory;
            this.weightFactory = weightFactory;
        }
    }
}
