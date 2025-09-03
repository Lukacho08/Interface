using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    internal class AudioPlayer : IMediaPlayer, IEnumerable<string>
    {
        public double _value;
        public bool IsPlaying { get; set; } = false;
        public List<string> _audioPlaylist;

        public List<string> AddToList(string audio)
        {
            _audioPlaylist.Add(audio);
            return _audioPlaylist;
        }
        public double Volume {
            get => _value;
            set 
            { 
                if (_value < 0) 
                { 
                    _value = 0;
                } else if (_value > 100) 
                { 
                    _value = 100; 
                } 
            }
            }

        public IEnumerator<string> GetEnumerator()
        {
           return _audioPlaylist.GetEnumerator();
        }

        public void Pause()
        {
            if (IsPlaying)
            {
                this.IsPlaying = false;
                Console.WriteLine("paused!");
            }
            else {
                Console.WriteLine("Audio was not playing!");
            }
        }

        public void Play()
        {
            if (!IsPlaying)
            {
                this.IsPlaying = true;
                Console.WriteLine("Playing");
            }
            else
            {
                Console.WriteLine("Audio was already playing!");
            }
        }

        public void Stop()
        {
            Console.WriteLine("audios is stoped");
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
