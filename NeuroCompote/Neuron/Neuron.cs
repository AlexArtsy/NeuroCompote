using NeuroCompote.Activation;
using NeuroCompote.Synapse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Neuron
{
    public class Neuron : INeuron
    {
        public double Output { get; set; }
        public IActivation ActivationFunc { get; set; }
        public List<ISynapse> Synapses { get; set; }

        private double GetWeightedSum()
        {
            double sum = 0;
            Synapses.ForEach(s =>
            {
                sum += s.Weight * s.GetValue();
            });
            return sum;
        }

        public double CalculateOutput()
        {
            Output = ActivationFunc.Calculate(GetWeightedSum());
            return Output;
        }

        #region Constructors
        public Neuron (IActivation activationFunc, List<ISynapse> synapses)
        {
            ActivationFunc = activationFunc;
            Synapses = synapses;
        }
        #endregion
    }
}
