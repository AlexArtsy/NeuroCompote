using NeuroCompote.Activation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Neurons
{
    public class Neuron : INeuron
    {
        public double Output { get; set; }
        public IActivation ActivationFunc { get; set; }
        public List<ISynapse> Synapses { get; set; }

        private double GetWeightedSum()
        {
            double sum = 0;
            this.Synapses.ForEach(s =>
            {
                sum += s.Weight * s.GetValue();
            });
            return sum;
        }

        public double CalculateOutput()
        {
            this.Output = ActivationFunc.Calculate(GetWeightedSum());
            return this.Output;
        }

        #region Constructors
        public Neuron (IActivation activationFunc, List<ISynapse> synapses)
        {
            this.ActivationFunc = activationFunc;
            this.Synapses = synapses;
        }
        #endregion
    }
}
