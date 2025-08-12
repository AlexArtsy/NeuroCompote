using NeuroCompote.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuroCompote.Trainers
{
    internal interface ITrainer
    { 
        NeuralNetwork Network { get; set; }
        double[] Inputs { get; set; }
        double[] Reference { get; set; }

        public void Train();
    }
}
