using NeuroCompote.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Trainers
{
    internal class RandomWeightTrainer //: ITrainer
    {
        public NeuralNetwork Network { get; set; }
        //public double[] Inputs { get; set; }
        //public double[] Reference { get; set; }

        //public void Train()
        //{
        //    Network.Layers.ForEach(layer =>
        //    {
        //        layer.Neurons.ForEach(neuron =>
        //        {
        //            neuron.Inputs.ForEach(input =>
        //            {
        //                input.AdjustWeightWithRandom();
        //            });
        //        });
        //    });
        //}

        public RandomWeightTrainer(NeuralNetwork network)
        {
            Network = network;
        }
    }
}
