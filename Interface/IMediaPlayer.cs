using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    internal interface IMediaPlayer
    {
        void Play();
        void Stop();
        void Pause();

        double Volume { get; set; }
    }
}
