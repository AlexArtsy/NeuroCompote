using NeuroCompote.Activation;
using NeuroCompote.Synapse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Neuron
{
    public enum NeuronType
    { 
        Input,
        Real
    }
    public class NeuronFactory : INeuronFactory
    {
        public IActivation ActivationFunc { get; set; }

        public INeuron CreateNeuron(NeuronType type, List<ISynapse> synapses)
        {
            switch (type)
            {
                case NeuronType.Input:
                    return new NetworkInput();
                case NeuronType.Real:
                    return new Neuron(ActivationFunc, synapses);
                default:
                    throw new ArgumentException("Неизвестный тип нейрона");
            }
            
        }

        public NeuronFactory(IActivation activationFunc)
        {
            ActivationFunc = activationFunc;
        }
    }
}
