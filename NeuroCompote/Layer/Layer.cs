using NeuroCompote.Activation;
using NeuroCompote.Neuron;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Layer
{
    public class Layer : ILayer
    {
        public List<INeuron> Neurons { get; set; }

        public void Update()
        {
            Neurons.ForEach(n => n.CalculateOutput());
        }

        //public void InitializeNeurons(List<ISynapse> synapses, ILayer prevLayer, INeuronFactory neuronFactory, int neuronCount)
        //{
        //    for (int i = 0; i < neuronCount; i++)
        //    {

        //        for (int j = 0; j < prevLayer.Neurons.Count; j++)
        //        {
        //            var synapse = new Synapse(prevLayer.Neurons[j]);
        //            synapses.Add(synapse);
        //        }

        //        this.Neurons.Add(neuronFactory.CreateNeuron(synapses));
        //    }
        //}

        public Layer(List<INeuron> neurons)
        {
            Neurons = neurons;
            //InitializeNeurons(synapses, prevLayer, neuronFactory, neuronCount);
        }
    }
}
