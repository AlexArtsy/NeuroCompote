using NeuroCompote.Activation;
using NeuroCompote.Layers;
using NeuroCompote.Neurons;

namespace NeuroCompote.Network
{
    public class NeuralNetwork : INeuralNetwork
    {
        public List<ILayer> Layers { get; set; }
        public List<NetworkInput> Inputs { get; set; } = new List<NetworkInput>();

        public double[] Calculate(double[] inputs)
        {
            for (int i = 0; i < inputs.Length; i++)
            {
                this.Inputs[i].Output = inputs[i];
            }
            this.Layers.ForEach(layer => layer.Update());
            return this.Layers[Layers.Count - 1].Neurons.Select(n => n.Output).ToArray();
        }

        private ILayer CreateInputLayer(int inputCount, int neuronCount)
        {
            var inputNeurons = new List<INeuron>();

            for (int i = 0; i < neuronCount; i++)
            {
                var input = new NetworkInput();
                var inputSynapses = new List<ISynapse>();
                for (int j = 0; j < inputCount; j++)
                {
                    var synapse = new Synapse(input);
                    inputSynapses.Add(synapse);
                }

                inputNeurons.Add(new Neuron(new Sigmoid(0.5), inputSynapses));
                this.Inputs.Add(input);
            }
            return new Layer(inputNeurons);
        }

        private ILayer CreateNextLayer(ILayer layer, int neuronCount)
        {
            var neurons = new List<INeuron>();

            for (int i = 0; i < neuronCount; i++)
            {
                var synapses = new List<ISynapse>();

                for (int j = 0; j < layer.Neurons.Count; j++)
                {
                    var synapse = new Synapse(layer.Neurons[j]);
                    synapses.Add(synapse);
                }

                neurons.Add(new Neuron(new Sigmoid(0.5), synapses));
            }
            return new Layer(neurons);
        }



        public NeuralNetwork(int inputCount, int[] layers)
        {
            this.Layers = new List<ILayer>();

            var layer = CreateInputLayer(inputCount, layers[0]);
            this.Layers.Add(layer);

            for (int i = 1;i < layers.Length;i++)
            {
                var nextLayer = CreateNextLayer(layer, layers[i]);
                this.Layers.Add(nextLayer);
                layer = nextLayer;
            }
        }
    }
}