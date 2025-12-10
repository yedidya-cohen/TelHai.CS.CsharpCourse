using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media.Media3D;
using Telhai.CS.CsharpCourse._05_Wpflinq.Interfaces;

namespace Telhai.CS.CsharpCourse._05_Wpflinq.Models
{
    public class RandomSongService:ISongService
    {
        private string[] _songName;
        private string[] _artistName;
        private static RandomSongService _instance;


        private RandomSongService() {
            _songName = new string[] {"Aurora Sky","Neon Drift","Echo Valley","Midnight Pulse","Silver Horizon",
                "Riverstone","Luna Tide"};
            _artistName = new string[] {"Falling Lights","Silent Motion","Ocean Drive","Broken Echoes","Night Whispers",
                "Crystal Path","Turning Waves" };
        }
        public static RandomSongService Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new RandomSongService();
                return _instance;
            }
        }

        public List<Song> GenerateSongs(int count)
        {
            List<Song> result = new List<Song>();
            var rnd = new Random();
            for(int i = 0; i < count; i++)
            {
                int artIndex = rnd.Next(0, 7);
                int songIndex = rnd.Next(0, 7);
                double dur = 2.0 + rnd.NextDouble()*(10.0-2.0);
                dur = Math.Round(dur,2);
                Guid g = Guid.NewGuid();
                result.Add(new Song {Id=g,Title = _songName[songIndex],Artist = _artistName[artIndex],Duration = dur});
            }
            return result;

        }
    }
}
