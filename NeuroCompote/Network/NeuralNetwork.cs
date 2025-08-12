using NeuroCompote.Activation;
using NeuroCompote.Layer;
using NeuroCompote.Neuron;
using System.Collections.Generic;

namespace NeuroCompote.Network
{
    public class NeuralNetwork : INeuron
    {
        public List<ILayer> Layers { get; set; }
        public List<Neuron.INeuron> Inputs { get; set; }

        public double[] Calculate(double[] inputs)
        {
            for (int i = 0; i < inputs.Length; i++)
            {
                this.Inputs[i].Output = inputs[i];
            }
            this.Layers.ForEach(layer => layer.Update());
            return this.Layers[Layers.Count - 1].Neurons.Select(n => n.Output).ToArray();
        }

        //private ILayer CreateInputLayer(int inputCount, int neuronCount)
        //{
        //    var inputNeurons = new List<INeuron>();

        //    for (int i = 0; i < neuronCount; i++)
        //    {
        //        var input = new NetworkInput();
        //        var inputSynapses = new List<ISynapse>();
        //        for (int j = 0; j < inputCount; j++)
        //        {
        //            var synapse = new Synapse(input);
        //            inputSynapses.Add(synapse);
        //        }

        //        inputNeurons.Add(new Neuron(new Sigmoid(0.5), inputSynapses));
        //        this.Inputs.Add(input);
        //    }
        //    return new Layer(inputNeurons);
        //}

        //private ILayer CreateLayer(List<INeuron> neurons, List<ISynapse> synapses, ILayer prevLayer, IActivation activationFunc, int neuronCount)
        //{
        //    return new Layer(neurons, synapses, prevLayer, activationFunc, neuronCount);
        //}

        public NeuralNetwork(List<ILayer> layers, List<Neuron.INeuron> inputs)
        {
            this.Layers = layers;
            this.Inputs = inputs;
        }
    }
}